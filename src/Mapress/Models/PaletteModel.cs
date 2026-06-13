using System.Collections.Generic;
using System.Linq;
using Mapress.Backend;
using Mapress.Common;

namespace Mapress.Models;

public sealed class PaletteModel(Palette data) : NotifyPropChanged
{
    public Palette Data { get; } = data;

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

    public List<PaletteStopModel> Stops()
    {
        return [.. Data.GetStops().Select(x => new PaletteStopModel(x))];
    }
}

public sealed class PaletteStopModel(PaletteStop data) : NotifyPropChanged
{
    public PaletteStop Data { get; } = data;

    public Color? Border
    {
        get => Data.GetBorder();
        set
        {
            if (Border != value)
            {
                Data.SetBorder(value);
                OnPropChanged();
            }
        }
    }
    public Color? Color
    {
        get => Data.GetColor();
        set
        {
            if (Color != value && value != null)
            {
                Data.SetColor(value);
                OnPropChanged();
            }
        }
    }
    public double Max
    {
        get => Data.GetMax();
        set
        {
            if (Max != value)
            {
                Data.SetMax(value);
                OnPropChanged();
            }
        }
    }
}