using Mapress.Backend;
using Mapress.Common;

namespace Mapress.Models;

public class LabelModel(Label data) : NotifyPropChanged
{
    public Label Data { get; } = data;

    public string FontFamily
    {
        get => Data.GetFontFamily() ?? string.Empty;
        set
        {
            if (FontFamily != value)
            {
                Data.SetFontFamily(value);
                OnPropChanged();
            }
        }
    }
    public double FontSize
    {
        get => Data.GetFontSize() ?? 0;
        set
        {
            if (FontSize != value)
            {
                Data.SetFontSize(value);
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
