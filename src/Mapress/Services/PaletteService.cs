using System;
using System.IO;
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
        foreach (var palette in BackendMethods.BuiltinPalettes())
        {
            var model = new PaletteModel(palette)
            {
                IsBuiltin = true
            };

            Current.Register(model);
        }
    }

    public static void LoadExternalResources()
    {
        foreach (string file in Directory.EnumerateFiles(SettingService.PaletteFolder, "*.yaml"))
        {
            try
            {
                var palette = BackendMethods.LoadPalette(file);
                var model = new PaletteModel(palette)
                {
                    FileUri = new Uri(file)
                };

                Current.Register(model);
            }
            catch (System.Exception) { }
        }
    }
}