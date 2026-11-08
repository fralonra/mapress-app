using System.Reactive.Threading.Tasks;
using System.Threading.Tasks;
using Mapress.Services;
using Mapress.Views;
using ReactiveUI.SourceGenerators;

namespace Mapress.ViewModels;

public partial class StartupWindowViewModel : ViewModelBase
{
    [ReactiveCommand]
    private async Task ConfirmAsync()
    {
        await GlobalCmdsViewModel.Current.NewProjectCommand.Execute().ToTask();

        await LifetimeService.Current.TrySwitchWindow<EditorWindow>();
    }
}