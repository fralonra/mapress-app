using System;
using Mapress.Backend;
using Mapress.Common;
using Mapress.Models;

namespace Mapress.Services;

public sealed class WorkspaceService : NotifyPropChanged
{
    public Guid? CurrentProjectId
    {
        get; private set
        {
            if (field != value)
            {
                field = value;
                OnPropChanged();
            }
        }
    } = null;

    public static WorkspaceService Current { get; } = new();

    private WorkspaceService() { }

    public Guid GetCurrentProjectIdOrSetNew()
    {
        return CurrentProjectId ?? NewProjectAndSetCurrent();
    }

    public Guid NewProjectAndSetCurrent()
    {
        var id = NewProject();
        SetCurrentProject(id);
        return id;
    }

    public void SetCurrentProject(Guid? id)
    {
        CurrentProjectId = id;
    }

    public static Guid NewProject()
    {
        var project = new ProjectModel(new Project());
        var id = ProjectService.Current.Register(project);
        return id;
    }

    public static void RemoveProject(Guid id)
    {
        var service = ProjectService.Current;
        var documents = service.GetDocuments(id);

        foreach (var documentId in documents)
        {
            DocumentService.Current.Remove(documentId);
        }

        service.Remove(id);
    }
}