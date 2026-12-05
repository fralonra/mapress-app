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

public interface ILastSelectedSymbolStorage
{
    static abstract ulong? LastSymbol { get; set; }
    static abstract Guid? LastSymbolSet { get; set; }
}

public abstract class SymbolSelectBase<T> : ComboBox, ISymbolSetChangedNotify
    where T : SymbolViewModel
{
    private readonly IDataTemplate? _invalidSelectionBoxItemTemplate;

    static SymbolSelectBase()
    {
        PlaceholderTextProperty.OverrideMetadata<SymbolSelectBase<T>>(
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

    public SymbolSelectBase()
    {
        _invalidSelectionBoxItemTemplate = new FuncDataTemplate<T?>((data, namescope) =>
        {
            var container = new Grid
            {
                ColumnDefinitions = new ColumnDefinitions("Auto,*,Auto")
            };

            var fontLabel = new TextBlock
            {
                Text = "[Missing Symbol]",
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
            ToolTip.SetTip(icon, "Symbol not found. Have you loaded the correct symbol set yet?");
            container.Children.Add(icon);
            Grid.SetColumn(icon, 2);

            return container;
        });

        SymbolSetService.Current.RegisterSymbolSetWatcher(this);

        ResetSymbols();
    }

    public abstract ObservableCollection<T> GetSymbols();

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnDetachedFromVisualTree(e);

        SymbolSetService.Current.UnRegisterSymbolSetWatcher(this);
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

    public void OnSymbolSetRegistered(Guid id)
    {
        ResetSymbols();
    }

    public void OnSymbolSetRemoved(Guid id)
    {
        ResetSymbols();
    }

    private void ResetSymbols()
    {
        var symbols = GetSymbols();
        ItemsSource = new ReadOnlyObservableCollection<T>(symbols);

        Trace.Assert(symbols.Count > 0, "No usable symbols found");
    }

    private void UpdateSelectionTemplate()
    {
        var isValid = GetSymbols().Contains(SelectedItem);

        SetCurrentValue(
            SelectionBoxItemTemplateProperty,
            isValid ? null : _invalidSelectionBoxItemTemplate
        );
    }
}

public sealed class BlockSymbolSelect : SymbolSelectBase<BlockSymbolViewModel>, ILastSelectedSymbolStorage
{
    public static ObservableCollection<BlockSymbolViewModel> Symbols => SymbolSetService.Current.Blocks;

    public static ulong? LastSymbol { get; set; }
    public static Guid? LastSymbolSet { get; set; }

    public override ObservableCollection<BlockSymbolViewModel> GetSymbols()
    {
        return Symbols;
    }
}

public sealed class LineSymbolSelect : SymbolSelectBase<LineSymbolViewModel>, ILastSelectedSymbolStorage
{
    public static ObservableCollection<LineSymbolViewModel> Symbols => SymbolSetService.Current.Lines;

    public static ulong? LastSymbol { get; set; }
    public static Guid? LastSymbolSet { get; set; }

    public override ObservableCollection<LineSymbolViewModel> GetSymbols()
    {
        return Symbols;
    }
}

public sealed class PointSymbolSelect : SymbolSelectBase<PointSymbolViewModel>, ILastSelectedSymbolStorage
{
    public static ObservableCollection<PointSymbolViewModel> Symbols => SymbolSetService.Current.Points;

    public static ulong? LastSymbol { get; set; }
    public static Guid? LastSymbolSet { get; set; }

    public override ObservableCollection<PointSymbolViewModel> GetSymbols()
    {
        return Symbols;
    }
}