using System.Reactive;
using System.Reactive.Disposables.Fluent;
using System.Threading.Tasks;
using Mapress.Common;
using Mapress.ViewModels;
using ReactiveUI;
using ReactiveUI.Avalonia;

namespace Mapress.Views;

public partial class PaletteManagerWindow : CloseRequestWindow<PaletteManagerWindowViewModel>
{
    public PaletteManagerWindow()
    {
        InitializeComponent();

        ViewModel = new PaletteManagerWindowViewModel();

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
            var dialog = new ConfirmDialog("There are some unsaved palettes.\nIf you quit the application without saving, these changes will be lost\n\nContinues anyway?");
            return await dialog.ShowDialog<bool?>(this) ?? false;
        }

        return true;
    }
}