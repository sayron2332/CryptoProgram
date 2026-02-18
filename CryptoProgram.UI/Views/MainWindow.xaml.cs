using CryptoProgram.UI.ViewModels;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace CryptoProgram.UI
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow(MainViewModel viewModel)
        {
            InitializeComponent();
            DataContext = viewModel;
        }

        private void ToggleLanguage(object sender, RoutedEventArgs e)
        {
            var currentLang = Application.Current.Resources.MergedDictionaries
            .FirstOrDefault(d => d.Source != null && d.Source.OriginalString.Contains("Lang"));

            if (currentLang != null && currentLang.Source.OriginalString.Contains("LangEn"))
            {
                UpdateLanguage("LangUa.xaml");
            }
            else
            {
                UpdateLanguage("LangEn.xaml");
            }
        }

        private void ToggleTheme(object sender, RoutedEventArgs e)
        {
            var currentTheme = Application.Current.Resources.MergedDictionaries
                .FirstOrDefault(d => d.Source != null && d.Source.OriginalString.Contains("Theme"));

            if (currentTheme != null && currentTheme.Source.OriginalString.Contains("ThemeDark"))
            {
                UpdateTheme("ThemeLight.xaml");
            }
            else
            {
                UpdateTheme("ThemeDark.xaml");
            }
        }

        private static void UpdateTheme(string fileName)
        {
            try
            {
                
                var uri = new Uri($"Themes/{fileName}", UriKind.Relative);
                ResourceDictionary newDict = new ResourceDictionary { Source = uri };

                var oldDict = Application.Current.Resources.MergedDictionaries
                    .FirstOrDefault(d => d.Source != null && d.Source.OriginalString.Contains("Theme"));

                if (oldDict != null)
                {
                    int index = Application.Current.Resources.MergedDictionaries.IndexOf(oldDict);
                    Application.Current.Resources.MergedDictionaries[index] = newDict;
                }
                else
                {
                    Application.Current.Resources.MergedDictionaries.Add(newDict);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error with change theme: {ex.Message}");
            }
        }
        private static void UpdateLanguage(string fileName)
        {
            try
            {
           
                string path = $"Localizations/{fileName}";
                ResourceDictionary newDict = new() { Source = new Uri(path, UriKind.Relative) };

           
                var oldDict = Application.Current.Resources.MergedDictionaries
                    .FirstOrDefault(d => d.Source != null && d.Source.OriginalString.Contains("Lang"));

                if (oldDict != null)
                {
                    int index = Application.Current.Resources.MergedDictionaries.IndexOf(oldDict);
                    Application.Current.Resources.MergedDictionaries[index] = newDict;
                }
                else
                {
                    Application.Current.Resources.MergedDictionaries.Add(newDict);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Помилка зміни мови: {ex.Message}");
            }
        }

    }
}