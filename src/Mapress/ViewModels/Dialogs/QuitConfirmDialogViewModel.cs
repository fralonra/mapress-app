using System.Reactive.Threading.Tasks;
using System.Threading.Tasks;
using ReactiveUI.SourceGenerators;

namespace Mapress.ViewModels;

public partial class QuitConfirmDialogViewModel : DialogViewModelBase
{
    public override string Title { get; } = "Quit Mapress";
    public override string ConfirmText { get; } = "Discard";

    public GlobalCmdsViewModel Cmds { get; } = GlobalCmdsViewModel.Current;

    [ReactiveCommand]
    private async Task SaveAsync()
    {
        var saved = await GlobalCmdsViewModel.Current.SaveCommand.Execute().ToTask();
        if (saved)
        {
            await base.ConfirmAsync();
        }
    }
}