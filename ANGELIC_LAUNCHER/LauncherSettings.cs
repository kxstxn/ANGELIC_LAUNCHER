using System;
using System.Collections.Generic;
using System.Text;

namespace ANGELIC_LAUNCHER
{
    public class LauncherSettings
    {
        public string Nickname { get; set; } = "";
        public string LatestVersion { get; set; } = "";
        public string DefaultServer { get; set; } = "";
        public int RAM { get; set; } = 4096;
        public bool FullscreenStatus = false;
    }
}
