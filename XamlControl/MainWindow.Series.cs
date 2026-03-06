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
        private void CalculateSeries_Click(object sender, RoutedEventArgs e)
        {
            string epsilonText = EpsilonBox.Text.Replace(',', '.');
            if (!double.TryParse(epsilonText, CultureInfo.InvariantCulture, out double epsilon) || epsilon <= 0)
            {
                MessageBox.Show("Enter valid positive epsilon!");
                return;
            }

            //1 + 1/2 + 1/4 + ...
            Func<int, double> series1 = n => 1.0 / Math.Pow(2, n);

            //1 + 1/2! + 1/3! + ...
            Func<int, double> series2 = n =>
            {
                if (n == 0) return 1;
                double factorial = 1;
                for (int i = 1; i <= n + 1; i++)
                    factorial *= i;
                return 1.0 / factorial;
            };

            //-1 + 1/2 - 1/4 + 1/8 - ...
            Func<int, double> series3 = n =>
            {
                double sign = (n % 2 == 0) ? -1 : 1;
                return sign / Math.Pow(2, n);
            };

            double sum1 = Series.CalculateSeries(series1, epsilon);
            double sum2 = Series.CalculateSeries(series2, epsilon);
            double sum3 = Series.CalculateSeries(series3, epsilon);

            SolvedSeriesResult.Text =
                $"1) 1 + 1/2 + 1/4 + ... ≈ {sum1}\n" +
                $"   (converges to 2)\n\n" +
                $"2) 1 + 1/2! + 1/3! + ... ≈ {sum2}\n" +
                $"   (converges to e − 1 ≈ {Math.E - 1})\n\n" +
                $"3) −1 + 1/2 − 1/4 + ... ≈ {sum3}\n" +
                $"   (converges to −2/3 ≈ {-2.0 / 3})";
        }
    }
}