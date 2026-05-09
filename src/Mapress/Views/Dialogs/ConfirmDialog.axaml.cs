using Avalonia.Controls;
using Mapress.ViewModels.Dialogs;

namespace Mapress.Views.Dialogs;

public partial class ConfirmDialog : Window
{
    public ConfirmDialog(string message)
    {
        InitializeComponent();

        DataContext = new ConfirmDialogViewModel(this, message);
    }
}