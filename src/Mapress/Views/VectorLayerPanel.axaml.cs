using Avalonia.Controls;
using Avalonia.Input;
using Mapress.UIKit.Controls;
using Mapress.ViewModels;
using ReactiveUI.Avalonia;

namespace Mapress.Views;

public partial class VectorLayerPanel : ReactiveUserControl<VectorLayerViewModel>
{
    public VectorLayerPanel()
    {
        InitializeComponent();

        MarkList.PointerPressed += OnMarkListPointerPressed;
        MarkList.ItemMoved += OnMarkListItemMoved;
    }

    private void OnMarkListItemMoved(object? sender, ItemMovedEventArgs e)
    {
        ViewModel?.MoveMark(e.From, e.To);
    }

    private void OnMarkListPointerPressed(object? sender, PointerPressedEventArgs e)
    {
        var listbox = (ListBox)sender!;

        var clickedElement = listbox.InputHitTest(e.GetPosition(listbox));
        if (clickedElement is null)
        {
            listbox.SelectedItem = null;
        }
    }
}