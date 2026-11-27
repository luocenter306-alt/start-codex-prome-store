using System;
using System.IO;
using System.Xml.Linq;

namespace DragonLauncher
{
    internal sealed class WatcherSettings
    {
        internal string AppId { get; private set; }
        internal string Exe { get; private set; }

        internal static WatcherSettings Load(string root)
        {
            var xml = XElement.Load(Path.Combine(root, "launcher.config.xml"));
            var app = ((string)xml.Element("appUserModelId") ?? "").Trim();
            var executable = ((string)xml.Element("executablePath") ?? "").Trim();
            if (String.IsNullOrWhiteSpace(app) && String.IsNullOrWhiteSpace(executable))
                throw new InvalidDataException("请配置 appUserModelId 或 executablePath。");
            return new WatcherSettings { AppId = app, Exe = executable };
        }
    }
}
