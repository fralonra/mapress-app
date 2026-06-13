using System;
using Mapress.Backend;
using Mapress.Common;

namespace Mapress.Models;

public sealed class ProjectModel(Project data) : NotifyPropChanged
{
    public Project Data { get; } = data;

    public Guid? Document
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
    public string? Author
    {
        get => Data.GetAuthor();
        set
        {
            if (Author != value)
            {
                Data.SetAuthor(value);
                OnPropChanged();
            }
        }
    }
    public string Name
    {
        get => Data.GetName();
        set
        {
            if (Name != value)
            {
                Data.SetName(value);
                OnPropChanged();
            }
        }
    }

    public Document? GetDocument(ulong index)
    {
        return Data.GetDocument(index);
    }

    public ulong GetDocumentCount()
    {
        return Data.GetDocumentCount();
    }

    public Document[] GetDocuments()
    {
        return Data.GetDocuments();
    }

    public ulong? NewDocument()
    {
        return Data.NewDocument();
    }

    public bool RemoveDocument(ulong index)
    {
        return Data.RemoveDocument(index);
    }

    public void Save(string path)
    {
        Data.Save(path);
    }
}