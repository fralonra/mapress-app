using System;
using System.Reactive.Disposables;
using System.Reactive.Disposables.Fluent;
using Avalonia.Controls;
using Avalonia.Input;
using Mapress.Services;
using Mapress.UIKit.Controls;
using Mapress.ViewModels;
using ReactiveUI;
using ReactiveUI.Avalonia;

namespace Mapress.Views;

public partial class LayersPanel : ReactiveUserControl<LayersViewModel>
{
    public LayersPanel()
    {
        InitializeComponent();

        LayerList.PointerPressed += OnLayerListPointerPressed;
        LayerList.ItemMoved += OnLayerListItemMoved;

        var vmPipeline = WorkspaceService.Current
            .WhenAnyValue(x => x.CurrentDocumentId)
            .Subscribe(value =>
            {
                ViewModel?.Dispose();

                if (value is Guid id)
                {
                    ViewModel = new LayersViewModel(id);
                }
                else
                {
                    ViewModel = null;
                }
            });
        this.WhenActivated(d =>
        {
            Disposable
                .Create(() => ViewModel?.Dispose())
                .DisposeWith(d);

            vmPipeline.DisposeWith(d);
        });
    }

    private void OnLayerListItemMoved(object? sender, ItemMovedEventArgs e)
    {
        ViewModel?.MoveLayer(e.From, e.To);
    }

    private void OnLayerListPointerPressed(object? sender, PointerPressedEventArgs e)
    {
        var listbox = (ListBox)sender!;

        var clickedElement = listbox.InputHitTest(e.GetPosition(listbox));
        if (clickedElement is null)
        {
            listbox.SelectedItem = null;
        }
    }
}