using System;
using Mapress.Backend;
using Mapress.Models;
using Mapress.Services;

namespace Mapress.Actions;

public enum LabelModificationType
{
    DecorationLineThrough,
    DecorationOverline,
    DecorationUnderline,
    FontFamily,
    Fill,
    FontSize,
    FontStyle,
    LetterSpacing,
    Offset,
    Orientation,
    Position,
    Style,
    Text,
}

public sealed class ModifyLabelAction(string label) : ActionBase(label)
{
    private bool? _originalDecorationLineThrough;
    private bool? _originalDecorationOverline;
    private bool? _originalDecorationUnderline;
    private Color? _originalFill;
    private string? _originalFontFamily;
    private double? _originalFontSize;
    private FontSlant? _originalFontSlant;
    private FontWeight? _originalFontWeight;
    private double? _originalLetterSpacing;
    private Point? _originalOffset;
    private bool? _originalOrientationIsHorizontal;
    private LabelPosition? _originalPosition;
    private LabelStyle? _originalStyle;
    private string? _originalText;

    private bool? _pendingDecorationLineThrough;
    private bool? _pendingDecorationOverline;
    private bool? _pendingDecorationUnderline;
    private Color? _pendingFill;
    private string? _pendingFontFamily;
    private double? _pendingFontSize;
    private FontSlant? _pendingFontSlant;
    private FontWeight? _pendingFontWeight;
    private double? _pendingLetterSpacing;
    private Point? _pendingOffset;
    private bool? _pendingOrientationIsHorizontal;
    private LabelPosition? _pendingPosition;
    private LabelStyle? _pendingStyle;
    private string? _pendingText;

    public required Guid DocumentId;
    public required ulong MarkId;
    public required LabelModificationType Type;
    public required LabelStyle? SymbolStyle;

