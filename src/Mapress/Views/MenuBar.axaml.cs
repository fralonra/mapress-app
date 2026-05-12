using Avalonia.Controls;
using Mapress.ViewModels;

namespace Mapress.Views;

public partial class MenuBar : UserControl
{
    public MenuBar()
    {
        InitializeComponent();

        DataContext = new MenuBarViewModel();
    }
}