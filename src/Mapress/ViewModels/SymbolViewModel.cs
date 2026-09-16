using System;
using Avalonia.Media;
using Mapress.Models;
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

public sealed partial class PointSymbolViewModel(PointSymbolModel data) : SymbolViewModel(data) { }