using System;
using Mapress.Backend;
using Mapress.Models;
using Mapress.ResourcePacker;

namespace Mapress.Services;

public sealed class PaletteService : StoreServiceBase<PaletteModel>
{
    public static PaletteService Current { get; } = new();

    public Guid Duplicate(Guid otherId)
    {
        var other = Get(otherId)!;

        var palette = new Palette();
        foreach (var stop in other.Stops())
        {
            palette.NewStop(stop.Max, stop.Color, stop.Border);
        }

        var model = new PaletteModel(palette);
        var id = Register(model);

        model.Name = "Palette " + id.ToString()[..8];

        return id;
    }

    public Guid New()
    {
        var palette = new Palette();
        palette.NewStop(0, new Color(255, 255, 255, 255), null);

        var model = new PaletteModel(palette);
        var id = Register(model);

        model.Name = "Palette " + id.ToString()[..8];

        return id;
    }

    public void LoadBuiltinResources()
    {
    }
}