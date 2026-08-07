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

    [Reactive] private string _fontFamily;
    [Reactive] private double _fontSize;
    [Reactive] private string _text;

    [Reactive] private bool _isAlignLeft;
    [Reactive] private bool _isAlignTop;
    [Reactive] private bool _isAlignRight;
    [Reactive] private bool _isAlignBottom;

    public LabelViewModel(Guid documentId, ulong markId, LabelModel data, LabelStyle? symbolStyle)
    {
        _documentId = documentId;
        _markId = markId;
        _symbolStyle = symbolStyle;

        _data = data;

        // TODO match family
        FontFamily = data.FontFamily ?? _symbolStyle?.Family ?? string.Empty;
        FontSize = data.FontSize ?? _symbolStyle?.Size ?? 0;
        Text = data.Text;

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
                switch (value)
                {
                    case LabelPosition.AlignBottom(_):
                        IsAlignLeft = false;
                        IsAlignTop = false;
                        IsAlignRight = false;
                        IsAlignBottom = true;
                        break;
                    case LabelPosition.AlignLeft(_):
                        IsAlignLeft = true;
                        IsAlignTop = false;
                        IsAlignRight = false;
                        IsAlignBottom = false;
                        break;
                    case LabelPosition.AlignRight(_):
                        IsAlignLeft = false;
                        IsAlignTop = false;
                        IsAlignRight = true;
                        IsAlignBottom = false;
                        break;
                    case LabelPosition.AlignTop(_):
                        IsAlignLeft = false;
                        IsAlignTop = true;
                        IsAlignRight = false;
                        IsAlignBottom = false;
                        break;
                }
            });
        var textPipeline = data
            .WhenAnyValue(x => x.Text)
            .Subscribe(value => Text = value);

        var redrawPipeline = data
            .WhenAnyValue(
                x => x.FontFamily,
                x => x.FontSize,
                x => x.Position,
                x => x.Text
            )
            .Subscribe(_ => CanvasService.Current.RequestRedraw());
        this.WhenActivated(d =>
        {
            fontFamilyPipeline.DisposeWith(d);
            fontSizePipeline.DisposeWith(d);
            positionPipeline.DisposeWith(d);
            textPipeline.DisposeWith(d);
            redrawPipeline.DisposeWith(d);
        });

        Disposables.Add(fontFamilyPipeline);
        Disposables.Add(fontSizePipeline);
        Disposables.Add(textPipeline);
        Disposables.Add(redrawPipeline);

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

    [ReactiveCommand]
    private void AlignBottom()
    {
        EmitPositionChange(new LabelPosition.AlignBottom(4));
    }

    [ReactiveCommand]
    private void AlignLeft()
    {
        EmitPositionChange(new LabelPosition.AlignLeft(4));
    }

    [ReactiveCommand]
    private void AlignRight()
    {
        EmitPositionChange(new LabelPosition.AlignRight(4));
    }

    [ReactiveCommand]
    private void AlignTop()
    {
        EmitPositionChange(new LabelPosition.AlignTop(4));
    }
}
