using Mapress.Backend;
using Mapress.Common;

namespace Mapress.Models;

public class LabelModel(Label data) : NotifyPropChanged
{
    public Label Data { get; } = data;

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