    public override void Execute()
    {
        switch (Type)
        {
            case LabelModificationType.DecorationLineThrough:
                if (Type != LabelModificationType.DecorationLineThrough)
                {
                    throw new ApplicationException("Unmatched LabelModificationType");
                }
                if (_pendingDecorationLineThrough is null)
                {
                    throw new ApplicationException("ModifyLabelAction data not set");
                }
                {
                    var label = LabelService.Current.Get(DocumentId, MarkId) ??
                    throw new ApplicationException($"Cannot find label. Document id: {DocumentId}. Mark id {MarkId}");
                    label.DecorationLineThrough = (bool)_pendingDecorationLineThrough;
                }
                break;
            case LabelModificationType.DecorationOverline:
                if (Type != LabelModificationType.DecorationOverline)
                {
                    throw new ApplicationException("Unmatched LabelModificationType");
                }
                if (_pendingDecorationOverline is null)
                {
                    throw new ApplicationException("ModifyLabelAction data not set");
                }
                {
                    var label = LabelService.Current.Get(DocumentId, MarkId) ??
                    throw new ApplicationException($"Cannot find label. Document id: {DocumentId}. Mark id {MarkId}");
                    label.DecorationOverline = (bool)_pendingDecorationOverline;
                }
                break;
            case LabelModificationType.DecorationUnderline:
                if (Type != LabelModificationType.DecorationUnderline)
                {
                    throw new ApplicationException("Unmatched LabelModificationType");
                }
                if (_pendingDecorationUnderline is null)
                {
                    throw new ApplicationException("ModifyLabelAction data not set");
                }
                {
                    var label = LabelService.Current.Get(DocumentId, MarkId) ??
                    throw new ApplicationException($"Cannot find label. Document id: {DocumentId}. Mark id {MarkId}");
                    label.DecorationUnderline = (bool)_pendingDecorationUnderline;
                }
                break;
            case LabelModificationType.Fill:
                if (Type != LabelModificationType.Fill)
                {
                    throw new ApplicationException("Unmatched LabelModificationType");
                }
                if (_pendingFill is null)
                {
                    throw new ApplicationException("ModifyLabelAction data not set");
                }

                {
                    var label = LabelService.Current.Get(DocumentId, MarkId) ??
                    throw new ApplicationException($"Cannot find label. Document id: {DocumentId}. Mark id {MarkId}");
                    label.Fill = _pendingFill;
                }
                break;
            case LabelModificationType.FontFamily:
                if (Type != LabelModificationType.FontFamily)
                {
                    throw new ApplicationException("Unmatched LabelModificationType");
                }
                if (_pendingFontFamily is null)
                {
                    throw new ApplicationException("ModifyLabelAction data not set");
                }

                {
                    var label = LabelService.Current.Get(DocumentId, MarkId) ??
                    throw new ApplicationException($"Cannot find label. Document id: {DocumentId}. Mark id {MarkId}");

                    label.FontFamily = _pendingFontFamily;
                    label.FontSlant = _pendingFontSlant;
                    label.FontWeight = _pendingFontWeight;
                }
                break;
            case LabelModificationType.FontSize:
                if (Type != LabelModificationType.FontSize)
                {
                    throw new ApplicationException("Unmatched LabelModificationType");
                }
                if (_pendingFontSize is null)
                {
                    throw new ApplicationException("ModifyLabelAction data not set");
                }

                {
                    var label = LabelService.Current.Get(DocumentId, MarkId) ??
                    throw new ApplicationException($"Cannot find label. Document id: {DocumentId}. Mark id {MarkId}");
                    label.FontSize = _pendingFontSize;
                }
                break;
            case LabelModificationType.FontStyle:
                if (Type != LabelModificationType.FontStyle)
                {
                    throw new ApplicationException("Unmatched LabelModificationType");
                }
                if (_pendingFontSlant is null && _pendingFontWeight is null)
                {
                    throw new ApplicationException("ModifyLabelAction data not set");
                }

                {
                    var label = LabelService.Current.Get(DocumentId, MarkId) ??
                    throw new ApplicationException($"Cannot find label. Document id: {DocumentId}. Mark id {MarkId}");

                    if (_pendingFontSlant is FontSlant)
                    {
                        label.FontSlant = _pendingFontSlant;
                    }
                    if (_pendingFontWeight is FontWeight)
                    {
                        label.FontWeight = _pendingFontWeight;
                    }
                }
                break;
            case LabelModificationType.LetterSpacing:
                if (Type != LabelModificationType.LetterSpacing)
                {
                    throw new ApplicationException("Unmatched LabelModificationType");
                }
                if (_pendingLetterSpacing is null)
                {
                    throw new ApplicationException("ModifyLabelAction data not set");
                }

                {
                    var label = LabelService.Current.Get(DocumentId, MarkId) ??
                    throw new ApplicationException($"Cannot find label. Document id: {DocumentId}. Mark id {MarkId}");
                    label.LetterSpacing = _pendingLetterSpacing;
                }
                break;
            case LabelModificationType.Offset:
                if (Type != LabelModificationType.Offset)
                {
                    throw new ApplicationException("Unmatched LabelModificationType");
                }
                if (_pendingOffset is null)
                {
                    throw new ApplicationException("ModifyLabelAction data not set");
                }

                {
                    var label = LabelService.Current.Get(DocumentId, MarkId) ??
                    throw new ApplicationException($"Cannot find label. Document id: {DocumentId}. Mark id {MarkId}");
                    label.Offset = _pendingOffset;
                }
                break;
            case LabelModificationType.Orientation:
                if (Type != LabelModificationType.Orientation)
                {
                    throw new ApplicationException("Unmatched LabelModificationType");
                }
                if (_pendingOrientationIsHorizontal is null)
                {
                    throw new ApplicationException("ModifyLabelAction data not set");
                }

                {
                    var label = LabelService.Current.Get(DocumentId, MarkId) ??
                    throw new ApplicationException($"Cannot find label. Document id: {DocumentId}. Mark id {MarkId}");
                    label.IsHorizontal = (bool)_pendingOrientationIsHorizontal;
                }
                break;
            case LabelModificationType.Position:
                if (Type != LabelModificationType.Position)
                {
                    throw new ApplicationException("Unmatched LabelModificationType");
                }
                if (_pendingPosition is null)
                {
                    throw new ApplicationException("ModifyLabelAction data not set");
                }

                {
                    var label = LabelService.Current.Get(DocumentId, MarkId) ??
                    throw new ApplicationException($"Cannot find label. Document id: {DocumentId}. Mark id {MarkId}");
                    label.Position = _pendingPosition;
                }
                break;
            case LabelModificationType.Style:
                if (Type != LabelModificationType.Style)
                {
                    throw new ApplicationException("Unmatched LabelModificationType");
                }

                {
                    var label = LabelService.Current.Get(DocumentId, MarkId) ??
                    throw new ApplicationException($"Cannot find label. Document id: {DocumentId}. Mark id {MarkId}");
                    label.Style = _pendingStyle;
                }
                break;
            case LabelModificationType.Text:
                if (Type != LabelModificationType.Text)
                {
                    throw new ApplicationException("Unmatched LabelModificationType");
                }
                if (_pendingText is null)
                {
                    throw new ApplicationException("ModifyLabelAction data not set");
                }

                {
                    var label = LabelService.Current.Get(DocumentId, MarkId) ??
                    throw new ApplicationException($"Cannot find label. Document id: {DocumentId}. Mark id {MarkId}");
                    label.Text = _pendingText;
                }
                break;
        }
    }

