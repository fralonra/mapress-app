using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using Mapress.Backend;
using Mapress.Models;
using Mapress.ViewModels;

namespace Mapress.Services;

public interface IPaletteItemChangedNotify
{
    void OnPaletteItemChanged(Guid id);
}

public interface IPaletteChangedNotify
{
    void OnPaletteRegistered(Guid id);
    void OnPaletteRemoved(Guid id);
}

public sealed class PaletteService : StoreServiceBase<PaletteModel>
{
    private readonly List<IPaletteItemChangedNotify> _paletteItemWatchers = [];
    private readonly List<IPaletteChangedNotify> _paletteWatchers = [];

    public ObservableCollection<PaletteViewModel> PaletteViewModels { get; } = [];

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

        PaletteViewModels.Add(new PaletteViewModel(data.Id));

        foreach (var watcher in _paletteWatchers)
        {
            watcher.OnPaletteRegistered(data.Id);
        }

        return data.Id;
    }

    public override void Remove(Guid id)
    {
        base.Remove(id);

        for (var i = 0; i < PaletteViewModels.Count; i++)
        {
            var item = PaletteViewModels[i];
            if (item.Id == id)
            {
                PaletteViewModels.Remove(item);
                break;
            }
        }

        foreach (var watcher in _paletteWatchers)
        {
            watcher.OnPaletteRemoved(id);
        }
    }

    public Guid Duplicate(Guid originId)
    {
        var origin = Get(originId)!;

        var palette = new Palette();
        foreach (var iso in origin.IsoLines())
        {
            palette.AddIsoLine(iso.Value, iso.Stroke);
        }
        var bands = origin.Bands();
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

    public void MarkPaletteUpdated(Guid id)
    {
        foreach (var watcher in _paletteItemWatchers)
        {
            watcher.OnPaletteItemChanged(id);
        }
    }

    public Guid New()
    {
        var palette = new Palette();

        var model = new PaletteModel(palette);
        var id = Register(model);

        model.Name = "Palette " + id.ToString()[..8];

        return id;
    }

    public void RegisterPaletteItemWatcher(IPaletteItemChangedNotify watcher)
    {
        _paletteItemWatchers.Add(watcher);
    }

    public void RegisterPaletteWatcher(IPaletteChangedNotify watcher)
    {
        _paletteWatchers.Add(watcher);
    }

    public void UnRegisterPaletteItemWatcher(IPaletteItemChangedNotify watcher)
    {
        _paletteItemWatchers.Remove(watcher);
    }

    public void UnRegisterPaletteWatcher(IPaletteChangedNotify watcher)
    {
        _paletteWatchers.Remove(watcher);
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