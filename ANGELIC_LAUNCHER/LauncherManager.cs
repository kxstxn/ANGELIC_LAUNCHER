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
using System.Windows.Controls;
using System.Windows.Documents;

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
    }
}
