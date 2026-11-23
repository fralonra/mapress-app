using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using Mapress.Backend;
using Mapress.Models;
using Mapress.ViewModels;

namespace Mapress.Services;

public interface ISymbolChangedNotify
{
    void OnSymbolChanged(Guid symbolSetId, ulong symbolId);
}

public interface ISymbolSetChangedNotify
{
    void OnSymbolSetRegistered(Guid id);
    void OnSymbolSetRemoved(Guid id);
}

public sealed class SymbolSetService : StoreServiceBase<SymbolSetModel>
{
    private readonly List<ISymbolChangedNotify> _symbolWatchers = [];
    private readonly List<ISymbolSetChangedNotify> _symbolSetWatchers = [];

    public static ObservableCollection<BlockSymbolViewModel> Blocks { get; private set; } = [];
    public static ObservableCollection<LineSymbolViewModel> Lines { get; private set; } = [];
    public static ObservableCollection<PointSymbolViewModel> Points { get; private set; } = [];

    public static SymbolSetService Current { get; } = new();

    public ulong? LastBlockSymbol;
    public Guid? LastBlockSymbolSet;

    public ulong? LastLineSymbol;
    public Guid? LastLineSymbolSet;

    public ulong? LastPointSymbol;
    public Guid? LastPointSymbolSet;

    private SymbolSetService()
    {
    }

    public override Guid Register(SymbolSetModel data)
    {
        if (_store.ContainsKey(data.Id))
        {
            Serilog.Log.Warning($"Register symbol set failed: {typeof(SymbolSetModel)} {data.Id} already existed");
            return default;
        }

        _store.Add(data.Id, data);
        Serilog.Log.Information($"Register: {typeof(SymbolSetModel)} {data.Id}");

        Blocks = new ObservableCollection<BlockSymbolViewModel>(SymbolBlocks());
        Lines = new ObservableCollection<LineSymbolViewModel>(SymbolLines());
        Points = new ObservableCollection<PointSymbolViewModel>(SymbolPoints());

        foreach (var watcher in _symbolSetWatchers)
        {
            watcher.OnSymbolSetRegistered(data.Id);
        }

        return data.Id;
    }

    public override void Remove(Guid id)
    {
        base.Remove(id);

        Blocks = new ObservableCollection<BlockSymbolViewModel>(SymbolBlocks());
        Lines = new ObservableCollection<LineSymbolViewModel>(SymbolLines());
        Points = new ObservableCollection<PointSymbolViewModel>(SymbolPoints());

        foreach (var watcher in _symbolSetWatchers)
        {
            watcher.OnSymbolSetRemoved(id);
        }
    }

    public Guid Duplicate(Guid originId)
    {
        var origin = Get(originId)!;
        var symbolSet = BackendMethods.CloneSymbolSet(origin.Data);

        var model = new SymbolSetModel(symbolSet);
        var id = Register(model);

        model.Name = "SymbolSet " + id.ToString()[..8];

        return id;
    }

    public void MarkSymbolChanged(Guid symbolSetId, ulong symbolId)
    {
        foreach (var watcher in _symbolWatchers)
        {
            watcher.OnSymbolChanged(symbolSetId, symbolId);
        }
    }

    public Guid New()
    {
        var symbolSet = new SymbolSet();

        var model = new SymbolSetModel(symbolSet);
        var id = Register(model);

        model.Name = "SymbolSet " + id.ToString()[..8];

        return id;
    }

    public void RegisterSymbolWatcher(ISymbolChangedNotify watcher)
    {
        _symbolWatchers.Add(watcher);
    }

    public void RegisterSymbolSetWatcher(ISymbolSetChangedNotify watcher)
    {
        _symbolSetWatchers.Add(watcher);
    }

    public SymbolModel[] Symbols()
    {
        return [.. List()
            .Select(pair => pair.Value)
            .Select(symbolSet => symbolSet.Symbols().Select(symbol => {
                if (symbol.IsBlock()) {
                    return (SymbolModel)new BlockSymbolModel(symbol);
                }
                if (symbol.IsLine()) {
                    return new LineSymbolModel(symbol);
                }
                if (symbol.IsPoint()) {
                    return new PointSymbolModel(symbol);
                }
                throw new UnreachableException("THIS SHOULD NOT HAPPEN");
            }))
            .SelectMany(symbols => symbols)];
    }

    public void UnRegisterSymbolWatcher(ISymbolChangedNotify watcher)
    {
        _symbolWatchers.Remove(watcher);
    }

    public void UnRegisterSymbolSetWatcher(ISymbolSetChangedNotify watcher)
    {
        _symbolSetWatchers.Remove(watcher);
    }

    private BlockSymbolViewModel[] SymbolBlocks()
    {
        return [.. List()
            .Select(pair => pair.Value)
            .Select(symbolSet => symbolSet.SymbolBlocks()
                .Select(symbol => new BlockSymbolViewModel(new BlockSymbolModel(symbol)))
            )
            .SelectMany(symbols => symbols)];
    }

    private LineSymbolViewModel[] SymbolLines()
    {
        return [.. List()
            .Select(pair => pair.Value)
            .Select(symbolSet => symbolSet.SymbolLines().Select(
                symbol => new LineSymbolViewModel(new LineSymbolModel(symbol)))
            )
            .SelectMany(symbols => symbols)];
    }

    private PointSymbolViewModel[] SymbolPoints()
    {
        return [.. List()
            .Select(pair => pair.Value)
            .Select(symbolSet => symbolSet.SymbolPoints().Select(
                symbol => new PointSymbolViewModel(new PointSymbolModel(symbol)))
            )
            .SelectMany(symbols => symbols)];
    }

    public static void LoadBuiltinResources()
    {
        foreach (var symbolSet in BackendMethods.BuiltinSymbolSets())
        {
            var model = new SymbolSetModel(symbolSet)
            {
                IsBuiltin = true
            };

            Current.Register(model);
        }
    }

    public static void LoadExternalResources()
    {
        foreach (string file in Directory.EnumerateFiles(SettingService.SymbolSetFolder, "*.yaml"))
        {
            try
            {
                var symbolSet = BackendMethods.LoadSymbolSet(file);
                var model = new SymbolSetModel(symbolSet)
                {
                    FileUri = new Uri(file)
                };

                Current.Register(model);
            }
            catch (System.Exception) { }
        }
    }
}