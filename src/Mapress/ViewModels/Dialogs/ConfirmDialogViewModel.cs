using Avalonia.Controls;
using ReactiveUI;
using ReactiveUI.SourceGenerators;

namespace Mapress.ViewModels.Dialogs;

public partial class ConfirmDialogViewModel(Window dialog, string message) : ViewModelBase
{
    private readonly Window _dialog = dialog;

    public string Message { get; } = message;
    public string Title { get; } = "Confirm";
    public string ConfirmText { get; } = "Confirm";
    public string CancelText { get; } = "Cancel";

    [ReactiveCommand]
    private void Cancel() => _dialog.Close(false);

    [ReactiveCommand]
    private void Confirm() => _dialog.Close(true);
}