using System;
using Mapress.Backend;
using Mapress.Models;

namespace Mapress.Services;

public sealed class PaletteService : StoreServiceBase<PaletteModel>
{
    public static PaletteService Current { get; } = new();

    private PaletteService()
    {
    }

    public override Guid Register(PaletteModel data)
    {
        if (_store.ContainsKey(data.Id))
        {
            Serilog.Log.Warning($"Register palette failed: {typeof(PaletteModel)} {data.Id} already existed");
            return default;
        }

        _store.Add(data.Id, data);
        Serilog.Log.Information($"Register: {typeof(PaletteModel)} {data.Id}");

        return data.Id;
    }

    public Guid Duplicate(Guid otherId)
    {
        var other = Get(otherId)!;

        var palette = new Palette();
        // TODO
        foreach (var stop in other.Stops())
        {
            palette.AddStopColor(stop.GetMax(), stop.GetColor(), stop.GetBorder());
        }

        var model = new PaletteModel(palette);
        var id = Register(model);

        model.Name = "Palette " + id.ToString()[..8];

        return id;
    }

    public Guid New()
    {
        var palette = new Palette();
        palette.AddStopColor(0, new Color(255, 255, 255, 255), null);

        var model = new PaletteModel(palette);
        var id = Register(model);

        model.Name = "Palette " + id.ToString()[..8];

        return id;
    }

    public static void LoadBuiltinResources()
    {
        {
            var palette = new Palette();
            palette.SetName("Default Terrain");

            palette.AddStopColor(0, new Color(30, 144, 255, 255), new Color(30, 90, 255, 255));
            palette.AddStopColor(0.25, new Color(0, 100, 0, 255), null);
            palette.AddStopColor(0.5, new Color(139, 69, 19, 255), null);
            palette.AddStopColor(1, new Color(128, 128, 128, 255), null);

            var model = new PaletteModel(palette)
            {
                IsBuiltin = true
            };
            Current.Register(model);
        }

        {
            var palette = new Palette();
            palette.SetName("Default Terrain 2");

            palette.AddStopColor(0, new Color(182, 227, 219, 255), new Color(30, 90, 255, 255));
            palette.AddStopColor(0.25, new Color(181, 186, 97, 255), null);
            palette.AddStopColor(0.5, new Color(114, 84, 40, 255), null);
            palette.AddStopColor(0.75, new Color(124, 141, 76, 255), null);
            palette.AddStopColor(1, new Color(229, 217, 194, 255), null);

            var model = new PaletteModel(palette)
            {
                IsBuiltin = true
            };
            Current.Register(model);
        }
    }
}