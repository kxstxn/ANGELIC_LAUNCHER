using CmlLib;
using CmlLib.Core;
using CmlLib.Core.Auth;
using CmlLib.Core.ProcessBuilder;
using CmlLib.Core.Version;
using CmlLib.Core.VersionMetadata;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Threading;

namespace ANGELIC_LAUNCHER
{
    class LauncherManager
    {
        public static async Task<IReadOnlyList<string>> GetVersions()
        {
            var path = new MinecraftPath();
            var launcher = new MinecraftLauncher(path);

            
                var versions = await launcher.GetAllVersionsAsync();
                return versions
                      .Where(v => v.Type == "release")
                      .Select(v => v.Name)
                      .ToList();

        }

        public static async Task StartGame(string nickname, string version, string server, int RAM, IProgress<double>? progress = null)
   
        {
            var path = new MinecraftPath();
            var launcher = new MinecraftLauncher(path);

            var loadOption = new MLaunchOption
            {
                Session = MSession.CreateOfflineSession(nickname),
                MaximumRamMb = RAM,
                FullScreen = true,
                ServerIp = string.IsNullOrWhiteSpace(server) ? null : server,
            };
            if (progress != null) {
                launcher.ByteProgressChanged += (s, args) =>
                {
                    progress.Report(args.ToRatio() * 100);
                };
            };

            await launcher.InstallAsync(version);

            var process = await launcher.BuildProcessAsync(version, loadOption);
            process.Start();
        }
    }
}
