using Avalonia.Controls;
using Mapress.ViewModels;

namespace Mapress.Views;

public partial class MarkPanel : UserControl
{
    public MarkPanel()
    {
        InitializeComponent();

        DataContext = new MarkPanelViewModel();
    }
}