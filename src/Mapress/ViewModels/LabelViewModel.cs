using System;
using System.Linq;
using System.Reactive.Linq;
using Mapress.Actions;
using Mapress.Backend;
using Mapress.Common;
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

    private readonly LabelModel _data;

    private ModifyLabelAction? _action;
    private bool _syncAction = false;
    private bool _syncModel = false;

    public LabelPositionViewModel PositionViewModel { get; }
    public LabelStyleViewModel StyleViewModel { get; }

    [Reactive] private bool _isHorizontal;
    [Reactive] private bool _isLabelMark;
    [Reactive] private bool _styleEnabled;

    [Reactive] private string _text;

    [Reactive] private double _xOffset;
    [Reactive] private double _yOffset;

    public LabelViewModel(Guid documentId, ulong markId, LabelModel data, LabelStyle? symbolStyle)
    {
        _documentId = documentId;
        _markId = markId;
        _symbolStyle = symbolStyle;

        _data = data;

        IsHorizontal = data.IsHorizontal;
        PositionViewModel = new LabelPositionViewModel(documentId, markId, data.Position);

        XOffset = data.Offset?.X ?? 0;
        YOffset = data.Offset?.Y ?? 0;

        var style = data.Style;
        StyleEnabled = style is not null;

        StyleViewModel = new LabelStyleViewModel(
            style ?? _symbolStyle ??
            new LabelStyle(
                false,
                false,
                false,
                new Color(0, 0, 0, 0),
                "sans",
                0,
                FontSlant.Normal,
                Backend.FontWeight.Normal,
                0,
                null, // TODO: stroke
                0 // TODO: strokeWidth
            )
        );

        var mark = MarkService.Current.Get(_documentId, _markId)!;
        IsLabelMark = mark is LabelMarkModel;

        Text = data.Text;

        this.WhenAnyValue(x => x.IsHorizontal)
            .Skip(1)
            .Subscribe(value =>
            {
                if (!_syncAction)
                {
                    return;
                }

                _syncModel = false;

                SetupAction("Change label's orientation", LabelModificationType.Orientation);
                _action?.SetOrientation(value, _data);
                ActionService.Current?.ExecuteCommand(_action!);
                ChoreographyService.MarkStaleBoundingBoxesCurrent();

                _syncModel = true;
            });
        this.WhenAnyValue(x => x.StyleEnabled)
            .Skip(1)
            .Subscribe(value =>
            {
                if (!_syncAction)
                {
                    return;
                }

                _syncModel = false;

                SetupAction("Change label's style", LabelModificationType.Style);
                _action?.SetStyle(value ? StyleViewModel.Data : null, _data);
                ActionService.Current?.ExecuteCommand(_action!);
                ChoreographyService.MarkStaleBoundingBoxesCurrent();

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
                ChoreographyService.MarkStaleBoundingBoxesCurrent();
            });
        this.WhenAnyValue(
                x => x.XOffset,
                x => x.YOffset
            )
            .Subscribe(_ =>
            {
                if (!_syncAction)
                {
                    return;
                }

                _syncModel = false;

                SetupAction("Change label's offset", LabelModificationType.Offset);
                _action?.SetOffset(new Point(XOffset, YOffset), data);
                ActionService.Current?.ExecuteCommand(_action!);
                ChoreographyService.MarkStaleBoundingBoxesCurrent();

                _syncModel = true;
            });

        PositionViewModel
            .WhenAnyValue(x => x.Data)
            .Skip(1)
            .Subscribe(value =>
            {
                if (!_syncAction)
                {
                    return;
                }
                EmitPositionChange(value);
            });

        StyleViewModel.WhenAnyValue(x => x.SelectedFontFamily)
            .Subscribe(value =>
            {
                if (!_syncAction || !StyleEnabled || value is null)
                {
                    return;
                }

                _syncModel = false;

                SetupAction("Change label's font family", LabelModificationType.FontFamily);
                _action?.SetFontFamily(value.Name, data);
                ActionService.Current?.ExecuteCommand(_action!);
                ChoreographyService.MarkStaleBoundingBoxesCurrent();

                _syncModel = true;
            });
        StyleViewModel.WhenAnyValue(x => x.SelectedFontStyle)
            .Subscribe(value =>
            {
                if (!_syncAction || !StyleEnabled || value is null)
                {
                    return;
                }

                _syncModel = false;

                SetupAction("Change label's font style", LabelModificationType.FontStyle);
                _action?.SetFontSlant(value.Slant, data);
                _action?.SetFontWeight(value.Weight, data);
                ActionService.Current?.ExecuteCommand(_action!);
                ChoreographyService.MarkStaleBoundingBoxesCurrent();

                _syncModel = true;
            });

        StyleViewModel.WhenAnyValue(x => x.IsLineThrough)
            .Subscribe(value =>
            {
                if (!_syncAction || !StyleEnabled)
                {
                    return;
                }

                _syncModel = false;

                _action = null;
                SetupAction("Change label's decoration: [line through]", LabelModificationType.DecorationLineThrough);

                _action?.SetDecorationLineThrough(value, _data);
                ActionService.Current?.ExecuteCommand(_action!);

                _syncModel = true;
            });
        StyleViewModel.WhenAnyValue(x => x.IsOverline)
            .Subscribe(value =>
            {
                if (!_syncAction || !StyleEnabled)
                {
                    return;
                }

                _syncModel = false;

                _action = null;
                SetupAction("Change label's decoration: [overline]", LabelModificationType.DecorationOverline);

                _action?.SetDecorationOverline(value, _data);
                ActionService.Current?.ExecuteCommand(_action!);

                _syncModel = true;
            });
        StyleViewModel.WhenAnyValue(x => x.IsUnderline)
            .Subscribe(value =>
            {
                if (!_syncAction || !StyleEnabled)
                {
                    return;
                }

                _syncModel = false;

                _action = null;
                SetupAction("Change label's decoration: [underline]", LabelModificationType.DecorationUnderline);

                _action?.SetDecorationUnderline(value, _data);
                ActionService.Current?.ExecuteCommand(_action!);

                _syncModel = true;
            });
        StyleViewModel.WhenAnyValue(x => x.Fill)
            .Subscribe(value =>
            {
                if (!_syncAction || !StyleEnabled)
                {
                    return;
                }

                _syncModel = false;

                SetupAction("Change label's color", LabelModificationType.Fill);
                _action?.SetFill(Utils.ToBackendColor(value), data);
                ActionService.Current?.ExecuteCommand(_action!);

                _syncModel = true;
            });
        StyleViewModel.WhenAnyValue(x => x.FontSize)
            .Subscribe(value =>
            {
                if (!_syncAction || !StyleEnabled)
                {
                    return;
                }

                _syncModel = false;

                SetupAction("Change label's font size", LabelModificationType.FontSize);
                _action?.SetFontSize(value, data);
                ActionService.Current?.ExecuteCommand(_action!);
                ChoreographyService.MarkStaleBoundingBoxesCurrent();

                _syncModel = true;
            });
        StyleViewModel.WhenAnyValue(x => x.LetterSpacing)
            .Subscribe(value =>
            {
                if (!_syncAction || !StyleEnabled)
                {
                    return;
                }

                _syncModel = false;

                SetupAction("Change label's letter spacing", LabelModificationType.LetterSpacing);
                _action?.SetLetterSpacing(value, data);
                ActionService.Current?.ExecuteCommand(_action!);
                ChoreographyService.MarkStaleBoundingBoxesCurrent();

                _syncModel = true;
            });

        var offsetPipeline = data
            .WhenAnyValue(x => x.Offset)
            .Subscribe(value =>
            {
                if (!_syncModel)
                {
                    return;
                }

                if (value is not null)
                {
                    _syncAction = false;

                    XOffset = value.X;
                    YOffset = value.Y;

                    _syncAction = true;
                }
            });
        var positionPipeline = data
            .WhenAnyValue(x => x.Position)
            .Skip(1)
            .Subscribe(value =>
            {
                _syncAction = false;

                PositionViewModel.Data = value;

                _syncAction = true;
            });
        var textPipeline = data
            .WhenAnyValue(x => x.Text)
            .Subscribe(value => Text = value);

        Disposables.Add(offsetPipeline);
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
        ChoreographyService.MarkStaleBoundingBoxesCurrent();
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
}
