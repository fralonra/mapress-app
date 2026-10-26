using System;

namespace Mapress.Services;

public sealed class NotificationService
{
    public static void Debug(string msg)
    {
        Serilog.Log.Debug(msg);
        SharedInfoService.Current.SetTip(msg, TimeSpan.FromSeconds(3), true);
    }

    public static void Error(string msg)
    {
        Serilog.Log.Error(msg);
        SharedInfoService.Current.SetTip(msg, TimeSpan.FromSeconds(3), true);
    }

    public static void Info(string msg)
    {
        Serilog.Log.Information(msg);
        SharedInfoService.Current.SetTip(msg, TimeSpan.FromSeconds(3), true);
    }

    public static void Warn(string msg)
    {
        Serilog.Log.Warning(msg);
        SharedInfoService.Current.SetTip(msg, TimeSpan.FromSeconds(3), true);
    }
}