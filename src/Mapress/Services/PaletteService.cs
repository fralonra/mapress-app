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
        foreach (var iso in other.IsoLines())
        {
            palette.AddIsoLine(iso.Value, iso.Stroke);
        }
        var bands = other.Bands();
        for (var i = 0; i < bands.Length; i++)
        {
            var band = bands[i];
            if (band is Band.Color color)
            {
                palette.SetBandColor((ulong)i, color.V1);
            }
        }

        var model = new PaletteModel(palette);
        var id = Register(model);

        model.Name = "Palette " + id.ToString()[..8];

        return id;
    }

    public Guid New()
    {
        var palette = new Palette();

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

            palette.AddIsoLine(0, new Color(30, 90, 255, 255));
            palette.AddIsoLine(0.25, null);
            palette.AddIsoLine(0.5, null);
            palette.AddIsoLine(1, null);
            palette.SetBandColor(0, new Color(30, 144, 255, 255));
            palette.SetBandColor(1, new Color(0, 100, 0, 255));
            palette.SetBandColor(2, new Color(139, 69, 19, 255));
            palette.SetBandColor(3, new Color(128, 128, 128, 255));
            palette.SetBandColor(4, new Color(255, 255, 255, 255));

            var model = new PaletteModel(palette)
            {
                IsBuiltin = true
            };
            Current.Register(model);
        }

        {
            var palette = new Palette();
            palette.SetName("Default Terrain 2");

            palette.AddIsoLine(0, new Color(30, 90, 255, 255));
            palette.AddIsoLine(0.25, null);
            palette.AddIsoLine(0.5, null);
            palette.AddIsoLine(0.75, null);
            palette.AddIsoLine(1, null);
            palette.SetBandColor(0, new Color(182, 227, 219, 255));
            palette.SetBandColor(1, new Color(181, 186, 97, 255));
            palette.SetBandColor(2, new Color(124, 141, 76, 255));
            palette.SetBandColor(3, new Color(229, 217, 194, 255));
            palette.SetBandColor(4, new Color(114, 84, 40, 255));
            palette.SetBandColor(5, new Color(255, 255, 255, 255));

            var model = new PaletteModel(palette)
            {
                IsBuiltin = true
            };
            Current.Register(model);
        }
    }
}