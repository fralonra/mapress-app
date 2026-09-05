using System;
using System.Collections.ObjectModel;
using Mapress.Backend;
using Mapress.Common;

namespace Mapress.Models;

public sealed class ProjectModel(Project data) : NotifyPropChanged
{
    public Project Data { get; } = data;

    public ObservableCollection<Guid> Documents = [];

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

    public ulong GetDocumentCount()
    {
        return Data.GetDocumentCount();
    }

    public Document[] GetDocuments()
    {
        return Data.GetDocuments();
    }

    /// <exception cref="Backend.Exception"></exception>
    public Document TryGetDocument(ulong index)
    {
        return Data.GetDocument(index);
    }

    /// <exception cref="Backend.Exception"></exception>
    public External TryLoadExternalImage(string path)
    {
        return Data.LoadExternalImage(path);
    }

    /// <exception cref="Backend.Exception"></exception>
    public ulong TryNewDocument()
    {
        return Data.NewDocument();
    }

    /// <exception cref="Backend.Exception"></exception>
    public void TryRemoveDocument(ulong index)
    {
        Data.RemoveDocument(index);
    }

    /// <exception cref="Backend.Exception"></exception>
    public void TrySave(string path)
    {
        BackendMethods.SaveProject(Data, path);
    }
}