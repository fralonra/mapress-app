using Mapress.Services;
using ReactiveUI.SourceGenerators;

namespace Mapress.ViewModels.Windows;

public partial class StartupWindowViewModel : ViewModelBase
{
    [ReactiveCommand]
    private void Confirm()
    {
        WorkspaceService.Current.NewProjectAndSetCurrent();

        LifetimeService.Current.OpenEditor();
    }
}