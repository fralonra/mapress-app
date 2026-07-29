using System;
using System.Collections;
using System.Linq;
using Avalonia.Controls;
using Avalonia.Media;

namespace Mapress.Controls;

public sealed class FontSelect : ComboBox
{
    protected override Type StyleKeyOverride => typeof(ComboBox);

    public new IEnumerable? ItemsSource
    {
        get => base.ItemsSource;
        private set => base.ItemsSource = value;
    }

    public FontSelect()
    {
        ItemsSource = FontManager.Current.SystemFonts
            .Select(fontFamily => fontFamily.Name);
    }
}