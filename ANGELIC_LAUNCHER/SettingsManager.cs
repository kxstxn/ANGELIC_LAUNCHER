using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Text.Json;
using System.IO;

namespace ANGELIC_LAUNCHER
{
    public class SettingsManager
    {

        static readonly string _settingsPath = "settings.json";
        public static (string Nickname, string LatestVersion, string DefaultServer) LoadSettings()
        {
            if (!File.Exists(_settingsPath)) return (null, null, null);
            else
            {
                string json = File.ReadAllText(_settingsPath);
                var settings = JsonSerializer.Deserialize<LauncherSettings>(json);

                return  (settings.Nickname, settings.LatestVersion, settings.DefaultServer);
            }
        }


        

        public static void SaveSettings(LauncherSettings settings) 
        {
            string json = JsonSerializer.Serialize(settings, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(_settingsPath, json);
        }
    }
}
