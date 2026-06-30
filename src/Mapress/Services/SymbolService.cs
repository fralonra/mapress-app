using System;
using System.Collections.Generic;
using System.Linq;
using DynamicData.Kernel;
using Mapress.Backend;
using Mapress.Models;

namespace Mapress.Services;

public sealed class SymbolSetService : StoreServiceBase<SymbolSetModel>
{
    public static SymbolSetService Current { get; } = new();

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

    public List<SymbolModel> Symbols()
    {
        return List()
            .Select(pair => pair.Value)
            .Select(symbolSet => symbolSet.Symbols())
            .SelectMany(symbols => symbols)
            .AsList();
    }

    public List<SymbolModel> SymbolPoints()
    {
        return List()
            .Select(pair => pair.Value)
            .Select(symbolSet => symbolSet.SymbolPoints())
            .SelectMany(symbols => symbols)
            .AsList();
    }

    public static void LoadBuiltinResources()
    {
    }
}