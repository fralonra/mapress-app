using System.Reactive;
using System.Reactive.Disposables.Fluent;
using System.Threading.Tasks;
using Mapress.Common;
using Mapress.ViewModels;
using ReactiveUI;

namespace Mapress.Views;

public partial class SymbolSetManagerWindow : CloseRequestWindow<SymbolSetManagerWindowViewModel>
{
    public SymbolSetManagerWindow()
    {
        InitializeComponent();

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
            ViewModel?.SaveSymbolSetsToResources();
        }

        return true;
    }
}