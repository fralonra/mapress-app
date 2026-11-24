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
    void OnSymbolChanged(SymbolViewModel symbol);
}

public interface ISymbolSetChangedNotify
{
    void OnSymbolSetRegistered(Guid id);
    void OnSymbolSetRemoved(Guid id);
}

public sealed class SymbolSetService : StoreServiceBase<SymbolSetModel>
{
    private readonly Dictionary<Guid, ObservableCollection<SymbolViewModel>> _symbolVMMap = [];

    private readonly List<ISymbolChangedNotify> _symbolWatchers = [];
    private readonly List<ISymbolSetChangedNotify> _symbolSetWatchers = [];

    public static ObservableCollection<BlockSymbolViewModel> Blocks { get; } = [];
    public static ObservableCollection<LineSymbolViewModel> Lines { get; } = [];
    public static ObservableCollection<PointSymbolViewModel> Points { get; } = [];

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

        var vmList = new ObservableCollection<SymbolViewModel>();
        foreach (var symbol in data.Symbols())
        {
            if (symbol.IsBlock())
            {
                var vm = new BlockSymbolViewModel(new BlockSymbolModel(symbol));
                Blocks.Add(vm);
                vmList.Add(vm);
            }
            else if (symbol.IsLine())
            {
                var vm = new LineSymbolViewModel(new LineSymbolModel(symbol));
                Lines.Add(vm);
                vmList.Add(vm);
            }
            else if (symbol.IsPoint())
            {
                var vm = new PointSymbolViewModel(new PointSymbolModel(symbol));
                Points.Add(vm);
                vmList.Add(vm);
            }
        }
        _symbolVMMap.Add(data.Id, vmList);

        foreach (var watcher in _symbolSetWatchers)
        {
            watcher.OnSymbolSetRegistered(data.Id);
        }

        return data.Id;
    }

    public override void Remove(Guid id)
    {
        base.Remove(id);

        var removedList = _symbolVMMap[id];
        foreach (var vm in removedList)
        {
            if (vm is BlockSymbolViewModel block)
            {
                Blocks.Remove(block);
            }
            else if (vm is LineSymbolViewModel line)
            {
                Lines.Remove(line);
            }
            else if (vm is PointSymbolViewModel point)
            {
                Points.Remove(point);
            }
        }

        _symbolVMMap.Remove(id);

        foreach (var watcher in _symbolSetWatchers)
        {
            watcher.OnSymbolSetRemoved(id);
        }
    }

    public void AddViewModel(Guid symbolSetId, SymbolViewModel viewModel)
    {
        _symbolVMMap[symbolSetId].Add(viewModel);
        if (viewModel is BlockSymbolViewModel block)
        {
            Blocks.Add(block);
        }
        else if (viewModel is LineSymbolViewModel line)
        {
            Lines.Add(line);
        }
        else if (viewModel is PointSymbolViewModel point)
        {
            Points.Add(point);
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

    public ObservableCollection<SymbolViewModel> GetSymbols(Guid id)
    {
        return _symbolVMMap[id];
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

    public void RemoveViewModel(Guid symbolSetId, SymbolViewModel viewModel)
    {
        _symbolVMMap[symbolSetId].Remove(viewModel);
        if (viewModel is BlockSymbolViewModel block)
        {
            Blocks.Remove(block);
        }
        else if (viewModel is LineSymbolViewModel line)
        {
            Lines.Remove(line);
        }
        else if (viewModel is PointSymbolViewModel point)
        {
            Points.Remove(point);
        }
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

    public void UpdateSymbol(Guid symbolSetId, ulong symbolId, Symbol symbol)
    {
        Get(symbolSetId)!.SetSymbol(symbolId, symbol);

        var symbols = _symbolVMMap[symbolSetId];
        SymbolViewModel? prevViewModel = null;
        var index = -1;
        for (var i = 0; i < symbols.Count; i++)
        {
            if (symbols[i].SymbolId == symbolId)
            {
                index = i;
                prevViewModel = symbols[i];
                break;
            }
        }

        if (prevViewModel is null || index < 0)
        {
            throw new ApplicationException($"Failed to find symbol: {symbolSetId}-{symbolId}");
        }

        SymbolViewModel? viewModel = null;
        if (symbol.IsBlock())
        {
            viewModel = new BlockSymbolViewModel(new BlockSymbolModel(symbol));
            UpdateTypedList(prevViewModel, (BlockSymbolViewModel)viewModel, Blocks);
        }
        else if (symbol.IsLine())
        {
            viewModel = new LineSymbolViewModel(new LineSymbolModel(symbol));
            UpdateTypedList(prevViewModel, (LineSymbolViewModel)viewModel, Lines);
        }
        else if (symbol.IsPoint())
        {
            viewModel = new PointSymbolViewModel(new PointSymbolModel(symbol));
            UpdateTypedList(prevViewModel, (PointSymbolViewModel)viewModel, Points);
        }

        if (viewModel is null)
        {
            throw new ApplicationException($"Failed to create symbol: {symbolSetId}-{symbolId}");
        }

        symbols[index] = viewModel;

        foreach (var watcher in _symbolWatchers)
        {
            watcher.OnSymbolChanged(viewModel);
        }

        static void UpdateTypedList<T>(SymbolViewModel prev, T data, Collection<T> list)
            where T : SymbolViewModel
        {
            if (prev is not T prevData)
            {
                throw new ApplicationException($"Unmatched SymbolViewModel type: {prev.SymbolSetId}-{prev.SymbolId}");
            }

            var i = list.IndexOf(prevData);
            if (i < 0)
            {
                throw new ApplicationException($"Failed to find symbol: {prev.SymbolSetId}-{prev.SymbolId}");
            }

            list[i] = data;
        }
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