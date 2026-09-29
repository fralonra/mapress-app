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

public sealed class FontStyleViewModel
{
    public const string NormalLabel = "Normal";

    public string Name { get; }
    public FontSlant Slant { get; }
    public Backend.FontWeight Weight { get; }

    public FontStyleViewModel() : this(
        NormalLabel,
        FontSlant.Normal,
        Backend.FontWeight.Normal
    )
    {
    }

    public FontStyleViewModel(string name, FontSlant slant) : this(
        name,
        slant,
        Backend.FontWeight.Normal
    )
    {
    }

    public FontStyleViewModel(string name, Backend.FontWeight weight) : this(
        name,
        FontSlant.Normal,
        weight
    )
    {
    }

    public FontStyleViewModel(string name, FontSlant slant, Backend.FontWeight weight)
    {
        Name = name;
        Slant = slant;
        Weight = weight;
    }

    public FontStyleViewModel(Typeface typeface)
    {
        string weightLabel = string.Empty;
        var weight = (int)typeface.Weight;
        if (weight < 400)
        {
            Weight = Backend.FontWeight.Thin;
            weightLabel = "Thin";
        }
        else if (weight < 600)
        {
            Weight = Backend.FontWeight.Normal;
        }
        else
        {
            Weight = Backend.FontWeight.Bold;
            weightLabel = "Bold";
        }

        string slantLabel = string.Empty;
        switch (typeface.Style)
        {
            case FontStyle.Normal:
                Slant = FontSlant.Normal;
                break;
            case FontStyle.Italic:
                Slant = FontSlant.Italic;
                slantLabel = "Italic";
                break;
            case FontStyle.Oblique:
                Slant = FontSlant.Oblique;
                slantLabel = "Oblique";
                break;
        }

        if (weightLabel.Length > 0 && slantLabel.Length > 0)
        {
            Name = weightLabel + " " + slantLabel;
        }
        else if (weightLabel.Length > 0)
        {
            Name = weightLabel;
        }
        else if (slantLabel.Length > 0)
        {
            Name = slantLabel;
        }
        else
        {
            Name = NormalLabel;
        }
    }
}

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

    [Reactive] private bool _isLabelMark;
    [Reactive] private bool _isLineMark;

    [Reactive] private FontFamily? _selectedFontFamily;
    [Reactive] private string _selectedFontName = string.Empty;
    [Reactive] private FontStyleViewModel? _selectedFontStyle;

    [Reactive] private Avalonia.Media.Color _fill;
    [Reactive] private double _fontSize;
    [Reactive] private double _letterSpacing;
    [Reactive] private string _text;

    [Reactive] private bool _isAlignCenter;
    [Reactive] private bool _isAlignLeft;
    [Reactive] private bool _isAlignTop;
    [Reactive] private bool _isAlignRight;
    [Reactive] private bool _isAlignBottom;

    [Reactive] private bool _isAlignFollow;
    [Reactive] private bool _orientToPath;

    [Reactive] private double _x;
    [Reactive] private double _y;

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
        this.WhenAnyValue(x => x.OrientToPath)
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
            .Subscribe(_ =>
            {
                if (!_syncAction)
                {
                    return;
                }

                _syncModel = false;
                EmitPositionChange(new LabelPosition.Static(new Point(X, Y)));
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
        var positionPipeline = data
            .WhenAnyValue(x => x.Position)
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
                    _syncAction = false;

                    X = position.V1.X;
                    Y = position.V1.Y;

                    _syncAction = true;
                }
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
            positionPipeline.DisposeWith(d);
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
