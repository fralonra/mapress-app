using System;
using System.Reactive.Disposables.Fluent;
using System.Reactive.Linq;
using Mapress.Actions;
using Mapress.Backend;
using Mapress.Models;
using Mapress.Services;
using ReactiveUI;
using ReactiveUI.SourceGenerators;

namespace Mapress.ViewModels;

public partial class LabelViewModel : ViewModelBase
{
    private readonly Guid _documentId;
    private readonly ulong _markId;
    private readonly LabelStyle? _symbolStyle;

    private ModifyLabelAction? _action;
    private LabelModel _data;
    private bool _syncAction = false;
    private bool _syncModel = false;

    [Reactive] private bool _isLineMark;

    [Reactive] private string _fontFamily;
    [Reactive] private double _fontSize;
    [Reactive] private string _text;

    [Reactive] private bool _isAlignCenter;
    [Reactive] private bool _isAlignLeft;
    [Reactive] private bool _isAlignTop;
    [Reactive] private bool _isAlignRight;
    [Reactive] private bool _isAlignBottom;
    [Reactive] private bool _isFollow;

    [Reactive] private bool _orientToPath;

    [Reactive] private bool _isLineThrough;
    [Reactive] private bool _isUnderline;
    [Reactive] private bool _isOverline;

    public LabelViewModel(Guid documentId, ulong markId, LabelModel data, LabelStyle? symbolStyle)
    {
        _documentId = documentId;
        _markId = markId;
        _symbolStyle = symbolStyle;

        _data = data;

        var mark = MarkService.Current.Get(_documentId, _markId)!;
        IsLineMark = mark is LineMarkModel line;

        // TODO match family
        FontFamily = data.FontFamily ?? _symbolStyle?.Family ?? string.Empty;
        FontSize = data.FontSize ?? _symbolStyle?.Size ?? 0;
        Text = data.Text;

        IsLineThrough = data.DecorationLineThrough ?? _symbolStyle?.LineThrough ?? false;
        IsOverline = data.DecorationOverline ?? _symbolStyle?.Overline ?? false;
        IsUnderline = data.DecorationUnderline ?? _symbolStyle?.Underline ?? false;

        this.WhenAnyValue(x => x.FontFamily)
            .Subscribe(value =>
            {
                if (!_syncAction)
                {
                    return;
                }

                _syncModel = false;

                SetupAction("Change label's font family", LabelModificationType.FontFamily);
                _action?.SetFontFamily(value, data);
                ActionService.Current?.ExecuteCommand(_action!);

                _syncModel = true;
            });
        this.WhenAnyValue(x => x.OrientToPath)
            .Subscribe(_ =>
            {
                if (!IsFollow)
                {
                    return;
                }
                SetupPositionFollowAction();
            });
        this.WhenAnyValue(x => x.FontSize)
            .Subscribe(value =>
            {
                if (!_syncAction)
                {
                    return;
                }

                _syncModel = false;

                SetupAction("Change label's font size", LabelModificationType.FontSize);
                _action?.SetFontSize(value, data);
                ActionService.Current?.ExecuteCommand(_action!);

                _syncModel = true;
            });
        this.WhenAnyValue(x => x.Text)
            .Subscribe(value =>
            {
                if (value == data.Text)
                {
                    return;
                }

                SetupAction("Change label's text", LabelModificationType.Text);
                _action?.SetText(value, data);
                ActionService.Current?.ExecuteCommand(_action!);
            });

        var decorationLineThroughPipeline = data
            .WhenAnyValue(x => x.DecorationLineThrough)
            .Subscribe(value =>
            {
                if (value is not null)
                {
                    IsLineThrough = (bool)value;
                }
            });
        var decorationOverlinePipeline = data
            .WhenAnyValue(x => x.DecorationOverline)
            .Subscribe(value =>
            {
                if (value is not null)
                {
                    IsOverline = (bool)value;
                }
            });
        var decorationUnderlinePipeline = data
            .WhenAnyValue(x => x.DecorationUnderline)
            .Subscribe(value =>
            {
                if (value is not null)
                {
                    IsUnderline = (bool)value;
                }
            });
        var fontFamilyPipeline = data
            .WhenAnyValue(x => x.FontFamily)
            .Subscribe(value =>
            {
                if (!_syncModel)
                {
                    return;
                }

                if (value is not null)
                {
                    _syncAction = false;

                    FontFamily = value;

                    _syncAction = true;
                }
            });
        var fontSizePipeline = data
            .WhenAnyValue(x => x.FontSize)
            .Subscribe(value =>
            {
                if (!_syncModel)
                {
                    return;
                }

                if (value is not null)
                {
                    _syncAction = false;

                    FontSize = (double)value;

                    _syncAction = true;
                }
            });
        var positionPipeline = data
            .WhenAnyValue(x => x.Position)
            .Subscribe(value =>
            {
                IsAlignCenter = value is LabelPosition.AlignCenter;
                IsAlignLeft = value is LabelPosition.AlignLeft;
                IsAlignTop = value is LabelPosition.AlignTop;
                IsAlignRight = value is LabelPosition.AlignRight;
                IsAlignBottom = value is LabelPosition.AlignBottom;
                IsFollow = value is LabelPosition.Follow;
            });
        var textPipeline = data
            .WhenAnyValue(x => x.Text)
            .Subscribe(value => Text = value);

        this.WhenActivated(d =>
        {
            decorationLineThroughPipeline.DisposeWith(d);
            decorationOverlinePipeline.DisposeWith(d);
            decorationUnderlinePipeline.DisposeWith(d);
            fontFamilyPipeline.DisposeWith(d);
            fontSizePipeline.DisposeWith(d);
            positionPipeline.DisposeWith(d);
            textPipeline.DisposeWith(d);
        });

        Disposables.Add(decorationLineThroughPipeline);
        Disposables.Add(decorationOverlinePipeline);
        Disposables.Add(decorationUnderlinePipeline);
        Disposables.Add(fontFamilyPipeline);
        Disposables.Add(fontSizePipeline);
        Disposables.Add(positionPipeline);
        Disposables.Add(textPipeline);

        _syncAction = true;
        _syncModel = true;
    }

