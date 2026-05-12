using Mapress.Services;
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
}
