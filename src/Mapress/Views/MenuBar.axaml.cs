using Avalonia.Controls;
using Mapress.ViewModels;
using Splat;

namespace Mapress.Views;

public partial class MenuBar : UserControl
{
    public MenuBar()
    {
        InitializeComponent();

        DataContext = AppLocator.Current.GetService<MenuBarViewModel>() ?? new MenuBarViewModel();
    }
}