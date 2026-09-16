using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using Avalonia.Input.Platform;
using Avalonia.Media;
using Avalonia.Platform.Storage;
using Mapress.Models;
using Mapress.Services;
using ReactiveUI;
using ReactiveUI.SourceGenerators;

namespace Mapress.ViewModels;

public abstract partial class SymbolViewModel : ViewModelBase
{
    private readonly SymbolModel _data;

    public ulong SymbolId { get; }
    public Guid SymbolSetId { get; }

    [Reactive] private string _desc;
    [Reactive] private IImage? _thumbnail;

    public SymbolViewModel(SymbolModel data)
    {
        _data = data;

        SymbolId = data.SymbolId;
        SymbolSetId = data.SymbolSetId;

        Desc = _data.Desc;
        Thumbnail = _data.Thumbnail;

        this.WhenAnyValue(x => x.Desc)
            .Subscribe(value => _data.Desc = value);
    }
}

public sealed partial class BlockSymbolViewModel(BlockSymbolModel data) : SymbolViewModel(data) { }

public sealed partial class LineSymbolViewModel(LineSymbolModel data) : SymbolViewModel(data) { }

public sealed partial class PointSymbolViewModel : SymbolViewModel
{
    private readonly ObservableCollection<PointElementViewModel> _elements = [];
    public ReadOnlyObservableCollection<PointElementViewModel> Elements { get; }

    public PointSymbolViewModel(PointSymbolModel data) : base(data)
    {
        Elements = new(_elements);

        var elements = data.TryGetPoints();
        foreach (var element in elements)
        {
            _elements.Add(new PointElementViewModel(element));
        }
    }

    [ReactiveCommand]
    private async Task CopySVGAsync(PointElementViewModel element)
    {
        var clipboard = LifetimeService.Current.GetClipboard();
        if (clipboard is null)
        {
            return;
        }

        await clipboard.SetTextAsync(element.Svg);

        // TODO: notification
    }

    [ReactiveCommand]
    private async Task RemoveElementAsync(PointElementViewModel element)
    {

    }

    [ReactiveCommand]
    private async Task UploadSVGAsync()
    {
        var storage = LifetimeService.Current.GetStorageProvider();
        if (storage is null)
        {
            return;
        }

        var files = await storage.OpenFilePickerAsync(new FilePickerOpenOptions
        {
            Title = "Load an SVG file",
            FileTypeFilter = [new FilePickerFileType("SVG files") { Patterns = ["*.svg"] }],
        });

        if (files is not null && files.Count > 0)
        { }
    }
}