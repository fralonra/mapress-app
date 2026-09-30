using System;
using Mapress.Backend;
using Mapress.Common;

namespace Mapress.Models;

public sealed class PaletteModel : NotifyPropChanged
{
    public Palette Data { get; }
    public Uri? FileUri;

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

    public void AddStopColor(double max, Color color, Color? border)
    {
        Data.AddStopColor(max, color, border);
    }

    public void AddStopGradient(double max, double min, Color from, Color to, GradientFormula formula, Color? border)
    {
        Data.AddStopGradient(max, min, from, to, formula, border);
    }

    public void ClearStops()
    {
        Data.ClearStops();
    }

    public void RemoveStop(PaletteStop stop)
    {
        Data.RemoveStop(stop);
    }

    public PaletteStop[] Stops()
    {
        return [.. Data.GetStops()];
    }

    /// <exception cref="ApplicationException"></exception>
    /// <exception cref="Backend.Exception"></exception>
    public void TrySave()
    {
        if (FileUri is null)
        {
            throw new ApplicationException("'FileUri' property of PaletteModel should not be null when invoking TrySave method");
        }

        Data.Save(FileUri.LocalPath);
    }
}

public sealed class PaletteStopModel(PaletteStop data) : NotifyPropChanged
{
    public PaletteStop Data { get; } = data;

    public Color? Border => Data.GetBorder();
    public Color Color => Data.GetColor();
    public double Max => Data.GetMax();
}