using System.ComponentModel;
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

    public event PropertyChangedEventHandler? PropChanged;
}

public sealed class PaletteStopModel(PaletteStop data)
{
    private readonly PaletteStop _data = data;

    public string? Notes
    {
        get;
        set
        {
            if (field != value)
            {
                field = value;
                PropChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Notes)));
            }
        }
    }

    public event PropertyChangedEventHandler? PropChanged;
}