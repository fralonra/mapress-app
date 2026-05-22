using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using Mapress.Models;
using Mapress.Settings;

namespace Mapress.Services;

public sealed class ProjectService : StoreServiceBase<ProjectModel>
{
    private readonly Dictionary<Guid, ObservableCollection<Guid>> _documentMap = [];

    public static ProjectService Current { get; } = new();

    public override void Remove(Guid id)
    {
        base.Remove(id);
        _documentMap.Remove(id);
    }

    public ReadOnlyObservableCollection<Guid> GetDocuments(Guid id)
    {
        if (!_documentMap.ContainsKey(id))
        {
            _documentMap.Add(id, []);
        }
        return new(_documentMap[id]);
    }

    public Guid? NewDocument(Guid projectId)
    {
        var project = Get(projectId)!;

        var idx = project.NewDocument();
        if (idx is uint index)
        {
            var doc = project.GetDocument(index)!;
            doc.SetName("Untitled Document");
            doc.SetWidth(DefaultValues.DocumentWidth);
            doc.SetHeight(DefaultValues.DocumentHeight);

            var service = DocumentService.Current;
            var documentId = service.Register(new DocumentModel(doc));
            if (!_documentMap.ContainsKey(projectId))
            {
                _documentMap.Add(projectId, []);
            }

            var layerId = service.NewLayerRaster(documentId);
            if (layerId is Guid id)
            {
                var layer = LayerService.Current.Get(id)!;
                if (layer is RasterLayerModel model)
                {
                    model.SetPalette(PaletteService.Current.List().First().Value.Data);
                }
            }
            service.NewLayerVector(documentId);

            _documentMap.GetValueOrDefault(projectId)!.Add(documentId);
            return documentId;
        }

        return null;
    }

    public Guid? NewDocumentAndSetCurrent(Guid projectId)
    {
        var project = Get(projectId)!;

        var documentId = NewDocument(projectId);
        project.Document = documentId;

        return documentId;
    }

    public void RemoveDocument(Guid projectId, Guid documentId)
    {
        var project = Get(projectId)!;

        var documents = _documentMap.GetValueOrDefault(projectId)!;
        var index = documents
            .Select((id, idx) => new { id, idx })
            .FirstOrDefault(x => x.id == documentId)?.idx ?? -1;

        if (index < 0)
        {
            throw new ApplicationException($"Cannot find document with id {documentId}");
        }

        if (!project.RemoveDocument((uint)index))
        {
            return;
        }

        documents.Remove(documentId);
        DocumentService.Current.Remove(documentId);
    }
}