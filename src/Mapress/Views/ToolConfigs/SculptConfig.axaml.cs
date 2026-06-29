using Avalonia.Controls;
using Mapress.ViewModels;

namespace Mapress.Views;

public partial class SculptConfig : UserControl
{
    public SculptConfig()
    {
        InitializeComponent();

        DataContext = new SculptConfigViewModel();
    }
}