using System;
using System.Collections;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Templates;
using Avalonia.Media;
using Mapress.Services;
using Mapress.ViewModels;
using Material.Icons.Avalonia;

namespace Mapress.Controls;

public sealed class PaletteSelect : ComboBox, IPaletteChangedNotify
{
    private readonly IDataTemplate? _invalidSelectionBoxItemTemplate;

    static PaletteSelect()
    {
        PlaceholderTextProperty.OverrideMetadata<PaletteSelect>(
            new StyledPropertyMetadata<string?>(
                defaultValue: string.Empty,
                coerce: (sender, value) => string.Empty
            )
        );
    }

    protected override Type StyleKeyOverride => typeof(ComboBox);

    public new IEnumerable? ItemsSource
    {
        get => base.ItemsSource;
        private set => base.ItemsSource = value;
    }

    public PaletteSelect()
    {
        _invalidSelectionBoxItemTemplate = new FuncDataTemplate<PaletteViewModel?>((data, namescope) =>
        {
            var container = new Grid
            {
                ColumnDefinitions = new ColumnDefinitions("Auto,*,Auto")
            };

            var fontLabel = new TextBlock
            {
                Text = "[Missing Palette]",
                FontStyle = FontStyle.Italic,
                TextDecorations = TextDecorations.Strikethrough
            };
            container.Children.Add(fontLabel);
            Grid.SetColumn(fontLabel, 0);

            var spacing = new Panel();
            container.Children.Add(spacing);
            Grid.SetColumn(spacing, 1);

            var icon = new MaterialIcon()
            {
                Kind = Material.Icons.MaterialIconKind.Alert,
            };
            ToolTip.SetTip(icon, "Palette not found. Have you loaded the correct palette yet?");
            container.Children.Add(icon);
            Grid.SetColumn(icon, 2);

            return container;
        });

        PaletteService.Current.RegisterPaletteWatcher(this);

        ResetPalettes();
    }

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnDetachedFromVisualTree(e);

        PaletteService.Current.UnRegisterPaletteWatcher(this);
    }

    protected override void OnPropertyChanged(
AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);

        if (change.Property == SelectedItemProperty ||
            change.Property == ItemsSourceProperty)
        {
            UpdateSelectionTemplate();
        }
    }

    public void OnPaletteRegistered(Guid id)
    {
        ResetPalettes();
    }

    public void OnPaletteRemoved(Guid id)
    {
        ResetPalettes();
    }

    private void ResetPalettes()
    {
        var palettes = PaletteService.Current.PaletteViewModels;
        ItemsSource = new ReadOnlyObservableCollection<PaletteViewModel>(palettes);

        Trace.Assert(palettes.Count > 0, "No usable palettes found");
    }

    private void UpdateSelectionTemplate()
    {
        var isValid = PaletteService.Current.PaletteViewModels.Contains(SelectedItem);

        SetCurrentValue(
            SelectionBoxItemTemplateProperty,
            isValid ? null : _invalidSelectionBoxItemTemplate
        );
    }
}