    public override void Undo()
    {
        switch (Type)
        {
            case LabelModificationType.DecorationLineThrough:
                if (Type != LabelModificationType.DecorationLineThrough)
                {
                    throw new ApplicationException("Unmatched LabelModificationType");
                }
                if (_originalDecorationLineThrough is null)
                {
                    throw new ApplicationException("ModifyLabelAction data not set");
                }

                {
                    var label = LabelService.Current.Get(DocumentId, MarkId) ??
                    throw new ApplicationException($"Cannot find label. Document id: {DocumentId}. Mark id {MarkId}");
                    label.DecorationLineThrough = (bool)_originalDecorationLineThrough;
                }
                break;
            case LabelModificationType.DecorationOverline:
                if (Type != LabelModificationType.DecorationOverline)
                {
                    throw new ApplicationException("Unmatched LabelModificationType");
                }
                if (_originalDecorationOverline is null)
                {
                    throw new ApplicationException("ModifyLabelAction data not set");
                }

                {
                    var label = LabelService.Current.Get(DocumentId, MarkId) ??
                    throw new ApplicationException($"Cannot find label. Document id: {DocumentId}. Mark id {MarkId}");
                    label.DecorationOverline = (bool)_originalDecorationOverline;
                }
                break;
            case LabelModificationType.DecorationUnderline:
                if (Type != LabelModificationType.DecorationUnderline)
                {
                    throw new ApplicationException("Unmatched LabelModificationType");
                }
                if (_originalDecorationUnderline is null)
                {
                    throw new ApplicationException("ModifyLabelAction data not set");
                }

                {
                    var label = LabelService.Current.Get(DocumentId, MarkId) ??
                    throw new ApplicationException($"Cannot find label. Document id: {DocumentId}. Mark id {MarkId}");
                    label.DecorationUnderline = (bool)_originalDecorationUnderline;
                }
                break;
            case LabelModificationType.Fill:
                if (Type != LabelModificationType.Fill)
                {
                    throw new ApplicationException("Unmatched LabelModificationType");
                }
                if (_originalFill is null)
                {
                    throw new ApplicationException("ModifyLabelAction data not set");
                }

                {
                    var label = LabelService.Current.Get(DocumentId, MarkId) ??
                    throw new ApplicationException($"Cannot find label. Document id: {DocumentId}. Mark id {MarkId}");
                    label.Fill = _originalFill;
                }
                break;
            case LabelModificationType.FontFamily:
                if (Type != LabelModificationType.FontFamily)
                {
                    throw new ApplicationException("Unmatched LabelModificationType");
                }
                if (_originalFontFamily is null)
                {
                    throw new ApplicationException("ModifyLabelAction data not set");
                }

                {
                    var label = LabelService.Current.Get(DocumentId, MarkId) ??
                    throw new ApplicationException($"Cannot find label. Document id: {DocumentId}. Mark id {MarkId}");

                    label.FontFamily = _originalFontFamily;
                    label.FontSlant = _originalFontSlant;
                    label.FontWeight = _originalFontWeight;
                }
                break;
            case LabelModificationType.FontSize:
                if (Type != LabelModificationType.FontSize)
                {
                    throw new ApplicationException("Unmatched LabelModificationType");
                }
                if (_originalFontSize is null)
                {
                    throw new ApplicationException("ModifyLabelAction data not set");
                }

                {
                    var label = LabelService.Current.Get(DocumentId, MarkId) ??
                    throw new ApplicationException($"Cannot find label. Document id: {DocumentId}. Mark id {MarkId}");
                    label.FontSize = _originalFontSize;
                }
                break;
            case LabelModificationType.FontStyle:
                if (Type != LabelModificationType.FontStyle)
                {
                    throw new ApplicationException("Unmatched LabelModificationType");
                }
                if (_originalFontSlant is null && _originalFontWeight is null)
                {
                    throw new ApplicationException("ModifyLabelAction data not set");
                }

                {
                    var label = LabelService.Current.Get(DocumentId, MarkId) ??
                    throw new ApplicationException($"Cannot find label. Document id: {DocumentId}. Mark id {MarkId}");

                    if (_originalFontSlant is FontSlant)
                    {
                        label.FontSlant = _originalFontSlant;
                    }
                    if (_originalFontWeight is FontWeight)
                    {
                        label.FontWeight = _originalFontWeight;
                    }
                }
                break;
            case LabelModificationType.LetterSpacing:
                if (Type != LabelModificationType.LetterSpacing)
                {
                    throw new ApplicationException("Unmatched LabelModificationType");
                }
                if (_originalLetterSpacing is null)
                {
                    throw new ApplicationException("ModifyLabelAction data not set");
                }

                {
                    var label = LabelService.Current.Get(DocumentId, MarkId) ??
                    throw new ApplicationException($"Cannot find label. Document id: {DocumentId}. Mark id {MarkId}");
                    label.LetterSpacing = _originalLetterSpacing;
                }
                break;
            case LabelModificationType.Offset:
                if (Type != LabelModificationType.Offset)
                {
                    throw new ApplicationException("Unmatched LabelModificationType");
                }
                if (_originalOffset is null)
                {
                    throw new ApplicationException("ModifyLabelAction data not set");
                }

                {
                    var label = LabelService.Current.Get(DocumentId, MarkId) ??
                    throw new ApplicationException($"Cannot find label. Document id: {DocumentId}. Mark id {MarkId}");
                    label.Offset = _originalOffset;
                }
                break;
            case LabelModificationType.Orientation:
                if (Type != LabelModificationType.Orientation)
                {
                    throw new ApplicationException("Unmatched LabelModificationType");
                }
                if (_originalOrientationIsHorizontal is null)
                {
                    throw new ApplicationException("ModifyLabelAction data not set");
                }

                {
                    var label = LabelService.Current.Get(DocumentId, MarkId) ??
                    throw new ApplicationException($"Cannot find label. Document id: {DocumentId}. Mark id {MarkId}");
                    label.IsHorizontal = (bool)_originalOrientationIsHorizontal;
                }
                break;
            case LabelModificationType.Position:
                if (Type != LabelModificationType.Position)
                {
                    throw new ApplicationException("Unmatched LabelModificationType");
                }
                if (_originalPosition is null)
                {
                    throw new ApplicationException("ModifyLabelAction data not set");
                }

                {
                    var label = LabelService.Current.Get(DocumentId, MarkId) ??
                    throw new ApplicationException($"Cannot find label. Document id: {DocumentId}. Mark id {MarkId}");
                    label.Position = _originalPosition;
                }
                break;
            case LabelModificationType.Style:
                if (Type != LabelModificationType.Style)
                {
                    throw new ApplicationException("Unmatched LabelModificationType");
                }

                {
                    var label = LabelService.Current.Get(DocumentId, MarkId) ??
                    throw new ApplicationException($"Cannot find label. Document id: {DocumentId}. Mark id {MarkId}");
                    label.Style = _originalStyle;
                }
                break;
            case LabelModificationType.Text:
                if (Type != LabelModificationType.Text)
                {
                    throw new ApplicationException("Unmatched LabelModificationType");
                }
                if (_originalText is null)
                {
                    throw new ApplicationException("ModifyLabelAction data not set");
                }

                {
                    var label = LabelService.Current.Get(DocumentId, MarkId) ??
                    throw new ApplicationException($"Cannot find label. Document id: {DocumentId}. Mark id {MarkId}");
                    label.Text = _originalText ?? string.Empty;
                }
                break;
        }
    }

