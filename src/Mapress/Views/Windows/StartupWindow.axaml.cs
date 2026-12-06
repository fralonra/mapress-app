using System;
using Avalonia.Input;
using Mapress.Services;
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

    protected override void OnClosed(EventArgs e)
    {
        base.OnClosed(e);

        RecentFilesService.Current.SaveToDisk();
    }

    private void OnRecentFileListDoubleTapped(object? sender, TappedEventArgs e)
    {
        if (RecentFileList.SelectedItem is LocalFileViewModel recentFile)
        {
            _ = ViewModel?.OpenRecentFile(recentFile.Path);
        }
    }
}