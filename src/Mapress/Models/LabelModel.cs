using Mapress.Backend;
using Mapress.Common;

namespace Mapress.Models;

public class LabelModel(Label data) : NotifyPropChanged
{
    public Label Data { get; } = data;

    public bool? DecorationLineThrough
    {
        get => Data.GetDecorationLineThrough();
        set
        {
            if (DecorationLineThrough != value && value is not null)
            {
                Data.SetDecorationLineThrough((bool)value);
                OnPropChanged();
            }
        }
    }
    public bool? DecorationOverline
    {
        get => Data.GetDecorationOverline();
        set
        {
            if (DecorationOverline != value && value is not null)
            {
                Data.SetDecorationOverline((bool)value);
                OnPropChanged();
            }
        }
    }
    public bool? DecorationUnderline
    {
        get => Data.GetDecorationUnderline();
        set
        {
            if (DecorationUnderline != value && value is not null)
            {
                Data.SetDecorationUnderline((bool)value);
                OnPropChanged();
            }
        }
    }
    public Color? Fill
    {
        get => Data.GetFill();
        set
        {
            if (Fill != value && value is Color color)
            {
                Data.SetFill(color);
                OnPropChanged();
            }
        }
    }
    public string? FontFamily
    {
        get => Data.GetFontFamily();
        set
        {
            if (FontFamily != value && value is not null)
            {
                Data.SetFontFamily(value);
                OnPropChanged();
            }
        }
    }
    public double? FontSize
    {
        get => Data.GetFontSize();
        set
        {
            if (FontSize != value && value is not null)
            {
                Data.SetFontSize((double)value);
                OnPropChanged();
            }
        }
    }
    public FontSlant? FontSlant
    {
        get => Data.GetFontSlant();
        set
        {
            if (FontSlant != value && value is FontSlant slant)
            {
                Data.SetFontSlant(slant);
                OnPropChanged();
            }
        }
    }
    public FontWeight? FontWeight
    {
        get => Data.GetFontWeight();
        set
        {
            if (FontWeight != value && value is FontWeight weight)
            {
                Data.SetFontWeight(weight);
                OnPropChanged();
            }
        }
    }
    public bool IsHorizontal
    {
        get => Data.IsHorizontal();
        set
        {
            if (IsHorizontal != value)
            {
                Data.SetHorizontal(value);
                OnPropChanged();
            }
        }
    }
    public double? LetterSpacing
    {
        get => Data.GetLetterSpacing();
        set
        {
            if (LetterSpacing != value && value is not null)
            {
                Data.SetLetterSpacing((double)value);
                OnPropChanged();
            }
        }
    }
    public Point? Offset
    {
        get => Data.GetOffset();
        set
        {
            if (Offset != value && value is Point offset)
            {
                Data.SetOffset(offset);
                OnPropChanged();
            }
        }
    }
    public LabelPosition Position
    {
        get => Data.GetPosition();
        set
        {
            if (Position != value)
            {
                Data.SetPosition(value);
                OnPropChanged();
            }
        }
    }
    public LabelStyle? Style
    {
        get => Data.GetStyle();
        set
        {
            Data.SetStyle(value);
            OnPropChanged();
        }
    }
    public string Text
    {
        get => Data.GetText();
        set
        {
            if (Text != value)
            {
                Data.SetText(value);
                OnPropChanged();
            }
        }
    }
}
