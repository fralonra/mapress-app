using System;
using System.ComponentModel;
using Mapress.Backend;
using Mapress.Common;
using Mapress.Models;

namespace Mapress.Services;

public sealed class WorkspaceService : NotifyPropChanged
{
    public DocumentModel? CurrentDocument
    {
        get;
        set
        {
            if (field != value)
            {
                field = value;
                OnPropChanged();
            }
        }
    }
    public Guid? CurrentDocumentId
    {
        get;
        set
        {
            if (field != value)
            {
                field = value;

                CurrentDocument?.PropertyChanged -= DocumentPropChanged;
                if (value is Guid id)
                {
                    CurrentDocument = DocumentService.Current.Get(id);
                    CurrentDocument?.PropertyChanged += DocumentPropChanged;
                }
                else
                {
                    CurrentDocument = null;
                }

                OnPropChanged();
            }
        }
    }
    public LayerModel? CurrentLayer
    {
        get;
        set
        {
            if (field != value)
            {
                field = value;
                OnPropChanged();
            }
        }
    }
    public Guid? CurrentLayerId
    {
        get;
        set
        {
            if (field != value)
            {
                field = value;

                if (value is Guid id)
                {
                    CurrentLayer = LayerService.Current.Get(id);
                }
                else
                {
                    CurrentLayer = null;
                }

                OnPropChanged();
            }
        }
    }
    public ProjectModel? CurrentProject
    {
        get;
        set
        {
            if (field != value)
            {
                field = value;
                OnPropChanged();
            }
        }
    }
    public Guid? CurrentProjectId
    {
        get;
        set
        {
            if (field != value)
            {
                field = value;

                CurrentProject?.PropertyChanged -= ProjectPropChanged;
                if (value is Guid id)
                {
                    CurrentProject = ProjectService.Current.Get(id);
                    CurrentProject?.PropertyChanged += ProjectPropChanged;
                }
                else
                {
                    CurrentProject = null;
                }

                OnPropChanged();
            }
        }
    }

    public static WorkspaceService Current { get; } = new();

    private WorkspaceService() { }

    private void DocumentPropChanged(object? sender, PropertyChangedEventArgs e)
    {
        switch (e.PropertyName)
        {
            case nameof(DocumentModel.Layer):
                CurrentLayerId = CurrentDocument?.Layer;
                break;
        }
    }

    private void ProjectPropChanged(object? sender, PropertyChangedEventArgs e)
    {
        switch (e.PropertyName)
        {
            case nameof(ProjectModel.Document):
                CurrentDocumentId = CurrentProject?.Document;
                break;
        }
    }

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

    public void RemoveProject(Guid id)
    {
        if (CurrentProjectId == id)
        {
            CurrentProjectId = null;
        }
        ProjectService.Current.Remove(id);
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
}