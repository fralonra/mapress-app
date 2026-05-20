using Avalonia.Controls;
using Mapress.ViewModels.Windows;

namespace Mapress.Views.Windows;

public partial class PaletteManagerWindow : Window
{
    public PaletteManagerWindow()
    {
        InitializeComponent();

        DataContext = new PaletteManagerWindowViewModel();
    }
}