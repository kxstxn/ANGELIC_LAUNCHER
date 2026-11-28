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


namespace ANGELIC_LAUNCHER
{
    public class Manager: SettingsManager
    {

    }; 
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            Loaded += MainWindow_Load;
        }

        private async void MainWindow_Load(object sender, RoutedEventArgs e)
        {
            var path = new MinecraftPath();
            var launcher = new MinecraftLauncher(path);
            try
            {
                var versions = await launcher.GetAllVersionsAsync();

                foreach (var version in versions)
                {
                    if (version.Type == "release")
                    {
                        VersionsCombobox.Items.Add(version.Name);
                    }
                }
            }
            catch (Exception ex) 
            {
                System.Windows.MessageBox.Show($"Error: {ex} please try again.");
            }
        
            var settings = Manager.LoadSettings();
            
            if (settings.Nickname != null)
            {
                NicknameTextBox.Text = settings.Nickname;
            }
            if (!string.IsNullOrEmpty(settings.Version))
            {
                VersionsCombobox.SelectedItem = settings.Version;
            }
            if (!string.IsNullOrEmpty(settings.Server))
            {
                DefaultServerTextBox.Text = settings.Server;
            }
        }
        
        private async void StartButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var default_server = DefaultServerTextBox.Text;
                StartButton.IsEnabled = false;
                var Settings = new LauncherSettings 
                {
                    Nickname = NicknameTextBox.Text,
                    LatestVersion = VersionsCombobox.SelectedItem.ToString() ?? "",
                    DefaultServer = DefaultServerTextBox.Text,
                };
                Manager.SaveSettings(Settings);
                var path = new MinecraftPath();
                var launcher = new MinecraftLauncher(path);

                var selected_version = VersionsCombobox.SelectedItem.ToString();
                if (NicknameTextBox.Text == "")
                {
                    NicknameTextBox.Text = "Angelic_User";
                }
                var Nickname = NicknameTextBox.Text;

                var loadOption = new MLaunchOption
                {
                    Session = MSession.CreateOfflineSession(Nickname),
                    MaximumRamMb = 4096,
                    FullScreen = true,
                    ServerIp = string.IsNullOrWhiteSpace(default_server) ? null : default_server,
                };

                launcher.ByteProgressChanged += (s, args) =>
                {

                    double percent = args.ToRatio() * 100;

                    Dispatcher.Invoke(() =>
                    {
                        DownloadProgressBar.Value = percent;
                        PercentLabel.Content = $"{percent.ToString("0.00")}%";
                    });

                };

                await launcher.InstallAsync(selected_version);

                var process = await launcher.BuildProcessAsync(selected_version, loadOption);
                process.Start();
                WindowState = WindowState.Minimized;
                StartButton.IsEnabled = true;
            }
            catch (Exception ex) 
            {
                System.Windows.MessageBox.Show($"Error: {ex} please try again.");
                StartButton.IsEnabled = true;
            }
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
