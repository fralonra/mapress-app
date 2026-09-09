using System;
using System.Reactive;
using System.Reactive.Disposables.Fluent;
using Mapress.Controls;
using Mapress.ViewModels;
using ReactiveUI;
using ReactiveUI.Avalonia;

namespace Mapress.Views;

public partial class ResizeDocumentDialog : ReactiveWindow<ResizeDocumentDialogViewModel>
{
    public ResizeDocumentDialog(Guid id)
    {
        InitializeComponent();

        ViewModel = new ResizeDocumentDialogViewModel(id);

        Minimap.OffsetChanged += OnMinimapOffsetChanged;

        this.WhenActivated(d =>
        {
            ViewModel?
                .CloseInteraction
                .RegisterHandler(async interaction =>
                {
                    Close(interaction.Input ? new ResizeParameters(
                        ViewModel.Width,
                        ViewModel.Height,
                        ViewModel.OffsetX,
                        ViewModel.OffsetY
                    ) : null);
                    interaction.SetOutput(Unit.Default);
                })
                .DisposeWith(d);
        });
    }

    private void OnMinimapOffsetChanged(object? sender, OffsetChangedEventArgs e)
    {
        ViewModel?.ChangeOffset(e.Offset);
    }
}