    public void SetDecorationLineThrough(bool decorationLineThrough, LabelModel data)
    {
        if (Type != LabelModificationType.DecorationLineThrough)
        {
            throw new ApplicationException("Unmatched LabelModificationType");
        }

        _originalDecorationLineThrough ??= data.DecorationLineThrough ?? SymbolStyle?.LineThrough;
        _pendingDecorationLineThrough = decorationLineThrough;
    }

    public void SetDecorationOverline(bool decorationOverline, LabelModel data)
    {
        if (Type != LabelModificationType.DecorationOverline)
        {
            throw new ApplicationException("Unmatched LabelModificationType");
        }

        _originalDecorationOverline ??= data.DecorationOverline ?? SymbolStyle?.Overline;
        _pendingDecorationOverline = decorationOverline;
    }

    public void SetDecorationUnderline(bool decorationUnderline, LabelModel data)
    {
        if (Type != LabelModificationType.DecorationUnderline)
        {
            throw new ApplicationException("Unmatched LabelModificationType");
        }

        _originalDecorationUnderline ??= data.DecorationUnderline ?? SymbolStyle?.Underline;
        _pendingDecorationUnderline = decorationUnderline;
    }

    public void SetFill(Color? fill, LabelModel data)
    {
        if (Type != LabelModificationType.Fill)
        {
            throw new ApplicationException("Unmatched LabelModificationType");
        }

        _originalFill ??= data.Fill ?? SymbolStyle?.Fill;
        _pendingFill = fill;
    }

