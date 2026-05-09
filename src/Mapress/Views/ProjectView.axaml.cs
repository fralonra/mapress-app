using Avalonia.Controls;
using Mapress.Backend;
using Mapress.Models;
using Mapress.ViewModels;
using Splat;

namespace Mapress.Views;

public partial class ProjectView : UserControl
{
    public ProjectView()
    {
        InitializeComponent();

        DataContext = AppLocator.Current.GetService<ProjectViewModel>() ?? new ProjectViewModel(new ProjectModel(new Project()));
    }
}