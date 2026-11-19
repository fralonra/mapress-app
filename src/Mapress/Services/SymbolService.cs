using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using Mapress.Backend;
using Mapress.Models;

namespace Mapress.Services;

public sealed class SymbolSetService : StoreServiceBase<SymbolSetModel>
{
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

        return data.Id;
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

    public Guid New()
    {
        var symbolSet = new SymbolSet();

        var model = new SymbolSetModel(symbolSet);
        var id = Register(model);

        model.Name = "SymbolSet " + id.ToString()[..8];

        return id;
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

    public BlockSymbolModel[] SymbolBlocks()
    {
        return [.. List()
            .Select(pair => pair.Value)
            .Select(symbolSet => symbolSet.SymbolBlocks().Select(symbol => new BlockSymbolModel(symbol)))
            .SelectMany(symbols => symbols)];
    }

    public LineSymbolModel[] SymbolLines()
    {
        return [.. List()
            .Select(pair => pair.Value)
            .Select(symbolSet => symbolSet.SymbolLines().Select(symbol => new LineSymbolModel(symbol)))
            .SelectMany(symbols => symbols)];
    }

    public PointSymbolModel[] SymbolPoints()
    {
        return [.. List()
            .Select(pair => pair.Value)
            .Select(symbolSet => symbolSet.SymbolPoints().Select(symbol => new PointSymbolModel(symbol)))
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