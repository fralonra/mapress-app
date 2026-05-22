using System;
using System.ComponentModel;
using Mapress.Backend;

namespace Mapress.Models;

public abstract class LayerModel(Layer data)
{
    protected readonly Layer _data = data;

    public ulong Id => _data.GetId();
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
    public bool Visible
    {
        get => _data.GetVisible();
        set
        {
            if (Visible != value)
            {
                _data.SetVisible(value);
                PropChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Visible)));
            }
        }
    }
    public double Opacity
    {
        get => _data.GetOpacity();
        set
        {
            if (Opacity != value)
            {
                _data.SetOpacity(value);
                PropChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Opacity)));
            }
        }
    }
    public bool Locked
    {
        get => field;
        set
        {
            if (field != value)
            {
                field = value;
                PropChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Locked)));
            }
        }
    }

    public bool IsRaster()
    {
        return _data.IsRaster();
    }

    public bool IsVector()
    {
        return _data.IsVector();
    }

    public event PropertyChangedEventHandler? PropChanged;
}

public sealed class RasterLayerModel(Layer data) : LayerModel(data)
{
    public bool Rational { get; set; } = false;
    // public Range Range { get; set; } = new Range(-1.0, 1.0);

    public VecRaw? RasterRaw()
    {
        return _data.GetRaster();
    }

    public void SetPalette(Palette palette)
    {
        _data.SetPalette(palette);
    }
}

public sealed class VectorLayerModel(Layer data) : LayerModel(data)
{
}