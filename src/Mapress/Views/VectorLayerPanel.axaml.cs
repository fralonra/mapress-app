using Avalonia.Controls;
using Avalonia.Input;

namespace Mapress.Views;

public partial class VectorLayerPanel : UserControl
{
    public VectorLayerPanel()
    {
        InitializeComponent();

        ListBox.PointerPressed += ListBoxPointerPressed;
    }

    private void ListBoxPointerPressed(object? sender, PointerPressedEventArgs e)
    {
        var listbox = (ListBox)sender!;

        var point = e.GetCurrentPoint(listbox);
        var clickedElement = listbox.InputHitTest(point.Position);

        if (clickedElement is null)
        {
            listbox.SelectedItem = null;
        }
    }
}