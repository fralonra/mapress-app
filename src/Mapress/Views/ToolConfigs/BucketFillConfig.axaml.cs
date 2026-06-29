using Avalonia.Controls;
using Mapress.ViewModels;

namespace Mapress.Views;

public partial class BucketFillConfig : UserControl
{
    public BucketFillConfig()
    {
        InitializeComponent();

        DataContext = new BucketFillConfigViewModel();
    }
}