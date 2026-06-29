using System;
using System.Collections.Generic;
using System.Linq;
using Mapress.Backend;
using Mapress.Common;

namespace Mapress.Models;

public sealed class PaletteModel : NotifyPropChanged
{
    public Palette Data { get; }
    public Guid Id { get; }
    public bool IsBuiltin { get; set; }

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

    public PaletteModel(Palette data)
    {
        Data = data;

        var rawId = Data.GetId();
        if (Guid.TryParse(rawId, out Guid id))
        {
            Id = id;
        }
        else
        {
            throw new ApplicationException($"Failed to parse palette Guid from string: {rawId}");
        }
    }

    public List<PaletteStopModel> Stops()
    {
        return [.. Data.GetStops().Select(x => new PaletteStopModel(x))];
    }
}

public sealed class PaletteStopModel(PaletteStop data) : NotifyPropChanged
{
    public PaletteStop Data { get; } = data;

    public Color? Border => Data.GetBorder();
    /// <exception cref="Backend.Exception"></exception>
    public Color? Color => Data.GetColor();
    public double Max => Data.GetMax();
}