using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.IO;

namespace SPWPFFindWordInFile
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void ExecuteButton_OnClick(object sender, RoutedEventArgs e)
        {
            ExecuteCode();
        }

        private async void ExecuteCode()
        {
            string word = WordTextBox.Text;
            string path = PathTextBox.Text;

            if (string.IsNullOrEmpty(word) ||
                string.IsNullOrEmpty(path) ||
                !File.Exists(path))
            {
                ErrorMessageBox();
                return;
            }

            try
            {
                long count = await FindWord(word, path);

                MessageBox.Show($"Amount of times the word {word} was found in {path}: {count}");
                SuccessMessageBox();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error");
            }
        }

        private void ErrorMessageBox()
        {
            MessageBox.Show(
                "Word or file is invalid!",
                "Error",
                MessageBoxButton.OK,
                MessageBoxImage.Error
            );
        }

        private void SuccessMessageBox()
        {
            MessageBox.Show(
                "Task ended successfully.",
                "Success",
                MessageBoxButton.OK,
                MessageBoxImage.Information
            );
        }

        private async Task<long> FindWord(string word, string path) // chat gpt код для правильного пошуку
        {
            string content = await File.ReadAllTextAsync(path);

            return content
                .Split(new[] { ' ', '\n', '\r', '.', ',', '!', '?' },
                       StringSplitOptions.RemoveEmptyEntries)
                .Count(w => w.Equals(word, StringComparison.OrdinalIgnoreCase));
        }
    }
}