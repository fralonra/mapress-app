using Avalonia.Controls;
using Mapress.Services;
using Mapress.ViewModels;

namespace Mapress.Views;

public partial class ProjectView : UserControl
{
    public ProjectView()
    {
        InitializeComponent();

        var projectId = WorkspaceService.Current.GetCurrentProjectIdOrSetNew();
        DataContext = new ProjectViewModel(projectId);
    }
}