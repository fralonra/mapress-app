using Avalonia.Controls;
using Mapress.Services;
using Mapress.ViewModels;

namespace Mapress.Views;

public partial class ProjectSettingsWindow : Window
{
    public ProjectSettingsWindow()
    {
        InitializeComponent();

        // var projectId = WorkspaceService.Current.GetCurrentProjectIdOrSetNew();
        // DataContext = new ProjectSettingsWindowViewModel(projectId);
    }
}