using Avalonia.Controls;
using Mapress.ViewModels;
using Splat;

namespace Mapress.Views;

public partial class StatusBar : UserControl
{
    public StatusBar()
    {
        InitializeComponent();

        DataContext = AppLocator.Current.GetService<StatusBarViewModel>() ?? new StatusBarViewModel();
    }
}