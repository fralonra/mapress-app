using Avalonia;
using Avalonia.Markup.Xaml;
using Avalonia.Threading;
using Mapress.Services;

namespace Mapress;

public partial class App : Application
{
    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    public override void OnFrameworkInitializationCompleted()
    {
        Dispatcher.UIThread.UnhandledException += OnUnhandledException;

        base.OnFrameworkInitializationCompleted();

        LifetimeService.Current.Startup();
    }

    private void OnUnhandledException(object sender, DispatcherUnhandledExceptionEventArgs e)
    {
        Serilog.Log.Error($"Unhandled UI thread exception: {e.Exception}");
        // TODO
        e.Handled = true;
    }
}