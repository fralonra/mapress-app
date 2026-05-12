using Avalonia.Controls;
using Mapress.ViewModels.Windows;

namespace Mapress.Views.Windows;

public partial class StartupWindow : Window
{
    public StartupWindow()
    {
        InitializeComponent();

        DataContext = new StartupWindowViewModel();
    }
}