using Avalonia.Controls;
using Mapress.ViewModels;

namespace Mapress.Views;

public partial class EditorWindow : Window
{
    public EditorWindow()
    {
        InitializeComponent();

        DataContext = new EditorWindowViewModel();
    }
}