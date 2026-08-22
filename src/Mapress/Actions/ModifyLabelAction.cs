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
    FontSize,
    Position,
    Text,
}

public sealed class ModifyLabelAction(string label) : ActionBase(label)
{
    private bool? _originalDecorationLineThrough;
    private bool? _originalDecorationOverline;
    private bool? _originalDecorationUnderline;
    private string? _originalFontFamily;
    private double? _originalFontSize;
    private LabelPosition? _originalPosition;
    private string? _originalText;

    private bool? _pendingDecorationLineThrough;
    private bool? _pendingDecorationOverline;
    private bool? _pendingDecorationUnderline;
    private string? _pendingFontFamily;
    private double? _pendingFontSize;
    private LabelPosition? _pendingPosition;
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

    public void SetFontFamily(string fontFamily, LabelModel data)
    {
        if (Type != LabelModificationType.FontFamily)
        {
            throw new ApplicationException("Unmatched LabelModificationType");
        }

        _originalFontFamily ??= data.FontFamily ?? SymbolStyle?.Family;
        _pendingFontFamily = fontFamily;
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

    public void SetPosition(LabelPosition position, LabelModel data)
    {
        if (Type != LabelModificationType.Position)
        {
            throw new ApplicationException("Unmatched LabelModificationType");
        }

        _originalPosition ??= data.Position;
        _pendingPosition = position;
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