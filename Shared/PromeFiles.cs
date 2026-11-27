using System;
using System.IO;

internal static class PromeFiles
{
#if PROME_DESKTOP
    internal const string Project = "Desktop";
#else
    internal const string Project = "Store";
#endif

    internal static string RuntimeDirectory
    {
        get
        {
            return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "Start-Codex-Prome", Project, "runtime");
        }
    }

    internal static string Redact(string text)
    {
        if (String.IsNullOrEmpty(text)) return text;
        var local = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        var profile = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
        if (!String.IsNullOrEmpty(local)) text = text.Replace(local, "%LOCALAPPDATA%");
        if (!String.IsNullOrEmpty(profile)) text = text.Replace(profile, "%USERPROFILE%");
        return text;
    }
}
