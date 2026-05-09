using Avalonia.Controls;
using Mapress.ViewModels;
using Splat;

namespace Mapress.Views;

public partial class LayersPanel : UserControl
{
    public LayersPanel()
    {
        InitializeComponent();

        // DataContext = AppLocator.Current.GetService<LayersViewModel>() ?? new LayersViewModel();
    }
}