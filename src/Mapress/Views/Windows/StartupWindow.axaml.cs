using Avalonia.Input;
using Mapress.ViewModels;
using ReactiveUI.Avalonia;

namespace Mapress.Views;

public partial class StartupWindow : ReactiveWindow<StartupWindowViewModel>
{
    public StartupWindow()
    {
        InitializeComponent();

        ViewModel = new StartupWindowViewModel();

        RecentFileList.DoubleTapped += OnRecentFileListDoubleTapped;
    }

    private void OnRecentFileListDoubleTapped(object? sender, TappedEventArgs e)
    {
        if (RecentFileList.SelectedItem is LocalFileViewModel recentFile)
        {
            _ = ViewModel?.OpenRecentFile(recentFile.Path);
        }
    }
}