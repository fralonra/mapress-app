using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using Avalonia.Media;
using Mapress.Backend;
using Mapress.Models;
using Mapress.Services;
using Mapress.Views;
using ReactiveUI;
using ReactiveUI.SourceGenerators;

namespace Mapress.ViewModels;

public abstract partial class SymbolViewModel : ViewModelBase, ISymbolChangedNotify
{
    public readonly SymbolModel Data;

    public ulong SymbolId { get; }
    public Guid SymbolSetId { get; }

    public LabelStyleViewModel LabelViewModel { get; }

    [Reactive] private string _desc;
    [Reactive] private IImage? _thumbnail;

    public SymbolViewModel(SymbolModel data)
    {
        SymbolSetService.Current.RegisterSymbolWatcher(this);

        Data = data;

        SymbolId = data.SymbolId;
        SymbolSetId = data.SymbolSetId;

        LabelViewModel = new LabelStyleViewModel(Data.GetLabelStyle());

        Desc = Data.Desc;
        UpdateThumbnail();

        this.WhenAnyValue(x => x.Desc)
            .Subscribe(value => Data.Desc = value);
    }

    public override void Dispose()
    {
        base.Dispose();

        SymbolSetService.Current.UnRegisterSymbolWatcher(this);
    }

    public abstract ulong AddElement();

    protected async Task RemoveElementImplAsync<T>(T element, ObservableCollection<T> list)
    {
        var window = LifetimeService.Current.MainWindow!;
        var dialog = new ConfirmDialog("Are you sure you want to delete this style element?");

        var result = await dialog.ShowDialog<bool?>(window);
        if (result == true)
        {
            var index = list.IndexOf(element);
            if (index > -1)
            {
                Data.TryRemoveElement((ulong)index);
                list.RemoveAt(index);
            }
        }
    }

    public void OnSymbolChanged(Guid symbolSetId, ulong symbolId)
    {
        if (symbolSetId != SymbolSetId || symbolId != SymbolId)
        {
            return;
        }

        UpdateThumbnail();
    }

    public void UpdateThumbnail()
    {
        Thumbnail = Data.RenderThumbnail(new(48, 48));
    }
}

public sealed partial class BlockSymbolViewModel : SymbolViewModel
{
    private readonly ObservableCollection<BlockElementViewModel> _elements = [];
    public ReadOnlyObservableCollection<BlockElementViewModel> Elements { get; }

    public BlockSymbolViewModel(BlockSymbolModel data) : base(data)
    {
        Elements = new(_elements);

        foreach (var element in data.TryGetElements())
        {
            _elements.Add(new BlockElementViewModel(element));
        }
    }

    public override ulong AddElement()
    {
        var index = Data.TryAddElement();
        _elements.Add(new BlockElementViewModel(((BlockSymbolModel)Data).TryGetElement(index)));
        return index;
    }

    [ReactiveCommand]
    private async Task RemoveElementAsync(BlockElementViewModel element)
    {
        await RemoveElementImplAsync(element, _elements);
    }
}

public sealed partial class LineSymbolViewModel : SymbolViewModel
{
    private readonly ObservableCollection<LineElementViewModel> _elements = [];
    public ReadOnlyObservableCollection<LineElementViewModel> Elements { get; }

    public LineSymbolViewModel(LineSymbolModel data) : base(data)
    {
        Elements = new(_elements);

        foreach (var element in data.TryGetElements())
        {
            _elements.Add(new LineElementViewModel(element));
        }
    }

    public override ulong AddElement()
    {
        var index = Data.TryAddElement();
        var element = ((LineSymbolModel)Data).TryGetElement(index);
        element.SetFill(new Fill.Color(new Backend.Color(0, 0, 0, 255)));
        _elements.Add(new LineElementViewModel(element));
        return index;
    }

    [ReactiveCommand]
    private async Task RemoveElementAsync(LineElementViewModel element)
    {
        await RemoveElementImplAsync(element, _elements);
    }
}

public sealed partial class PointSymbolViewModel : SymbolViewModel
{
    private readonly ObservableCollection<PointElementViewModel> _elements = [];
    public ReadOnlyObservableCollection<PointElementViewModel> Elements { get; }

    public PointSymbolViewModel(PointSymbolModel data) : base(data)
    {
        Elements = new(_elements);

        foreach (var element in data.TryGetElements())
        {
            _elements.Add(new PointElementViewModel(element));
        }
    }

    public override ulong AddElement()
    {
        var index = Data.TryAddElement();

        var element = ((PointSymbolModel)Data).TryGetElement(index)!;
        element.SetPattern(new Pattern.Svg(
            """<svg xmlns="http://www.w3.org/2000/svg" width="48" height="48" version="1.1" viewBox="0 0 48 48"><circle cx="24" cy="24" r="10" style="fill:#ffffff;fill-opacity:1;stroke:#000000;stroke-width:2"/></svg>"""
        , 24, 24, 48, 48));

        _elements.Add(new PointElementViewModel(element));
        return index;
    }

    [ReactiveCommand]
    private async Task RemoveElementAsync(PointElementViewModel element)
    {
        await RemoveElementImplAsync(element, _elements);
    }
}