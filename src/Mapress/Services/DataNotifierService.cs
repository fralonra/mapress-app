using System;
using System.ComponentModel;
using Avalonia;
using Mapress.Common;
using Mapress.Models;

namespace Mapress.Services;

public sealed class DataNotifierService : NotifyPropChanged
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
                OnPropChanged();
            }
        }
    }

    public static DataNotifierService Current { get; } = new();

    private DataNotifierService()
    {
        WorkspaceService.Current.PropertyChanged += WorkspacePropChanged;

        {
            if (WorkspaceService.Current.CurrentProjectId is Guid id)
            {
                CurrentProject = ProjectService.Current.Get(id);
                CurrentProject?.PropertyChanged += ProjectPropChanged;
                CurrentProjectId = id;
            }
        }
        {
            if (CurrentProject?.Document is Guid id)
            {
                CurrentDocument = DocumentService.Current.Get(id);
                CurrentDocument?.PropertyChanged += DocumentPropChanged;
                CurrentDocumentId = id;
            }
        }
        {
            if (CurrentDocument?.Layer is Guid id)
            {
                CurrentLayer = LayerService.Current.Get(id);
                CurrentLayerId = id;
            }
        }
    }

    private void DocumentPropChanged(object? sender, PropertyChangedEventArgs e)
    {
        switch (e.PropertyName)
        {
            case nameof(DocumentModel.Layer):
                if (CurrentDocument?.Layer is Guid id)
                {
                    CurrentLayer = LayerService.Current.Get(id);
                    CurrentLayerId = id;
                }
                break;
        }
    }

    private void ProjectPropChanged(object? sender, PropertyChangedEventArgs e)
    {
        switch (e.PropertyName)
        {
            case nameof(ProjectModel.Document):
                if (CurrentProject?.Document is Guid id)
                {
                    CurrentDocument?.PropertyChanged -= DocumentPropChanged;
                    CurrentDocument = DocumentService.Current.Get(id);
                    CurrentDocument?.PropertyChanged += DocumentPropChanged;
                    CurrentDocumentId = id;
                }
                break;
        }
    }

    private void WorkspacePropChanged(object? sender, PropertyChangedEventArgs e)
    {
        switch (e.PropertyName)
        {
            case nameof(WorkspaceService.CurrentProjectId):
                if (WorkspaceService.Current.CurrentProjectId is Guid id)
                {
                    CurrentProject?.PropertyChanged -= ProjectPropChanged;
                    CurrentProject = ProjectService.Current.Get(id);
                    CurrentProject?.PropertyChanged += ProjectPropChanged;
                    CurrentProjectId = id;
                }
                break;
        }
    }
}