using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using Mapress.Backend;

namespace Mapress.Models;

public sealed class DocumentModel(Document data)
{
    private readonly Document _data = data;

    public Document Data => _data;
    public readonly ObservableCollection<LayerModel> Layers = new(data.GetLayers().Select(layer => new LayerModel(layer)));

    public LayerModel? Layer
    {
        get;
        set
        {
            if (field != value)
            {
                field = value;
                PropChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Layer)));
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
    public ushort Width
    {
        get => _data.GetWidth();
        set
        {
            if (Width != value)
            {
                _data.SetWidth(value);
                PropChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Width)));
            }
        }
    }
    public ushort Height
    {
        get => _data.GetHeight();
        set
        {
            if (Height != value)
            {
                _data.SetHeight(value);
                PropChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Height)));
            }
        }
    }

    public event PropertyChangedEventHandler? PropChanged;
}