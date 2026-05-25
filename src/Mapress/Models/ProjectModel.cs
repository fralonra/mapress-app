using System;
using System.ComponentModel;
using Mapress.Backend;

namespace Mapress.Models;

public sealed class ProjectModel(Project data)
{
    private readonly Project _data = data;

    public Guid? Document
    {
        get;
        set
        {
            if (field != value)
            {
                field = value;
                PropChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Document)));
            }
        }
    }
    public string? Author
    {
        get => _data.GetAuthor();
        set
        {
            if (Author != value)
            {
                _data.SetAuthor(value);
                PropChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Author)));
            }
        }
    }
    public string Name
    {
        get => _data.GetName();
        set
        {
            if (Name != value)
            {
                _data.SetName(value);
                PropChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Name)));
            }
        }
    }

    public event PropertyChangedEventHandler? PropChanged;

    public Document? GetDocument(ulong index)
    {
        return _data.GetDocument(index);
    }

    public ulong? NewDocument()
    {
        return _data.NewDocument();
    }

    public bool RemoveDocument(ulong index)
    {
        return _data.RemoveDocument(index);
    }
}