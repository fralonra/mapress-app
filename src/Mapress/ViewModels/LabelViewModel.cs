using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Reactive.Disposables.Fluent;
using System.Reactive.Linq;
using Avalonia.Media;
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

    private readonly ObservableCollection<FontStyleViewModel> _fontStyles = [];
    public ReadOnlyObservableCollection<FontStyleViewModel> FontStyles { get; }

    public LabelPositionViewModel PositionViewModel { get; }

    [Reactive] private bool _isLabelMark;
    [Reactive] private bool _isLineMark;

    [Reactive] private FontFamily? _selectedFontFamily;
    [Reactive] private string _selectedFontName = string.Empty;
    [Reactive] private FontStyleViewModel? _selectedFontStyle;

    [Reactive] private Avalonia.Media.Color _fill;
    [Reactive] private double _fontSize;
    [Reactive] private double _letterSpacing;
    [Reactive] private string _text;

    [Reactive] private double _xOffset;
    [Reactive] private double _yOffset;

    [Reactive] private bool _isLineThrough;
    [Reactive] private bool _isUnderline;
    [Reactive] private bool _isOverline;

    public LabelViewModel(Guid documentId, ulong markId, LabelModel data, LabelStyle? symbolStyle)
    {
        FontStyles = new(_fontStyles);

        _documentId = documentId;
        _markId = markId;
        _symbolStyle = symbolStyle;

        _data = data;

        PositionViewModel = new LabelPositionViewModel(documentId, markId, data.Position);

        var mark = MarkService.Current.Get(_documentId, _markId)!;
        IsLabelMark = mark is LabelMarkModel;
        IsLineMark = mark is LineMarkModel;

        var fontFamily = data.FontFamily ?? _symbolStyle?.Family ?? "sans";
        SelectedFontFamily = FontService.FindFontByName(fontFamily) ?? new FontFamily(fontFamily);

        var fillColor = data.Fill ?? _symbolStyle?.Fill;
        if (fillColor is not null)
        {
            Fill = Utils.ToColor(fillColor);
        }
        FontSize = data.FontSize ?? _symbolStyle?.Size ?? 0;
        LetterSpacing = data.LetterSpacing ?? _symbolStyle?.LetterSpacing ?? 0;
        Text = data.Text;

        IsLineThrough = data.DecorationLineThrough ?? _symbolStyle?.LineThrough ?? false;
        IsOverline = data.DecorationOverline ?? _symbolStyle?.Overline ?? false;
        IsUnderline = data.DecorationUnderline ?? _symbolStyle?.Underline ?? false;

        this.WhenAnyValue(x => x.SelectedFontFamily)
            .Subscribe(value =>
            {
                SelectedFontName = value?.Name ?? _symbolStyle?.Family ?? "sans";
                if (!_syncAction)
                {
                    return;
                }

                _fontStyles.Clear();
                if (value is null)
                {
                    return;
                }

                _syncModel = false;

                FindFontStyles(value);

                _syncAction = false;
                MatchFontStyles(FontSlant.Normal, Backend.FontWeight.Normal);
                _syncAction = true;

                SetupAction("Change label's font family", LabelModificationType.FontFamily);
                _action?.SetFontFamily(value.Name, data);
                ActionService.Current?.ExecuteCommand(_action!);

                _syncModel = true;
            });
        this.WhenAnyValue(x => x.SelectedFontStyle)
            .Subscribe(value =>
            {
                if (!_syncAction || value is null)
                {
                    return;
                }

                _syncModel = false;

                SetupAction("Change label's font style", LabelModificationType.FontStyle);
                _action?.SetFontSlant(value.Slant, data);
                _action?.SetFontWeight(value.Weight, data);
                ActionService.Current?.ExecuteCommand(_action!);

                _syncModel = true;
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

                _syncModel = true;
            });

        this.WhenAnyValue(x => x.Fill)
            .Subscribe(value =>
            {
                if (!_syncAction)
                {
                    return;
                }

                _syncModel = false;

                SetupAction("Change label's color", LabelModificationType.Fill);
                _action?.SetFill(Utils.ToBackendColor(value), data);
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
        this.WhenAnyValue(x => x.LetterSpacing)
            .Subscribe(value =>
            {
                if (!_syncAction)
                {
                    return;
                }

                _syncModel = false;

                SetupAction("Change label's letter spacing", LabelModificationType.LetterSpacing);
                _action?.SetLetterSpacing(value, data);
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
        var fillPipeline = data
            .WhenAnyValue(x => x.Fill)
            .Subscribe(value =>
            {
                if (!_syncModel)
                {
                    return;
                }

                if (value is not null)
                {
                    _syncAction = false;

                    Fill = Utils.ToColor(value);

                    _syncAction = true;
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

                SelectedFontName = value ?? _symbolStyle?.Family ?? "sans";

                if (value is not null)
                {
                    _syncAction = false;

                    SelectedFontFamily = FontService.FindFontByName(value) ?? new FontFamily(value);
                    FindFontStyles(value);
                    MatchFontStyles(FontSlant.Normal, Backend.FontWeight.Normal);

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
        var fontStylePipeline = data
            .WhenAnyValue(
                x => x.FontSlant,
                x => x.FontWeight
            )
            .Subscribe(value =>
            {
                if (!_syncModel)
                {
                    return;
                }

                // Can only be null ot not null at a time
                if (value.Item1 is FontSlant slant && value.Item2 is Backend.FontWeight weight)
                {
                    _syncAction = false;

                    MatchFontStyles(slant, weight);

                    _syncAction = true;
                }
            });
        var letterSpacingPipeline = data
            .WhenAnyValue(x => x.LetterSpacing)
            .Subscribe(value =>
            {
                if (!_syncModel)
                {
                    return;
                }

                if (value is not null)
                {
                    _syncAction = false;

                    LetterSpacing = (double)value;

                    _syncAction = true;
                }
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
        var positionDownstreamPipeline = data
            .WhenAnyValue(x => x.Position)
            .Skip(1)
            .Subscribe(value =>
            {
                _syncAction = false;

                PositionViewModel.Data = value;

                _syncAction = true;
            });
        var positionUpstreamPipeline = PositionViewModel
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
        var textPipeline = data
            .WhenAnyValue(x => x.Text)
            .Subscribe(value => Text = value);

        this.WhenActivated(d =>
        {
            decorationLineThroughPipeline.DisposeWith(d);
            decorationOverlinePipeline.DisposeWith(d);
            decorationUnderlinePipeline.DisposeWith(d);
            fillPipeline.DisposeWith(d);
            fontFamilyPipeline.DisposeWith(d);
            fontSizePipeline.DisposeWith(d);
            fontStylePipeline.DisposeWith(d);
            letterSpacingPipeline.DisposeWith(d);
            positionDownstreamPipeline.DisposeWith(d);
            positionUpstreamPipeline.DisposeWith(d);
            textPipeline.DisposeWith(d);
        });

        Disposables.Add(decorationLineThroughPipeline);
        Disposables.Add(decorationOverlinePipeline);
        Disposables.Add(decorationUnderlinePipeline);
        Disposables.Add(fillPipeline);
        Disposables.Add(fontFamilyPipeline);
        Disposables.Add(fontSizePipeline);
        Disposables.Add(fontStylePipeline);
        Disposables.Add(letterSpacingPipeline);
        Disposables.Add(positionDownstreamPipeline);
        Disposables.Add(positionUpstreamPipeline);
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

    private void FindFontStyles(FontFamily font)
    {
        var normalStyle = new FontStyleViewModel();
        _fontStyles.Add(normalStyle);

        foreach (var typeface in font.FamilyTypefaces)
        {
            var model = new FontStyleViewModel(typeface);
            if (_fontStyles.All(x => x.Name != model.Name))
            {
                _fontStyles.Add(model);
            }
        }
    }

    private void MatchFontStyles(FontSlant slant, Backend.FontWeight weight)
    {
        SelectedFontStyle = FontStyles.FirstOrDefault(
            x => x.Slant == slant && x.Weight == weight
        );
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
