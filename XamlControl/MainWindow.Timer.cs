using System.Collections.Concurrent;
using System.Windows;
using System.Windows.Controls;
using Timer = WpfApp1.Classes.Timer;

namespace WpfApp1
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {

        private readonly List<string> allTickMessages = new List<string>();
        private string? currentFilterTimerName = null;

        private static readonly ConcurrentDictionary<string, Timer> timers = new ConcurrentDictionary<string, Timer>(); // Thread-safe dictionary to store timers by name.

        private void AddTimer_Click(object sender, RoutedEventArgs e)
        {
            if (!int.TryParse(speedInput.Text, out int intervalSeconds) || intervalSeconds <= 0)
            {
                MessageBox.Show("Enter a valid positive number for the timer interval.", "Invalid Speed", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            string baseName = $"Timer ({intervalSeconds} sec)";
            string name = baseName;

            if (timers.ContainsKey(baseName))
            {
                int maxNumber = 1;
                foreach (var timerKey in timers.Keys)
                {
                    if (timerKey == baseName)
                    {
                        maxNumber = Math.Max(maxNumber, 1);
                    }
                    else if (timerKey.StartsWith(baseName + " "))
                    {
                        string suffix = timerKey.Substring((baseName + " ").Length);
                        if (int.TryParse(suffix, out int number))
                        {
                            maxNumber = Math.Max(maxNumber, number);
                        }
                    }
                }
                name = $"{baseName} {maxNumber + 1}";
            }

            Timer newTimer = new Timer(name, intervalSeconds, TimerTick);

            if (timers.TryAdd(name, newTimer))
            {
                newTimer.Start();

                Button timerButton = new Button
                {
                    Content = name,
                    Tag = name,
                };
                timerButton.Click += TimerButton_Click;

                timerButtonsPanel.Children.Add(timerButton);

                timerTicks.Items.Add($"Created and started {name}");
                timerTicks.ScrollIntoView(timerTicks.Items[timerTicks.Items.Count - 1]);
            }
        }

        private void TimerTick(string name)
        {
            Dispatcher.Invoke(() =>
            {
                if (timers.TryGetValue(name, out Timer? timer))
                {
                    string message = $"{name} ticked at {DateTime.Now}";
                    allTickMessages.Add(message);

                    if (currentFilterTimerName == null || currentFilterTimerName == name)
                    {
                        timerTicks.Items.Add(message);
                        timerTicks.ScrollIntoView(timerTicks.Items[timerTicks.Items.Count - 1]);
                    }
                }
            });
        }

        private void TimerButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is string timerName)
            {
                ShowTimerMessages(timerName);

                if (timers.TryGetValue(timerName, out Timer? timer))
                {
                    speedInput.Text = timer.IntervalSeconds.ToString();
                }
            }
        }

        private void ShowAll_Click(object sender, RoutedEventArgs e)
        {
            ShowTimerMessages(null);
            speedInput.Text = "0";
        }

        private void ShowTimerMessages(string? timerName)
        {
            currentFilterTimerName = timerName;
            timerTicks.Items.Clear();

            if (!string.IsNullOrEmpty(timerName))
            {
                foreach (var message in allTickMessages)
                {
                    if (message.StartsWith(timerName + " ticked at "))
                    {
                        timerTicks.Items.Add(message);
                    }
                }
            }
            else
            {
                foreach (var message in allTickMessages)
                {
                    timerTicks.Items.Add(message);
                }
            }
        }

        private void DeleteTimer_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(currentFilterTimerName))
            {
                var allTimerNames = timers.Keys.ToList();

                foreach (var timerName in allTimerNames)
                {
                    if (timers.TryRemove(timerName, out Timer? timerToRemove))
                    {
                        timerToRemove.Stop();
                    }
                }

                for (int i = timerButtonsPanel.Children.Count - 1; i > 0; i--)
                {
                    timerButtonsPanel.Children.RemoveAt(i);
                }

                allTickMessages.Clear();
                timerTicks.Items.Clear();
                speedInput.Text = "0";

                return;
            }

            string timerNameToDelete = currentFilterTimerName;

            if (timers.TryRemove(timerNameToDelete, out Timer? timer))
            {
                int intervalSeconds = timer.IntervalSeconds;
                timer.Stop();

                Button? buttonToRemove = null;
                foreach (var child in timerButtonsPanel.Children)
                {
                    if (child is Button btn && btn.Tag is string name && name == timerNameToDelete)
                    {
                        buttonToRemove = btn;
                        break;
                    }
                }

                if (buttonToRemove != null)
                {
                    timerButtonsPanel.Children.Remove(buttonToRemove);
                }

                allTickMessages.RemoveAll(msg => msg.StartsWith(timerNameToDelete + " ticked at "));

                RenumberTimers(intervalSeconds);

                ShowTimerMessages(null);
                currentFilterTimerName = null;
                speedInput.Text = "0";
            }
        }

        private void RenumberTimers(int intervalSeconds)
        {
            string baseName = $"Timer ({intervalSeconds} sec)";

            var timersToRenumber = timers
                .Where(kvp => kvp.Value.IntervalSeconds == intervalSeconds)
                .OrderBy(kvp => ExtractTimerNumber(kvp.Key, baseName))
                .ToList();

            if (timersToRenumber.Count == 0)
                return;

            for (int i = 0; i < timersToRenumber.Count; i++)
            {
                var oldName = timersToRenumber[i].Key;
                var timer = timersToRenumber[i].Value;
                string newName = i == 0 ? baseName : $"{baseName} {i + 1}";

                if (oldName != newName)
                {
                    timers.TryRemove(oldName, out _);
                    timer.Name = newName;
                    timers.TryAdd(newName, timer);

                    foreach (var child in timerButtonsPanel.Children)
                    {
                        if (child is Button btn && btn.Tag is string name && name == oldName)
                        {
                            btn.Content = newName;
                            btn.Tag = newName;
                            break;
                        }
                    }

                    for (int j = 0; j < allTickMessages.Count; j++)
                    {
                        if (allTickMessages[j].StartsWith(oldName + " ticked at "))
                        {
                            allTickMessages[j] = allTickMessages[j].Replace(oldName, newName);
                        }
                    }

                    if (currentFilterTimerName == oldName)
                    {
                        currentFilterTimerName = newName;
                    }
                }
            }
        }

        private int ExtractTimerNumber(string timerName, string baseName)
        {
            if (timerName == baseName)
                return 1;

            if (timerName.StartsWith(baseName + " "))
            {
                string suffix = timerName.Substring((baseName + " ").Length);
                if (int.TryParse(suffix, out int number))
                {
                    return number;
                }
            }

            return int.MaxValue;
        }
    }
}