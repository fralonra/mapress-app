using Mapress.Services;
using Mapress.Views.Windows;
using ReactiveUI.SourceGenerators;

namespace Mapress.ViewModels;

public partial class MenuBarViewModel : ViewModelBase
{
    [ReactiveCommand]
    private void CloseEditor()
    {
        LifetimeService.Current.CloseEditor();
    }

    [ReactiveCommand]
    private void ExitApp()
    {
        LifetimeService.Current.Shutdown();
    }

    [ReactiveCommand]
    private void OpenPaletteManager()
    {
        var window = new PaletteManagerWindow();
        LifetimeService.Current.OpenSubWindow(window);
    }

    [ReactiveCommand]
    private void OpenProjectSettings()
    {
        var window = new ProjectSettingsWindow();
        LifetimeService.Current.OpenSubWindow(window);
    }
}
