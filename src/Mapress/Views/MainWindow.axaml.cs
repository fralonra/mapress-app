using Avalonia.Controls;
using Mapress.ViewModels;
using Splat;

namespace Mapress.Views;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();

        DataContext = AppLocator.Current.GetService<MainWindowViewModel>() ?? new MainWindowViewModel();
    }
}