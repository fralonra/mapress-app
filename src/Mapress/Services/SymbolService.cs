using System;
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
            .Select(symbolSet => symbolSet.Symbols().Select(symbol => new SymbolModel(symbol)))
            .SelectMany(symbols => symbols)];
    }

    public SymbolModel[] SymbolBlocks()
    {
        return [.. List()
            .Select(pair => pair.Value)
            .Select(symbolSet => symbolSet.SymbolBlocks().Select(symbol => new SymbolModel(symbol)))
            .SelectMany(symbols => symbols)];
    }

    public SymbolModel[] SymbolLines()
    {
        return [.. List()
            .Select(pair => pair.Value)
            .Select(symbolSet => symbolSet.SymbolLines().Select(symbol => new SymbolModel(symbol)))
            .SelectMany(symbols => symbols)];
    }

    public SymbolModel[] SymbolPoints()
    {
        return [.. List()
            .Select(pair => pair.Value)
            .Select(symbolSet => symbolSet.SymbolPoints().Select(symbol => new SymbolModel(symbol)))
            .SelectMany(symbols => symbols)];
    }

    public static void LoadBuiltinResources()
    {
    }
}