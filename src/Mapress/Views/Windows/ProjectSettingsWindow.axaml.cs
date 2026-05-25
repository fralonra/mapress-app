using Avalonia.Controls;
using Mapress.Services;
using Mapress.ViewModels.Windows;

namespace Mapress.Views.Windows;

public partial class ProjectSettingsWindow : Window
{
    public ProjectSettingsWindow()
    {
        InitializeComponent();

        var projectId = WorkspaceService.Current.GetCurrentProjectIdOrSetNew();
        DataContext = new ProjectSettingsWindowViewModel(projectId);
    }
}