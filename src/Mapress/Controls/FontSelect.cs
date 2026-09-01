using System;
using System.Collections;
using Avalonia.Controls;
using Avalonia.Data;
using Avalonia.Media;
using Mapress.Services;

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
        DisplayMemberBinding = new Binding(nameof(FontFamily.Name));
        ItemsSource = FontService.SystemFonts;
    }
}