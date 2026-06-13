using System;
using Mapress.Backend;
using Mapress.Common;

namespace Mapress.Models;

public sealed class DocumentModel(Document data) : NotifyPropChanged
{
    public Document Data { get; } = data;

    public Guid? Layer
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
    public ushort Width
    {
        get => Data.GetWidth();
        set
        {
            if (Width != value)
            {
                Data.SetWidth(value);
                OnPropChanged();
            }
        }
    }
    public ushort Height
    {
        get => Data.GetHeight();
        set
        {
            if (Height != value)
            {
                Data.SetHeight(value);
                OnPropChanged();
            }
        }
    }

    public Layer? GetLayer(ulong id)
    {
        return Data.GetLayer(id);
    }

    public Layer[] GetLayers()
    {
        return Data.GetLayers();
    }

    public ulong? NewLayerRaster()
    {
        return Data.NewLayerRaster();
    }

    public ulong? NewLayerVector()
    {
        return Data.NewLayerVector();
    }

    public bool RemoveLayer(ulong id)
    {
        return Data.RemoveLayer(id);
    }
}