using Avalonia.Controls;
using Avalonia.Input;

namespace Mapress.Views;

public partial class VectorLayerPanel : UserControl
{
    public VectorLayerPanel()
    {
        InitializeComponent();

        ListBox.PointerPressed += OnListBoxPointerPressed;
    }

    private void OnListBoxPointerPressed(object? sender, PointerPressedEventArgs e)
    {
        var listbox = (ListBox)sender!;

        var clickedElement = listbox.InputHitTest(e.GetPosition(listbox));
        if (clickedElement is null)
        {
            listbox.SelectedItem = null;
        }
    }
}