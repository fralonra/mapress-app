using System;
using System.Reflection;

namespace Mapress.Common;

public static class AppInfo
{
    public static string Version { get; }
    public static string GitHash { get; }
    public static string FullVersion { get; }

    static AppInfo()
    {
        var assembly = Assembly.GetExecutingAssembly();
        var infoVersion = assembly
            .GetCustomAttribute<AssemblyInformationalVersionAttribute>()?
            .InformationalVersion ?? "0.0.0";

        FullVersion = infoVersion;

        var parts = infoVersion.Split('+');
        Version = parts[0];
        GitHash = parts.Length > 1 ? parts[1][..Math.Min(7, parts[1].Length)] : "unknown";
    }
}
