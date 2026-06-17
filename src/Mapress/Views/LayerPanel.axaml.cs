using Avalonia.Controls;
using Mapress.ViewModels;

namespace Mapress.Views;

public partial class LayerPanel : UserControl
{
    public LayerPanel()
    {
        InitializeComponent();

        DataContext = new LayerPanelViewModel();
    }
}