using System;
using System.Reactive.Disposables.Fluent;
using System.Reactive.Linq;
using Mapress.Backend;
using Mapress.Controls;
using ReactiveUI;
using ReactiveUI.SourceGenerators;

namespace Mapress.ViewModels;

public partial class BlockElementViewModel(BlockElement data) : ViewModelBase
{
    private BlockElement _data = data;
}

public partial class LineElementViewModel : ViewModelBase
{
    private readonly LineElement _data;

    [Reactive] private bool _isLineJoinMiter;

    [Reactive] private double _dashOffset;
    [Reactive] private LineCap _lineCap;
    [Reactive] private LineJoinSelect.LineJoin _lineJoinType;
    [Reactive] private double _miterLimit = 10;
    [Reactive] private double _width;

    public LineElementViewModel(LineElement data)
    {
        var syncMiterLimit = true;

        _data = data;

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
    }
}

public partial class PointElementViewModel : ViewModelBase
{
    private IDisposable? _patternPipeline;

    private readonly PointElement _data;

    [Reactive] private PatternViewModel _patternViewModel;

    public PointElementViewModel(PointElement data)
    {
        _data = data;

        PatternViewModel = new PatternViewModel(data.GetPattern());

        this.WhenAnyValue(x => x.PatternViewModel)
            .Subscribe(value =>
            {
                _patternPipeline?.Dispose();

                _patternPipeline = value.WhenAnyValue(x => x.Data)
                    .Skip(1)
                    .Subscribe(value =>
                    {
                        _data.SetPattern(value);

                        PatternViewModel.Dispose();
                        PatternViewModel = new PatternViewModel(value);
                    });
            });
        this.WhenActivated(d => _patternPipeline?.DisposeWith(d));
    }

    [ReactiveCommand]
    public void AddElement()
    {

    }
}