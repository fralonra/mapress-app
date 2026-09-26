using System;
using System.Reactive.Disposables.Fluent;
using System.Reactive.Linq;
using Mapress.Backend;
using Mapress.Controls;
using ReactiveUI;
using ReactiveUI.SourceGenerators;

namespace Mapress.ViewModels;

public partial class BlockElementViewModel : ViewModelBase
{
    private IDisposable? _fillPipeline;

    private readonly BlockElement _data;

    private FillViewModel? _lastFillViewModel;

    [Reactive] private bool _fillEnabled;

    [Reactive] private FillViewModel? _fillViewModel;

    [Reactive] private PatternExtendRule _patternExtendRule;

    public BlockElementViewModel(BlockElement data)
    {
        _data = data;

        if (data.GetFill() is Fill fill)
        {
            FillViewModel = new FillViewModel(fill);
            FillEnabled = true;
        }

        PatternExtendRule = data.GetExtendRule();

        this.WhenAnyValue(x => x.FillEnabled)
            .Skip(1)
            .Subscribe(value =>
            {
                if (value)
                {
                    if (_lastFillViewModel is null)
                    {
                        var fill = new Fill.Color(new Color(0, 0, 0, 255));
                        _data.SetFill(fill);
                        FillViewModel = new FillViewModel(fill);
                    }
                    else
                    {
                        FillViewModel = _lastFillViewModel;
                    }
                }
                else
                {
                    _lastFillViewModel = FillViewModel;
                    _data.SetFill(null);
                    FillViewModel = null;
                }
            });

        this.WhenAnyValue(x => x.FillViewModel)
            .Subscribe(value =>
            {
                _fillPipeline?.Dispose();

                if (value is null)
                {
                    return;
                }

                _fillPipeline = value
                .WhenAnyValue(x => x.Data)
                .Skip(1)
                .Subscribe(value => _data.SetFill(value));
            });
        this.WhenActivated(d => _fillPipeline?.DisposeWith(d));
    }
}

public partial class LineElementViewModel : ViewModelBase
{
    private IDisposable? _strokePipeline;
    private IDisposable? _strokeWidthPipeline;

    private readonly LineElement _data;
    private StrokeViewModel? _lastStrokeViewModel;

    [Reactive] private bool _isLineJoinMiter;
    [Reactive] private bool _strokeEnabled;

    [Reactive] private StrokeViewModel? _strokeViewModel;

    [Reactive] private double _dashOffset;
    [Reactive] private LineCap _lineCap;
    [Reactive] private LineJoinSelect.LineJoin _lineJoinType;
    [Reactive] private double _miterLimit = 10;
    [Reactive] private double _width;

    public LineElementViewModel(LineElement data)
    {
        var syncMiterLimit = true;

        _data = data;

        if (data.GetStroke() is Stroke stroke)
        {
            StrokeViewModel = new StrokeViewModel(stroke, data.GetStrokeWidth());
            StrokeEnabled = true;
        }

        DashOffset = data.GetDashOffset();
        LineCap = data.GetLineCap();
        Width = data.GetWidth();

        var lineJoin = data.GetLineJoin();
        switch (lineJoin)
        {
            case LineJoin.Bevel:
                LineJoinType = LineJoinSelect.LineJoin.Bevel;
                break;
            case LineJoin.Miter miter:
                LineJoinType = LineJoinSelect.LineJoin.Miter;
                syncMiterLimit = false;
                MiterLimit = miter.V1;
                syncMiterLimit = true;
                break;
            case LineJoin.Round:
                LineJoinType = LineJoinSelect.LineJoin.Round;
                break;
        }

        this.WhenAnyValue(x => x.LineJoinType)
            .Subscribe(value => IsLineJoinMiter = value == LineJoinSelect.LineJoin.Miter);
        this.WhenAnyValue(x => x.StrokeEnabled)
            .Skip(1)
            .Subscribe(value =>
            {
                if (value)
                {
                    if (_lastStrokeViewModel is null)
                    {
                        var stroke = new Stroke.Color(new Color(0, 0, 0, 255));
                        _data.SetStroke(stroke);
                        StrokeViewModel = new StrokeViewModel(stroke, 1);
                    }
                    else
                    {
                        StrokeViewModel = _lastStrokeViewModel;
                    }
                }
                else
                {
                    _lastStrokeViewModel = StrokeViewModel;
                    _data.SetStroke(null);
                    StrokeViewModel = null;
                }
            });

        this.WhenAnyValue(x => x.DashOffset)
            .Skip(1)
            .Subscribe(value => _data.SetDashOffset(value));
        this.WhenAnyValue(x => x.LineCap)
            .Skip(1)
            .Subscribe(value => _data.SetLineCap(value));
        this.WhenAnyValue(x => x.LineJoinType)
            .Skip(1)
            .Subscribe(value =>
            {
                switch (value)
                {
                    case LineJoinSelect.LineJoin.Bevel:
                        _data.SetLineJoin(new LineJoin.Bevel());
                        break;
                    case LineJoinSelect.LineJoin.Miter:
                        _data.SetLineJoin(new LineJoin.Miter(MiterLimit));
                        break;
                    case LineJoinSelect.LineJoin.Round:
                        _data.SetLineJoin(new LineJoin.Round());
                        break;
                }
            });
        this.WhenAnyValue(x => x.MiterLimit)
            .Skip(1)
            .Subscribe(value =>
            {
                if (syncMiterLimit && LineJoinType is LineJoinSelect.LineJoin.Miter)
                {
                    _data.SetLineJoin(new LineJoin.Miter(value));
                }
            });
        this.WhenAnyValue(x => x.Width)
            .Skip(1)
            .Subscribe(value => _data.SetWidth(value));

        this.WhenAnyValue(x => x.StrokeViewModel)
            .Subscribe(value =>
            {
                _strokePipeline?.Dispose();
                _strokeWidthPipeline?.Dispose();

                if (value is null)
                {
                    return;
                }

                _strokePipeline = value
                   .WhenAnyValue(x => x.Data)
                   .Skip(1)
                   .Subscribe(value => _data.SetStroke(value));
                _strokeWidthPipeline = value
                   .WhenAnyValue(x => x.Width)
                   .Skip(1)
                   .Subscribe(value => _data.SetStrokeWidth(value));
            });
        this.WhenActivated(d =>
        {
            _strokePipeline?.DisposeWith(d);
            _strokeWidthPipeline?.DisposeWith(d);
        });
    }
}

public partial class PointElementViewModel : ViewModelBase
{
    private readonly PointElement _data;

    public PatternViewModel PatternViewModel { get; }

    public PointElementViewModel(PointElement data)
    {
        _data = data;

        PatternViewModel = new PatternViewModel(data.GetPattern());

        var patternPipeline = PatternViewModel
            .WhenAnyValue(x => x.Data)
            .Skip(1)
            .Subscribe(value => _data.SetPattern(value));
        this.WhenActivated(d => patternPipeline.DisposeWith(d));
    }
}