using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using Mapress.Backend;

namespace Mapress.Models;

public sealed class ProjectModel(Project data)
{
    private readonly Project _data = data;

    public Project Data => _data;
    public readonly ObservableCollection<DocumentModel> Documents = new(data.GetDocuments().Select(document => new DocumentModel(document)));

    public DocumentModel? Document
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
    public string Author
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
}