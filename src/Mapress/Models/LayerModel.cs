using System;
using System.Collections.ObjectModel;
using Mapress.Backend;
using Mapress.Common;

namespace Mapress.Models;

public abstract class LayerModel(Guid documentId, Layer data) : NotifyPropChanged
{
    public Layer Data { get; } = data;

    public ulong Id => Data.GetId();
    public Guid DocumentId { get; } = documentId;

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
    public bool Visible
    {
        get => Data.GetVisible();
        set
        {
            if (Visible != value)
            {
                Data.SetVisible(value);
                OnPropChanged();
            }
        }
    }
    public double Opacity
    {
        get => Data.GetOpacity();
        set
        {
            if (Opacity != value)
            {
                Data.SetOpacity(value);
                OnPropChanged();
            }
        }
    }
    public bool Locked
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

    public bool IsRaster()
    {
        return Data.IsRaster();
    }

    public bool IsVector()
    {
        return Data.IsVector();
    }
}

public sealed class RasterLayerModel : LayerModel
{
    private Guid _paletteId;

    public Guid PaletteId
    {
        get => _paletteId;
        set
        {
            if (_paletteId != value)
            {
                try
                {
                    Data.SetPalette(value.ToString());
                    _paletteId = value;

                    OnPropChanged();
                }
                catch (System.Exception ex)
                {
                    Serilog.Log.Error($"Failed to set palette id {value}: {ex}");
                }
            }
        }
    }
    public bool Rational = false;

    public RasterLayerModel(
        Guid documentId,
        Layer data
    ) : base(
        documentId,
        data
    )
    {
        try
        {
            var rawId = Data.GetPalette();
            if (Guid.TryParse(rawId, out Guid id))
            {
                _paletteId = id;
            }
        }
        catch (System.Exception)
        {
        }
    }

    /// <exception cref="Backend.Exception"></exception>
    public VecRaw TryRasterRaw()
    {
        return Data.GetRaster();
    }

    /// <exception cref="Backend.Exception"></exception>
    public void TrySetRaster(double[] raster)
    {
        Data.SetRaster(raster);
    }
}

public sealed class VectorLayerModel(
    Guid documentId,
    Layer data
) : LayerModel(
    documentId,
    data
)
{
    public ObservableCollection<ulong> Marks { get; } = [];

    /// <exception cref="Backend.Exception"></exception>
    public Mark[] TryGetMarks()
    {
        return [.. Data.GetMarks()];
    }

    /// <exception cref="Backend.Exception"></exception>
    public void TryMoveMark(ulong from, ulong to)
    {
        Data.MoveMark(from, to);
    }
}