    public void SetFontFamily(string fontFamily, LabelModel data)
    {
        if (Type != LabelModificationType.FontFamily)
        {
            throw new ApplicationException("Unmatched LabelModificationType");
        }

        _originalFontFamily ??= data.FontFamily ?? SymbolStyle?.Family;
        _originalFontSlant ??= data.FontSlant ?? SymbolStyle?.Slant;
        _originalFontWeight ??= data.FontWeight ?? SymbolStyle?.Weight;
        _pendingFontFamily = fontFamily;
        _pendingFontSlant = FontSlant.Normal;
        _pendingFontWeight = FontWeight.Normal;
    }

    public void SetFontSize(double fontSize, LabelModel data)
    {
        if (Type != LabelModificationType.FontSize)
        {
            throw new ApplicationException("Unmatched LabelModificationType");
        }

        _originalFontSize ??= data.FontSize ?? SymbolStyle?.Size;
        _pendingFontSize = fontSize;
    }

    public void SetFontSlant(FontSlant fontSlant, LabelModel data)
    {
        if (Type != LabelModificationType.FontStyle)
        {
            throw new ApplicationException("Unmatched LabelModificationType");
        }

        _originalFontSlant ??= data.FontSlant ?? SymbolStyle?.Slant;
        _pendingFontSlant = fontSlant;
    }

    public void SetFontWeight(FontWeight fontWeight, LabelModel data)
    {
        if (Type != LabelModificationType.FontStyle)
        {
            throw new ApplicationException("Unmatched LabelModificationType");
        }

        _originalFontWeight ??= data.FontWeight ?? SymbolStyle?.Weight;
        _pendingFontWeight = fontWeight;
    }

    public void SetLetterSpacing(double letterSpacing, LabelModel data)
    {
        if (Type != LabelModificationType.LetterSpacing)
        {
            throw new ApplicationException("Unmatched LabelModificationType");
        }

        _originalLetterSpacing ??= data.LetterSpacing ?? SymbolStyle?.LetterSpacing;
        _pendingLetterSpacing = letterSpacing;
    }

    public void SetOffset(Point offset, LabelModel data)
    {
        if (Type != LabelModificationType.Offset)
        {
            throw new ApplicationException("Unmatched LabelModificationType");
        }

        _originalOffset ??= data.Offset ?? new Point(0, 0);
        _pendingOffset = offset;
    }

    public void SetOrientation(bool isHorizontal, LabelModel data)
    {
        if (Type != LabelModificationType.Orientation)
        {
            throw new ApplicationException("Unmatched LabelModificationType");
        }

        _originalOrientationIsHorizontal ??= data.IsHorizontal;
        _pendingOrientationIsHorizontal = isHorizontal;
    }

    public void SetPosition(LabelPosition position, LabelModel data)
    {
        if (Type != LabelModificationType.Position)
        {
            throw new ApplicationException("Unmatched LabelModificationType");
        }

        _originalPosition ??= data.Position;
        _pendingPosition = position;
    }

    public void SetStyle(LabelStyle? style, LabelModel data)
    {
        if (Type != LabelModificationType.Style)
        {
            throw new ApplicationException("Unmatched LabelModificationType");
        }

        _originalStyle ??= data.Style;
        _pendingStyle = style;
    }

    public void SetText(string text, LabelModel data)
    {
        if (Type != LabelModificationType.Text)
        {
            throw new ApplicationException("Unmatched LabelModificationType");
        }

        _originalText ??= data.Text;
        _pendingText = text;
    }
}