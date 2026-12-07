using System;
using System.Reactive.Linq;
using Mapress.Backend;
using Mapress.Models;
using Mapress.Services;
using ReactiveUI;
using ReactiveUI.SourceGenerators;

namespace Mapress.ViewModels;

public partial class LabelPositionViewModel : ViewModelBase
{
    private readonly Guid _documentId;
    private readonly ulong _markId;

    private bool _sync = false;

    [Reactive] private LabelPosition _data;

    [Reactive] private bool _isLabelMark;
    [Reactive] private bool _isLineMark;

    [Reactive] private bool _isAlignCenter;
    [Reactive] private bool _isAlignLeft;
    [Reactive] private bool _isAlignTop;
    [Reactive] private bool _isAlignRight;
    [Reactive] private bool _isAlignBottom;

    [Reactive] private bool _isAlignFollow;
    [Reactive] private bool _orientToPath;

    [Reactive] private double _x;
    [Reactive] private double _y;

    public LabelPositionViewModel(Guid documentId, ulong markId, LabelPosition data)
    {
        _documentId = documentId;
        _markId = markId;

        Data = data;

        var mark = MarkService.Current.Get(_documentId, _markId)!;
        IsLabelMark = mark is LabelMarkModel;
        IsLineMark = mark is LineMarkModel;

        this.WhenAnyValue(x => x.Data)
            .Subscribe(value =>
            {
                IsAlignCenter = value is LabelPosition.AlignCenter;
                IsAlignLeft = value is LabelPosition.AlignLeft;
                IsAlignTop = value is LabelPosition.AlignTop;
                IsAlignRight = value is LabelPosition.AlignRight;
                IsAlignBottom = value is LabelPosition.AlignBottom;
                IsAlignFollow = value is LabelPosition.Follow;

                if (value is LabelPosition.Static position)
                {
                    _sync = false;

                    X = position.V1.X;
                    Y = position.V1.Y;

                    _sync = true;
                }
            });
        this.WhenAnyValue(x => x.OrientToPath)
            .Skip(1)
            .Subscribe(_ =>
            {
                if (!IsAlignFollow)
                {
                    return;
                }
                SetupPositionFollowAction();
            });
        this.WhenAnyValue(
                x => x.X,
                x => x.Y
            )
            .Skip(1)
            .Subscribe(_ =>
            {
                if (!_sync)
                {
                    return;
                }
                Data = new LabelPosition.Static(new Point(X, Y));
            });
    }

    private void SetupPositionFollowAction()
    {
        Point[] path = [];
        var mark = MarkService.Current.Get(_documentId, _markId)!;
        if (mark is LineMarkModel line)
        {
            path = [.. line.Path];
        }
        else
        {
            // TODO
        }

        Data = new LabelPosition.Follow(new LabelFollowConfig(path, OrientToPath));
    }

    [ReactiveCommand]
    private void AlignCenter()
    {
        if (IsAlignCenter)
        {
            return;
        }
        Data = new LabelPosition.AlignCenter();
    }

    [ReactiveCommand]
    private void AlignBottom()
    {
        if (IsAlignBottom)
        {
            return;
        }
        Data = new LabelPosition.AlignBottom(0);
    }

    [ReactiveCommand]
    private void AlignFollow()
    {
        if (IsAlignFollow)
        {
            return;
        }
        SetupPositionFollowAction();
    }

    [ReactiveCommand]
    private void AlignLeft()
    {
        if (IsAlignLeft)
        {
            return;
        }
        Data = new LabelPosition.AlignLeft(0);
    }

    [ReactiveCommand]
    private void AlignRight()
    {
        if (IsAlignRight)
        {
            return;
        }
        Data = new LabelPosition.AlignRight(0);
    }

    [ReactiveCommand]
    private void AlignTop()
    {
        if (IsAlignTop)
        {
            return;
        }
        Data = new LabelPosition.AlignTop(0);
    }
}
