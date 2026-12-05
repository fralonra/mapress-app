using System;
using System.Collections.ObjectModel;
using Mapress.Backend;
using Mapress.Common;

namespace Mapress.Models;

public sealed class ProjectModel(Project data) : NotifyPropChanged
{
    public Project Data { get; } = data;
    public Uri? FileUri;

    public bool HasUnsavedMetaChanges { get; private set; }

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

                HasUnsavedMetaChanges = true;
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

                HasUnsavedMetaChanges = true;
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

    public void MarkChangesSaved()
    {
        HasUnsavedMetaChanges = false;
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

    /// <exception cref="ApplicationException"></exception>
    /// <exception cref="Backend.Exception"></exception>
    public void TrySave()
    {
        if (FileUri is null)
        {
            throw new ApplicationException("'FileUri' property of ProjectModel should not be null when invoking TrySave method");
        }

        BackendMethods.SaveProject(Data, FileUri.LocalPath);
    }
}