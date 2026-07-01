using System;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Linq;
using System.Reactive.Disposables.Fluent;
using Mapress.Models;
using Mapress.Services;
using ReactiveUI;
using ReactiveUI.SourceGenerators;

namespace Mapress.ViewModels;

public abstract partial class MarkViewModel : ViewModelBase
{
    protected readonly MarkModel _data;

    public ulong Id { get; }

    [Reactive] private string _name = string.Empty;

    // [Reactive] private bool _isBlock;
    // [Reactive] private bool _isLabel;
    // [Reactive] private bool _isLine;
    // [Reactive] private bool _isPoint;

    public MarkViewModel(MarkModel data)
    {
        _data = data;

        Id = data.Id;

        Name = $"Mark {Id}";

        // IsBlock = _data.IsBlock();
        // IsLabel = _data.IsLabel();
        // IsLine = _data.IsLine();
        // IsPoint = _data.IsPoint();

        // this.WhenAnyValue(x => x.Name)
        //     .Subscribe(value =>
        //     {
        //         if (value.Trim() == string.Empty)
        //         {
        //             _data.Name = $"Mark {_data.Id}";
        //         }
        //         else
        //         {
        //             _data.Name = value;
        //         }
        //     });
    }
}

public sealed partial class BlockMarkViewModel(BlockMarkModel data) : MarkViewModel(data)
{
}

public sealed partial class LabelMarkViewModel(LabelMarkModel data) : MarkViewModel(data)
{
}

public sealed partial class LineMarkViewModel(LineMarkModel data) : MarkViewModel(data)
{
}

public sealed partial class PointMarkViewModel(PointMarkModel data) : MarkViewModel(data)
{
}