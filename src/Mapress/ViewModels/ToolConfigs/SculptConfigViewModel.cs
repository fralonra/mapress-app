using System;
using System.Linq;
using System.Reactive.Linq;
using Mapress.Services;
using Mapress.Tools;
using ReactiveUI;
using ReactiveUI.SourceGenerators;

namespace Mapress.ViewModels;

public partial class SculptConfigViewModel : ToolConfigViewModelBase<SculptTool>
{
    [Reactive] private BrushViewModel _brush;

    // [Reactive] private bool _decayEnabled;

    // [Reactive] private double _decay;
    [Reactive] private bool _depress;
    // [Reactive] private bool _incremental;
    [Reactive] private double _max = 1000;
    [Reactive] private double _min = -1000;
    [Reactive] private double _offset;
    [Reactive] private bool _restrictLower = false;
    [Reactive] private bool _restrictUpper = false;
    [Reactive] private double _size;
    [Reactive] private double _sizeMax = 100;
    [Reactive] private double _sizeMin = 1;

    public SculptConfigViewModel() : base(SculptTool.ToolKey)
    {
        if (_tool is null)
        {
            return;
        }

        Brush = BrushService.Current.List.First();

        this.WhenAnyValue(x => x.Brush)
            .Subscribe(value => _tool.Brush = value.Data);
        // this.WhenAnyValue(x => x.Decay)
        //     .Skip(1)
        //     .Subscribe(value => _tool.Decay = value);
        // this.WhenAnyValue(x => x.DecayEnabled)
        //     .Skip(1)
        //     .Subscribe(value => _tool.Decay = value ? 0.5 : 0);
        this.WhenAnyValue(x => x.Depress)
            .Skip(1)
            .Subscribe(value =>
            {
                if (value)
                {
                    _tool.Mode = SculptMode.Depress;
                }
                else
                {
                    _tool.Mode = SculptMode.Elevate;
                }
            });
        // this.WhenAnyValue(x => x.Incremental)
        //     .Skip(1)
        //     .Subscribe(value => _tool.Incremental = value);
        this.WhenAnyValue(x => x.Max)
            .Skip(1)
            .Subscribe(value => _tool.Max = value);
        this.WhenAnyValue(x => x.Min)
            .Skip(1)
            .Subscribe(value => _tool.Min = value);
        this.WhenAnyValue(x => x.Offset)
            .Skip(1)
            .Subscribe(value => _tool.Offset = value);
        this.WhenAnyValue(x => x.RestrictLower)
            .Subscribe(value =>
            {
                if (value)
                {
                    _tool.Min = Min;
                }
                else
                {
                    _tool.Min = null;
                }
            });
        this.WhenAnyValue(x => x.RestrictUpper)
            .Subscribe(value =>
            {
                if (value)
                {
                    _tool.Max = Max;
                }
                else
                {
                    _tool.Max = null;
                }
            });
        this.WhenAnyValue(x => x.Size)
            .Skip(1)
            .Subscribe(value => _tool.Size = value);

        // var decayPipeline = _tool.WhenAnyValue(x => x.Decay)
        //     .Subscribe(value =>
        //     {
        //         Decay = value;
        //         DecayEnabled = value > 0;
        //     });
        // var incrementPipeline = _tool.WhenAnyValue(x => x.Incremental)
        //     .Subscribe(value => Incremental = value);
        var maxPipeline = _tool.WhenAnyValue(x => x.Max)
            .Subscribe(value =>
            {
                if (value is double v)
                {
                    Max = v;
                }
            });
        var minPipeline = _tool.WhenAnyValue(x => x.Min)
            .Subscribe(value =>
            {
                if (value is double v)
                {
                    Min = v;
                }
            });
        var modePipeline = _tool.WhenAnyValue(x => x.Mode)
            .Subscribe(value =>
            {
                switch (value)
                {
                    case SculptMode.Depress:
                        Depress = true;
                        break;
                    case SculptMode.Elevate:
                        Depress = false;
                        break;
                }
            });
        var offsetPipeline = _tool.WhenAnyValue(x => x.Offset)
            .Subscribe(value => Offset = value);
        var sizePipeline = _tool.WhenAnyValue(x => x.Size)
            .Subscribe(value => Size = value);

        // Disposables.Add(decayPipeline);
        // Disposables.Add(incrementPipeline);
        Disposables.Add(maxPipeline);
        Disposables.Add(minPipeline);
        Disposables.Add(modePipeline);
        Disposables.Add(offsetPipeline);
        Disposables.Add(sizePipeline);
    }
}