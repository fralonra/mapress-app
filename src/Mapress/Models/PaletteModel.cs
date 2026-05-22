using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using Mapress.Backend;

namespace Mapress.Models;

public sealed class PaletteModel(Palette data)
{
    private readonly Palette _data = data;
    public Palette Data => _data;

    public string Name
    {
        get;
        set
        {
            if (field != value)
            {
                field = value;
                PropChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Name)));
            }
        }
    } = string.Empty;

    public List<PaletteStopModel> Stops()
    {
        return [.. Data.GetStops().Select(x => new PaletteStopModel(x))];
    }

    public event PropertyChangedEventHandler? PropChanged;
}

public sealed class PaletteStopModel(PaletteStop data)
{
    private readonly PaletteStop _data = data;

    public Color? Border
    {
        get => _data.GetBorder();
        set
        {
            if (Border != value)
            {
                _data.SetBorder(value);
                PropChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Border)));
            }
        }
    }
    public Color Color
    {
        get => _data.GetColor();
        set
        {
            if (Color != value)
            {
                _data.SetColor(value);
                PropChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Color)));
            }
        }
    }
    public double Max
    {
        get => _data.GetMax();
        set
        {
            if (Max != value)
            {
                _data.SetMax(value);
                PropChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Max)));
            }
        }
    }

    public event PropertyChangedEventHandler? PropChanged;
}