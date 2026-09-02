using System;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Templates;
using Avalonia.Data;
using Avalonia.Media;
using Mapress.Services;
using Material.Icons.Avalonia;

namespace Mapress.Controls;

public sealed class FontSelect : ComboBox
{
    public static readonly DirectProperty<FontSelect, string> PlaceholderFontProperty =
        AvaloniaProperty.RegisterDirect<FontSelect, string>(
            nameof(PlaceholderFont),
            o => o.PlaceholderFont,
            (o, v) => o.PlaceholderFont = v);

    protected override Type StyleKeyOverride => typeof(ComboBox);

    public string PlaceholderFont
    {
        get;
        set
        {
            SetAndRaise(PlaceholderFontProperty, ref field, value);
        }
    } = string.Empty;

    public FontSelect()
    {
        DisplayMemberBinding = new Binding(nameof(FontFamily.Name));
        ItemsSource = FontService.SystemFonts;

        SelectionBoxItemTemplate = new FuncDataTemplate<FontFamily?>((data, namescope) =>
        {
            var isValidFont = FontService.SystemFonts.Contains(data);

            var container = new Grid
            {
                ColumnDefinitions = new ColumnDefinitions("Auto, *, Auto")
            };

            var fontLabel = new TextBlock
            {
                Text = data?.Name ?? PlaceholderFont,
                FontStyle = isValidFont ? FontStyle.Normal : FontStyle.Italic,
                TextDecorations = isValidFont ? null : TextDecorations.Strikethrough
            };
            container.Children.Add(fontLabel);
            Grid.SetColumn(fontLabel, 0);

            var spacing = new Panel();
            container.Children.Add(spacing);
            Grid.SetColumn(spacing, 1);

            if (!isValidFont)
            {
                var icon = new MaterialIcon()
                {
                    Kind = Material.Icons.MaterialIconKind.Alert,
                };
                ToolTip.SetTip(icon, "Font not found on system");
                container.Children.Add(icon);
                Grid.SetColumn(icon, 2);
            }

            return container;
        });
    }
}