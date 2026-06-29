using Avalonia.Controls;
using Mapress.ViewModels;

namespace Mapress.Views;

public partial class BulldozerConfig : UserControl
{
    public BulldozerConfig()
    {
        InitializeComponent();

        DataContext = new BulldozerConfigViewModel();
    }
}