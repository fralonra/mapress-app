using System.Reactive;
using System.Reactive.Linq;
using System.Threading.Tasks;
using ReactiveUI;
using ReactiveUI.SourceGenerators;

namespace Mapress.ViewModels.Dialogs;

public abstract partial class DialogViewModelBase : ViewModelBase
{
    public Interaction<bool, Unit> CloseInteraction { get; } = new();

    public virtual string Title { get; } = "Dialog";
    public virtual string ConfirmText { get; } = "Confirm";
    public virtual string CancelText { get; } = "Cancel";

    [ReactiveCommand]
    private async Task CancelAsync() => await CloseInteraction.Handle(false);

    [ReactiveCommand]
    private async Task ConfirmAsync() => await CloseInteraction.Handle(true);
}