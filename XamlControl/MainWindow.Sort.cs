using System.Text;
using System.Windows;
using WpfApp1.Classes;

namespace WpfApp1
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private async void CheckSorting_Click(object sender, RoutedEventArgs e)
        {
            OutputBox.Text = "Processing...";

            StringBuilder sb = new StringBuilder();

            sb.AppendLine(await Sort.CheckAlgorithm("Selection Sort", Sort.ReferenceSelectionSort, Sort.StudentSelectionSort));

            OutputBox.Text = "";
            OutputBox.Text = sb.ToString();

            sb.AppendLine(await Sort.CheckAlgorithm("Shaker Sort", Sort.ReferenceShakerSort, Sort.StudentShakerSort));
            OutputBox.Text = sb.ToString();

            sb.AppendLine(await Sort.CheckAlgorithm("Broken Sort", Sort.ReferenceShakerSort, Sort.StudentBrokenSort));
            OutputBox.Text = sb.ToString();
        }
    }
}