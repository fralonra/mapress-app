using System;
using Mapress.Backend;
using Mapress.Models;
using Mapress.Services;

namespace Mapress.Actions;

public enum LabelModificationType
{
    FontFamily,
    FontSize,
    Position,
    Text,
}

public sealed class ModifyLabelAction(string label) : ActionBase(label)
{
    private string? _originalFontFamily;
    private double? _originalFontSize;
    private LabelPosition? _originalPosition;
    private string? _originalText;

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