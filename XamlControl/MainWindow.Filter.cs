using System.Windows;
using WpfApp1.Classes;

namespace WpfApp1
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private void FilterArray_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                int k = int.Parse(KTextBox.Text);

                string[] parts = ArrayTextBox.Text.Split([' ', ',', ';'], StringSplitOptions.RemoveEmptyEntries);

                int[] array = new int[parts.Length];
                for (int i = 0; i < parts.Length; i++)
                {
                    array[i] = int.Parse(parts[i]);
                }

                Func<int, bool> isDivisibleByK = x => x % k == 0;

                int[] whereResult = array.Where(isDivisibleByK).ToArray();

                int[] customResult = Filter.FilterArray(array, isDivisibleByK);

                WhereResult.Text = string.Join(" ", whereResult);
                CustomResult.Text = string.Join(" ", customResult);
            }
            catch
            {
                MessageBox.Show("Invalid input", "Invalid input", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}