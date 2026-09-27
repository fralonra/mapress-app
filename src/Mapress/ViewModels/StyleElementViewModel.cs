using System;
using System.Collections.ObjectModel;
using System.Reactive.Disposables.Fluent;
using System.Reactive.Linq;
using System.Threading.Tasks;
using Mapress.Backend;
using Mapress.Controls;
using Mapress.Services;
using Mapress.Views;
using ReactiveUI;
using ReactiveUI.SourceGenerators;

namespace Mapress.ViewModels;

public partial class BlockElementViewModel : ViewModelBase
{
    private IDisposable? _fillPipeline;

    private readonly BlockElement _data;

    private readonly ObservableCollection<LineElementViewModel> _strokes = [];
    public ReadOnlyObservableCollection<LineElementViewModel> Strokes { get; }

    [Reactive] private bool _fillEnabled;

    [Reactive] private FillViewModel? _fillViewModel;

    [Reactive] private PatternExtendRule _patternExtendRule;

    public BlockElementViewModel(BlockElement data)
    {
        _data = data;

        Strokes = new(_strokes);

        foreach (var element in data.GetStroke())
        {
            _strokes.Add(new LineElementViewModel(element));
        }

        if (data.GetFill() is Fill fill)
        {
            FillViewModel = new FillViewModel(fill);
            FillEnabled = true;
        }
        else
        {
            FillViewModel = new FillViewModel(new Fill.Color(new Color(0, 0, 0, 255)));
        }

        PatternExtendRule = data.GetExtendRule();

        this.WhenAnyValue(x => x.FillEnabled)
            .Skip(1)
            .Subscribe(value =>
            {
                if (value)
                {
                    _data.SetFill(FillViewModel.Data);
                }
                else
                {
                    _data.SetFill(null);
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

    [ReactiveCommand]
    private void AddStrokeElement()
    {
        _data.NewStrokeElement();

        var stroke = _data.GetStrokeElement((ulong)_strokes.Count);
        stroke.SetFill(new Fill.Color(new Color(0, 0, 0, 255)));

        _strokes.Add(new LineElementViewModel(stroke));
    }

    [ReactiveCommand]
    private async Task RemoveStrokeElementAsync(LineElementViewModel element)
    {
        var window = LifetimeService.Current.MainWindow!;
        var dialog = new ConfirmDialog("Are you sure you want to delete this stroke element?");

        bool? result = await dialog.ShowDialog<bool?>(window);
        if (result == true)
        {
            var index = _strokes.IndexOf(element);
            if (index > -1)
            {
                _data.RemoveStrokeElement((ulong)index);
                _strokes.RemoveAt(index);
            }
        }
    }
}

public partial class LineElementViewModel : ViewModelBase
{
    private IDisposable? _fillPipeline;
    private IDisposable? _strokePipeline;
    private IDisposable? _strokeWidthPipeline;

    private readonly LineElement _data;

    [Reactive] private bool _fillEnabled;
    [Reactive] private bool _isLineJoinMiter;
    [Reactive] private bool _strokeEnabled;

    [Reactive] private FillViewModel? _fillViewModel;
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

        if (data.GetFill() is Fill fill)
        {
            FillViewModel = new FillViewModel(fill);
            FillEnabled = true;
        }
        else
        {
            FillViewModel = new FillViewModel(new Fill.Color(new Color(0, 0, 0, 255)));
        }

        if (data.GetStroke() is Stroke stroke)
        {
            StrokeViewModel = new StrokeViewModel(stroke, data.GetStrokeWidth());
            StrokeEnabled = true;
        }
        else
        {
            StrokeViewModel = new StrokeViewModel(new Stroke.Color(new Color(0, 0, 0, 255)), 1);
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

        this.WhenAnyValue(x => x.FillEnabled)
            .Skip(1)
            .Subscribe(value =>
            {
                if (value)
                {
                    _data.SetFill(FillViewModel.Data);
                }
                else
                {
                    _data.SetFill(null);
                }
            });
        this.WhenAnyValue(x => x.StrokeEnabled)
            .Skip(1)
            .Subscribe(value =>
            {
                if (value)
                {
                    _data.SetStroke(StrokeViewModel.Data);
                    _data.SetStrokeWidth(StrokeViewModel.Width);
                }
                else
                {
                    _data.SetStroke(null);
                    _data.SetStrokeWidth(0);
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
            _fillPipeline?.DisposeWith(d);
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