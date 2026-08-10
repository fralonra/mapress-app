using System;
using System.Linq;
using Mapress.Backend;
using Mapress.Models;

namespace Mapress.Services;

public sealed class ProjectService : StoreServiceBase<ProjectModel>
{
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

        foreach (var document in data.GetDocuments())
        {
            RegisterDocument(id, document);
        }

        return id;
    }

    public override void Remove(Guid id)
    {
        foreach (var documentId in Get(id)!.Documents.ToArray())
        {
            DocumentService.Current.Remove(documentId);
        }

        base.Remove(id);
    }

    public Guid? NewDocument(Guid id)
    {
        var project = Get(id)!;

        try
        {
            var idx = project.TryNewDocument();
            if (idx is ulong index)
            {
                var document = project.TryGetDocument(index)!;
                document.SetName("Untitled Document");
                document.SetWidth(SettingService.Current.AppSettings.DocumentWidth);
                document.SetHeight(SettingService.Current.AppSettings.DocumentHeight);

                var documentId = DocumentService.Current.Register(new(document));
                Get(id)!.Documents.Add(documentId);

                return documentId;
            }
        }
        catch (Backend.Exception ex)
        {
            Serilog.Log.Error($"Failed to create new document: {ex}");
        }

        return null;
    }

    public void RemoveDocument(Guid projectId, Guid documentId)
    {
        var project = Get(projectId)!;

        var index = project.Documents
            .Select((id, idx) => new { id, idx })
            .FirstOrDefault(x => x.id == documentId)?.idx ?? -1;

        if (index < 0)
        {
            throw new ApplicationException($"Cannot find document with id {documentId}");
        }

        try
        {
            project.TryRemoveDocument((ulong)index);
            project.Documents.Remove(documentId);
            DocumentService.Current.Remove(documentId);
        }
        catch (Backend.Exception) { }
    }

    private void RegisterDocument(Guid id, Document document)
    {
        var documentId = DocumentService.Current.Register(new(document));

        Get(id)!.Documents.Add(documentId);
    }
}