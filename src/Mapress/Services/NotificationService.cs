using Avalonia.Controls;
using Avalonia.Controls.Notifications;

namespace Mapress.Services;

public sealed class NotificationService
{
    private WindowNotificationManager? _notifier;

    public static NotificationService Current { get; } = new();

    private NotificationService() { }

    public void Attach(TopLevel host)
    {
        _notifier = new WindowNotificationManager(host);
    }

    public void Debug(string msg)
    {
        Serilog.Log.Debug(msg);
    }

    public void Error(string msg)
    {
        Serilog.Log.Error(msg);
        _notifier?.Show(new Notification("Error", msg, NotificationType.Error));
    }

    public void Info(string msg)
    {
        Serilog.Log.Information(msg);
        _notifier?.Show(new Notification("Info", msg, NotificationType.Information));
    }

    public void Warn(string msg)
    {
        Serilog.Log.Warning(msg);
        _notifier?.Show(new Notification("Warning", msg, NotificationType.Warning));
    }
}