using System.Windows;
using System.Windows.Media;
using WpfApp1.Classes;

namespace WpfApp1
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private Action megaActions;

        private bool isTransparent = false;
        private int colorIndex = 0;

        private void BtnTransparency_Click(object sender, RoutedEventArgs e)
        {
            ToggleTransparency();
        }

        private void BtnBackground_Click(object sender, RoutedEventArgs e)
        {
            ChangeBackground();
        }

        private void BtnHello_Click(object sender, RoutedEventArgs e)
        {
            ShowHello();
        }

        private void ToggleTransparency()
        {
            isTransparent = !isTransparent;
            this.Opacity = isTransparent ? 0.5 : 1.0;
        }

        private void ChangeBackground()
        {
            Brush[] colors = { Brushes.LightGray, Brushes.Yellow };
            supermgbtnTabItem.Background = colors[colorIndex % colors.Length];
            colorIndex++;
        }

        private void ShowHello()
        {
            MessageBox.Show("Hello World!");
        }
        private void CheckBoxChanged(object sender, RoutedEventArgs e)
        {
            megaActions = null;

            if (cbTransparency.IsChecked == true)
                megaActions += ToggleTransparency;

            if (cbBackground.IsChecked == true)
                megaActions += ChangeBackground;

            if (cbHello.IsChecked == true)
                megaActions += ShowHello;
        }
        private void BtnMega_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("I'm SuperMegaButton, and you can't get rid of this!");

            megaActions?.Invoke();
        }
    }
}