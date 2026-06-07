using Avalonia.Controls;
using Mapress.ViewModels;

namespace Mapress.Views;

public partial class ActionBar : UserControl
{
    public ActionBar()
    {
        InitializeComponent();

        DataContext = new ActionBarViewModel();
    }
}