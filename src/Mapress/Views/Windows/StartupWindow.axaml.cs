using Avalonia.Controls;
using Mapress.ViewModels;

namespace Mapress.Views;

public partial class StartupWindow : Window
{
    public StartupWindow()
    {
        InitializeComponent();

        DataContext = new StartupWindowViewModel();
    }
}