using System;
using Avalonia.Controls;
using Mapress.Services;
using Mapress.ViewModels;

namespace Mapress.Views;

public partial class LayersPanel : UserControl
{
    public LayersPanel()
    {
        InitializeComponent();

        var projectId = WorkspaceService.Current.GetCurrentProjectIdOrSetNew();
        var service = ProjectService.Current;
        var project = service.Get(projectId)!;
        var documentId = project.Document ?? service.NewDocumentAndSetCurrent(projectId);

        if (documentId is Guid id)
        {
            DataContext = new LayersViewModel(id);
        }
    }
}