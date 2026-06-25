using Mapress.Services;
using Mapress.Views.Windows;
using ReactiveUI.SourceGenerators;

namespace Mapress.ViewModels;

public partial class MenuBarViewModel : ViewModelBase
{
    public GlobalCmdsViewModel Cmds { get; } = GlobalCmdsViewModel.Current;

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

    [ReactiveCommand]
    private void OpenSymbolSetManager()
    {
        var window = new SymbolSetManagerWindow();
        LifetimeService.Current.OpenSubWindow(window);
    }
}
