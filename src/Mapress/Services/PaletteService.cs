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
        var palette = new Palette();
        palette.NewStop(0, new Color(30, 144, 255, 255), new Color(30, 90, 255, 255));
        palette.NewStop(0.25, new Color(0, 100, 0, 255), null);
        palette.NewStop(0.5, new Color(139, 69, 19, 255), null);
        palette.NewStop(1, new Color(128, 128, 128, 255), null);

        var model = new PaletteModel(palette)
        {
            Name = "Default Terrain"
        };
        Register(model);

        Packer.WriteJsonAsync("palettes.json", palette);
    }
}