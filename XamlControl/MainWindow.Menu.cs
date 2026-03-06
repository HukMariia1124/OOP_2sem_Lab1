using System.Globalization;
using System.Windows;
using WpfApp1.Classes;

namespace WpfApp1
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private Func<double, double>[] functions = new Func<double, double>[]
        {
            x => Math.Sqrt(Math.Abs(x)),
            x => x * x * x,
            x => x + 3.5
        };
        private void SolveMenuEq(object sender, RoutedEventArgs e)
        {
            try
            {
                string line = InputMenu.Text;

                string[] parts = line.Split();
                int index = int.Parse(parts[0]);
                parts[1]=parts[1].Replace(',', '.');
                double x = double.Parse(parts[1], CultureInfo.InvariantCulture);

                double result = functions[index](x);

                ResultMenu.Text = result.ToString();

            }
            catch
            {
                ResultMenu.Text = "Error occured! The input field is blocked";
                InputMenu.IsReadOnly = true;
            }
        }
    }
}