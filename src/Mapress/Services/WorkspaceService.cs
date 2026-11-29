using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using Mapress.Backend;
using Mapress.Common;
using Mapress.Models;
using Mapress.ViewModels;

namespace Mapress.Services;

// Support single project, multiple documents
public sealed class WorkspaceService : NotifyPropChanged
{
    private readonly Dictionary<Guid, DocumentCanvasViewModel> _docVmMap = [];

    public DocumentModel? CurrentDocument
    {
        get;
        private set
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
        private set
        {
            if (field != value)
            {
                field = value;

                CurrentDocument?.PropertyChanged -= OnDocumentPropChanged;
                if (value is Guid id)
                {
                    CurrentDocument = DocumentService.Current.Get(id);
                    CurrentDocument?.PropertyChanged += OnDocumentPropChanged;
                }
                else
                {
                    CurrentDocument = null;
                    CurrentLayerId = null;
                }

                OnPropChanged();
            }
        }
    }
    public LayerModel? CurrentLayer
    {
        get;
        private set
        {
            if (field != value)
            {
                field = value;
                OnPropChanged();
            }
        }
    }
    public ulong? CurrentLayerId
    {
        get;
        private set
        {
            if (field != value)
            {
                field = value;

                if (value is ulong id && CurrentDocumentId is not null)
                {
                    CurrentLayer = LayerService.Current.Get((Guid)CurrentDocumentId, id);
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
        private set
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
        private set
        {
            if (field != value)
            {
                field = value;

                CurrentProject?.PropertyChanged -= OnProjectPropChanged;
                if (value is Guid id)
                {
                    CurrentProject = ProjectService.Current.Get(id);
                    CurrentProject?.PropertyChanged += OnProjectPropChanged;
                }
                else
                {
                    CurrentProject = null;
                    CurrentDocumentId = null;
                }

                OnPropChanged();
            }
        }
    }

    public static WorkspaceService Current { get; } = new();

    private WorkspaceService() { }

    private void OnDocumentPropChanged(object? sender, PropertyChangedEventArgs e)
    {
        switch (e.PropertyName)
        {
            case nameof(DocumentModel.Layer):
                CurrentLayerId = CurrentDocument?.Layer;
                break;
        }
    }

    private void OnProjectPropChanged(object? sender, PropertyChangedEventArgs e)
    {
        switch (e.PropertyName)
        {
            case nameof(ProjectModel.Document):
                CurrentDocumentId = CurrentProject?.Document;
                break;
        }
    }

    public void CloseDocument(Guid id)
    {
        if (CurrentDocumentId == id)
        {
            // TODO: set to another doc if any
            CurrentDocumentId = null;
        }

        _docVmMap.Remove(id);
    }

    public void CloseProject(Guid id)
    {
        if (CurrentProjectId == id)
        {
            // TODO: set to another project if any
            CurrentProjectId = null;
        }

        foreach (var documentId in ProjectService.Current.Get(id)!.Documents)
        {
            CloseDocument(documentId);
        }
        ProjectService.Current.Remove(id);
    }

    public DocumentCanvasViewModel? GetDocumentViewModel(Guid id)
    {
        return _docVmMap.GetValueOrDefault(id);
    }

    public Guid NewProjectAndSetCurrent()
    {
        var parameter = new NewProjectParameter
        {
            InitialDocument = new NewDocumentParameter
            {
                AddRasterLayer = true,
                AddVectorLayer = true,
            }
        };
        return NewProjectAndSetCurrent(parameter);
    }

    public Guid NewProjectAndSetCurrent(NewProjectParameter parameter)
    {
        var id = NewProject(parameter);
        OpenProject(id);
        return id;
    }

    public void OpenDocument(Guid id)
    {
        if (CurrentProjectId is null)
        {
            throw new ApplicationException($"No actived project found");
        }

        if (!ProjectService.Current.Get((Guid)CurrentProjectId)!.Documents.Contains(id))
        {
            // TODO: set current project???
            throw new ApplicationException($"Document {id} not found in project {CurrentProjectId}");
        }

        if (_docVmMap.ContainsKey(id))
        {
            return;
        }
        _docVmMap.Add(id, new DocumentCanvasViewModel(id));

        CurrentDocumentId = id;
        CurrentProject!.Document = id;
    }

    public void OpenProject(Guid id)
    {
        if (CurrentProjectId is Guid prevId)
        {
            CloseProject(prevId);
        }

        var project = ProjectService.Current.Get(id)!;
        foreach (var documentId in project.Documents)
        {
            foreach (var layerId in DocumentService.Current.Get(documentId)!.Layers)
            {
                var layer = LayerService.Current.Get(documentId, layerId)!;
                if (layer is RasterLayerModel model)
                {
                    if (model.PaletteId is Guid paletteId)
                    {
                        if (PaletteService.Current.Get(paletteId) is null)
                        {
                            Serilog.Log.Warning($"Palette {paletteId} not found");
                        }
                    }
                }
                // TODO: check symbol set
            }
        }

        CurrentProjectId = id;

        if (project.Documents.Count > 0)
        {
            OpenDocument(project.Documents.First());
        }
    }

    private static Guid NewProject(NewProjectParameter parameter)
    {
        var project = new ProjectModel(new Project());
        var id = ProjectService.Current.Register(project);

        if (parameter.InitialDocument is NewDocumentParameter newDocument)
        {
            try
            {
                var index = project.TryNewDocument();

                var document = project.TryGetDocument(index);
                document.SetName(newDocument.Name);
                document.Resize(
                    newDocument.Width,
                    newDocument.Height,
                    0, 0
                );

                var documentId = DocumentService.Current.Register(new(id, document));
                project.Documents.Add(documentId);

                if (newDocument.AddRasterLayer)
                {
                    var layerId = DocumentService.Current.TryNewLayerRaster(documentId);
                    var layer = LayerService.Current.Get(documentId, layerId)!;
                    if (layer is RasterLayerModel raster)
                    {
                        raster.PaletteId = PaletteService.Current.List().First().Value.Id;
                    }
                }

                if (newDocument.AddVectorLayer)
                {
                    DocumentService.Current.TryNewLayerVector(documentId);
                }
            }
            catch (System.Exception ex)
            {
                NotificationService.Current.Error($"Failed to create new document: {ex}");
            }
        }

        return id;
    }
}
