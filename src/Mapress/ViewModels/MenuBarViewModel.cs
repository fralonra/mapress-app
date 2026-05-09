using Avalonia.Controls.ApplicationLifetimes;

namespace Mapress.ViewModels;

public partial class MenuBarViewModel : ViewModelBase
{
    public void AppExit()
    {
        if (Avalonia.Application.Current?.ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            desktop.MainWindow?.Close();
        }
    }
}
