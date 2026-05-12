using System;
using System.ComponentModel;
using Mapress.Backend;

namespace Mapress.Models;

public sealed class DocumentModel(Document data)
{
    private readonly Document _data = data;
    public Document Data => _data;

    public Guid? Layer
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

    public Layer? GetLayer(ulong id)
    {
        return _data.GetLayer(id);
    }

    public ulong? NewLayerRaster()
    {
        return _data.NewLayerRaster();
    }

    public ulong? NewLayerVector()
    {
        return _data.NewLayerVector();
    }

    public bool RemoveLayer(ulong id)
    {
        return _data.RemoveLayer(id);
    }
}