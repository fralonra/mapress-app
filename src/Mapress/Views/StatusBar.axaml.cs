using Avalonia.Controls;
using Mapress.ViewModels;

namespace Mapress.Views;

public partial class StatusBar : UserControl
{
    public StatusBar()
    {
        InitializeComponent();

        DataContext = new StatusBarViewModel();
    }
}