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

    private ProjectService() { }

    public override void Clear()
    {
        foreach (var id in _store.Keys)
        {
            Remove(id);
        }
        base.Clear();
    }

    public override Guid Register(ProjectModel data)
    {
        var id = base.Register(data);

        var docs = new ObservableCollection<Guid>([]);
        foreach (var doc in data.GetDocuments())
        {
            var documentId = DocumentService.Current.Register(new(doc));
            docs.Add(documentId);
        }
        _documentMap.Add(id, docs);

        return id;
    }

    public override void Remove(Guid id)
    {
        foreach (var documentId in _documentMap[id])
        {
            DocumentService.Current.Remove(documentId);
        }
        _documentMap.Remove(id);

        base.Remove(id);
    }

    public ReadOnlyObservableCollection<Guid> GetDocuments(Guid id)
    {
        return new(_documentMap[id]);
    }

    public Guid GetDocumentIdOfIndex(Guid id, ulong index)
    {
        return _documentMap[id][(int)index];
    }

    public bool HasDocument(Guid projectId, Guid documentId)
    {
        return _documentMap[projectId].Contains(documentId);
    }

    public Guid? NewDocument(Guid projectId)
    {
        var project = Get(projectId)!;

        var idx = project.NewDocument();
        if (idx is ulong index)
        {
            var document = project.GetDocument(index)!;
            document.SetName("Untitled Document");
            document.SetWidth(SettingService.Current.AppSettings.DocumentWidth);
            document.SetHeight(SettingService.Current.AppSettings.DocumentHeight);

            var documentId = DocumentService.Current.Register(new(document));
            _documentMap.GetValueOrDefault(projectId)!.Add(documentId);

            return documentId;
        }

        return null;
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

        if (!project.RemoveDocument((ulong)index))
        {
            return;
        }

        documents.Remove(documentId);
        DocumentService.Current.Remove(documentId);
    }
}