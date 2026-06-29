using ReactiveUI.SourceGenerators;

namespace Mapress.ViewModels;

public partial class ConfirmDialogViewModel : DialogViewModelBase
{
    public override string Title { get; } = "Confirm";

    [Reactive] private string _message = string.Empty;
}