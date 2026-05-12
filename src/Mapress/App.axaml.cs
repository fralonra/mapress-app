using Avalonia;
using Avalonia.Markup.Xaml;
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
        LifetimeService.Current.Startup();

        base.OnFrameworkInitializationCompleted();
    }
}