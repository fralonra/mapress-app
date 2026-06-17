using System;
using Mapress.Backend;
using Mapress.Models;

namespace Mapress.Services;

public sealed class PaletteService : StoreServiceBase<PaletteModel>
{
    public static PaletteService Current { get; } = new();

    private PaletteService() { }

    public override Guid Register(PaletteModel data)
    {
        if (_store.ContainsKey(data.Id))
        {
            Serilog.Log.Warning($"Register palette failed: {typeof(PaletteModel)} {data.Id} already existed");
            return default;
        }
        _store.Add(data.Id, data);

        return data.Id;
    }

    public Guid Duplicate(Guid otherId)
    {
        var other = Get(otherId)!;

        var palette = new Palette();
        // TODO
        foreach (var stop in other.Stops())
        {
            palette.NewStopColor(stop.Max, stop.Color, stop.Border);
        }

        var model = new PaletteModel(palette);
        var id = Register(model);

        model.Name = "Palette " + id.ToString()[..8];

        return id;
    }

    public Guid New()
    {
        var palette = new Palette();
        palette.NewStopColor(0, new Color(255, 255, 255, 255), null);

        var model = new PaletteModel(palette);
        var id = Register(model);

        model.Name = "Palette " + id.ToString()[..8];

        return id;
    }

    public void LoadBuiltinResources()
    {
    }
}