using System.Reactive;
using System.Reactive.Disposables.Fluent;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Input;
using Mapress.Common;
using Mapress.ViewModels;
using ReactiveUI;

namespace Mapress.Views;

public partial class SymbolSetManagerWindow : CloseRequestWindow<SymbolSetManagerWindowViewModel>
{
    public SymbolSetManagerWindow()
    {
        InitializeComponent();

        SymbolSetList.PointerPressed += OnSymbolSetListPointerPressed;

        ViewModel = new SymbolSetManagerWindowViewModel();

        this.WhenActivated(d =>
        {
            ViewModel?
                .CloseInteraction
                .RegisterHandler(async interaction =>
                {
                    Close(interaction.Input);
                    interaction.SetOutput(Unit.Default);
                })
                .DisposeWith(d);
        });
    }

    protected async override Task<bool> ShouldClose()
    {
        if (ViewModel?.HasUnsavedChanges() ?? false)
        {
            var dialog = new ConfirmDialog("There are some unsaved symbol sets.\nIf you quit the application without saving, these changes will be lost\n\nContinues anyway?");
            return await dialog.ShowDialog<bool?>(this) ?? false;
        }

        return true;
    }

    private void OnSymbolSetListPointerPressed(object? sender, PointerPressedEventArgs e)
    {
        ((ListBox)sender!).SelectedItem = null;
    }
}