    private void EmitPositionChange(LabelPosition position)
    {
        SetupAction("Change label's position", LabelModificationType.Position);
        _action?.SetPosition(position, _data);
        ActionService.Current?.ExecuteCommand(_action!);
    }

    private void SetupAction(string label, LabelModificationType type)
    {
        if (_action is null || _action.Type != type)
        {
            _action = new ModifyLabelAction(label)
            {
                DocumentId = _documentId,
                MarkId = _markId,
                Type = type,
                SymbolStyle = _symbolStyle
            };
        }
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

        EmitPositionChange(new LabelPosition.Follow(new LabelFollowConfig(path, OrientToPath)));
    }

    [ReactiveCommand]
    private void AlignCenter()
    {
        if (IsAlignCenter)
        {
            return;
        }
        EmitPositionChange(new LabelPosition.AlignCenter());
    }

    [ReactiveCommand]
    private void AlignBottom()
    {
        if (IsAlignBottom)
        {
            return;
        }
        EmitPositionChange(new LabelPosition.AlignBottom(4));
    }

    [ReactiveCommand]
    private void Follow()
    {
        if (IsFollow)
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
        EmitPositionChange(new LabelPosition.AlignLeft(4));
    }

    [ReactiveCommand]
    private void AlignRight()
    {
        if (IsAlignRight)
        {
            return;
        }
        EmitPositionChange(new LabelPosition.AlignRight(4));
    }

    [ReactiveCommand]
    private void AlignTop()
    {
        if (IsAlignTop)
        {
            return;
        }
        EmitPositionChange(new LabelPosition.AlignTop(4));
    }

    [ReactiveCommand]
    private void LineThrough()
    {
        _action = null;
        SetupAction("Change label's decoration: [line through]", LabelModificationType.DecorationLineThrough);

        _action?.SetDecorationLineThrough(IsLineThrough, _data);
        ActionService.Current?.ExecuteCommand(_action!);
    }

    [ReactiveCommand]
    private void Overline()
    {
        _action = null;
        SetupAction("Change label's decoration: [overline]", LabelModificationType.DecorationOverline);

        _action?.SetDecorationOverline(IsOverline, _data);
        ActionService.Current?.ExecuteCommand(_action!);
    }

    [ReactiveCommand]
    private void Underline()
    {
        _action = null;
        SetupAction("Change label's decoration: [underline]", LabelModificationType.DecorationUnderline);

        _action?.SetDecorationUnderline(IsUnderline, _data);
        ActionService.Current?.ExecuteCommand(_action!);
    }
}
