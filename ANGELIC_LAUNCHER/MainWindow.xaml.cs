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
using CmlLib;
using CmlLib.Core;
using CmlLib.Core.Auth;
using CmlLib.Core.ProcessBuilder;
using System.Text.Json;
using Microsoft.Windows.Themes;
using System.IO;
using System.Net.Security;
using Wpf.Ui.Controls;
using Microsoft.Win32;
using System.Diagnostics.Eventing.Reader;


namespace ANGELIC_LAUNCHER
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            Loaded += MainWindow_Load;
        }

        private async void MainWindow_Load(object sender, RoutedEventArgs e)
        {
            
            var versions = await LauncherManager.GetVersions();

                foreach (var version in versions)
                {
                 VersionsCombobox.Items.Add(version);
                }
            if (VersionsCombobox.Items.Count > 0)
                VersionsCombobox.SelectedIndex = 0;

            var settings = SettingsManager.LoadSettings();
            
            if (settings.Nickname != null)
            {
                NicknameTextBox.Text = settings.Nickname;
            }
            if (!string.IsNullOrEmpty(settings.LatestVersion))
            {
                VersionsCombobox.SelectedItem = settings.LatestVersion;
            }
            if (!string.IsNullOrEmpty(settings.DefaultServer))
            {
                DefaultServerTextBox.Text = settings.DefaultServer;
            }

            if (settings.RAM != null)
            {
                RAMTextBox.Text = settings.RAM.ToString();
            }
        }
        
        private async void StartButton_Click(object sender, RoutedEventArgs e)
        {
            StartButton.IsEnabled = false;
            var version = VersionsCombobox.SelectedItem?.ToString();
            int RAM = 4096;
            if (RAMTextBox.Text != null)
            {
                try
                {
                    RAM = (int)Convert.ToInt64(RAMTextBox.Text);
                }
                catch (Exception ex) {
                    System.Windows.MessageBox.Show($"{ex}"); StartButton.IsEnabled = true; return;
                }
            }
            if (version == null) { System.Windows.MessageBox.Show("Please, select version before start"); StartButton.IsEnabled = true; return; };

            var progress = new Progress<Double>(p =>
            {
                DownloadProgressBar.Value = p;
                PercentLabel.Content = $"{p:0.00}";
            }
                );

            if (NicknameTextBox.Text == "")
            {
                NicknameTextBox.Text = "Angelic_User";
            }

            var Settings = new LauncherSettings
            {
                Nickname = NicknameTextBox.Text,
                DefaultServer = DefaultServerTextBox.Text,
                LatestVersion = version,
                RAM = RAM
            };

            SettingsManager.SaveSettings(Settings);

            try
            {
                await LauncherManager.StartGame(
                    NicknameTextBox.Text,
                    version,
                    DefaultServerTextBox.Text,
                    RAM,
                    progress
                    );
            }
            catch ( Exception ex ) 
            {
                System.Windows.MessageBox.Show( ex.ToString() );
            }

            StartButton.IsEnabled = true;
        }

        private void Window_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            DragMove();
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            WindowState = WindowState.Minimized;
        }
    }
}
