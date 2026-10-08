using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Reactive.Linq;
using Avalonia.Media;
using Mapress.Backend;
using Mapress.Common;
using Mapress.Services;
using ReactiveUI;
using ReactiveUI.SourceGenerators;

namespace Mapress.ViewModels;

public partial class LabelStyleViewModel : ViewModelBase
{
    private bool _sync = false;

    private readonly ObservableCollection<FontStyleViewModel> _fontStyles = [];
    public ReadOnlyObservableCollection<FontStyleViewModel> FontStyles { get; }

    [Reactive] private LabelStyle _data;

    [Reactive] private FontFamily? _selectedFontFamily;
    [Reactive] private string _selectedFontName = string.Empty;
    [Reactive] private FontStyleViewModel? _selectedFontStyle;

    [Reactive] private Avalonia.Media.Color _fill;
    [Reactive] private double _fontSize;
    [Reactive] private double _letterSpacing;

    [Reactive] private bool _isLineThrough;
    [Reactive] private bool _isUnderline;
    [Reactive] private bool _isOverline;

    public LabelStyleViewModel(LabelStyle data)
    {
        FontStyles = new(_fontStyles);

        var fontFamily = data.Family;
        SelectedFontFamily = FontService.FindFontByName(fontFamily) ?? new FontFamily(fontFamily);

        SelectedFontName = SelectedFontFamily?.Name ?? Data.Family;
        if (SelectedFontFamily is not null)
        {
            FindFontStyles(SelectedFontFamily);
            MatchFontStyles(FontSlant.Normal, Backend.FontWeight.Normal);
        }

        _sync = true;

        Data = data;

        this.WhenAnyValue(x => x.Data)
            .Subscribe(value =>
            {
                if (!_sync)
                {
                    return;
                }

                _sync = false;

                var fontFamily = value.Family;
                SelectedFontFamily = FontService.FindFontByName(fontFamily) ?? new FontFamily(fontFamily);

                var fillColor = value.Fill;
                if (fillColor is not null)
                {
                    Fill = Utils.ToColor(fillColor);
                }
                FontSize = value.Size;
                LetterSpacing = value.LetterSpacing;

                IsLineThrough = value.LineThrough;
                IsOverline = value.Overline;
                IsUnderline = value.Underline;

                _sync = true;
            });
        this.WhenAnyValue(x => x.SelectedFontFamily)
            .Skip(1)
            .Subscribe(value =>
            {
                if (!_sync)
                {
                    return;
                }

                SelectedFontName = value?.Name ?? Data.Family;
                _fontStyles.Clear();

                if (value is null)
                {
                    return;
                }

                FindFontStyles(value);
                MatchFontStyles(FontSlant.Normal, Backend.FontWeight.Normal);

                UpdateData();
            });
        this.WhenAnyValue(x => x.SelectedFontStyle)
            .Skip(1)
            .Subscribe(_ =>
            {
                if (!_sync)
                {
                    return;
                }
                UpdateData();
            });
        this.WhenAnyValue(
                x => x.IsLineThrough,
                x => x.IsOverline,
                x => x.IsUnderline,
                x => x.Fill,
                x => x.FontSize,
                x => x.LetterSpacing
            )
            .Skip(1)
            .Subscribe(_ =>
            {
                if (!_sync)
                {
                    return;
                }
                UpdateData();
            });
    }

    private void FindFontStyles(FontFamily font)
    {
        var normalStyle = new FontStyleViewModel();
        _fontStyles.Add(normalStyle);

        foreach (var typeface in font.FamilyTypefaces)
        {
            var model = new FontStyleViewModel(typeface);
            if (_fontStyles.All(x => x.Name != model.Name))
            {
                _fontStyles.Add(model);
            }
        }
    }

    private void MatchFontStyles(FontSlant slant, Backend.FontWeight weight)
    {
        SelectedFontStyle = FontStyles.FirstOrDefault(
            x => x.Slant == slant && x.Weight == weight
        );
    }

    private void UpdateData()
    {
        _sync = false;

        Data = new LabelStyle(
            IsLineThrough,
            IsOverline,
            IsUnderline,
            Utils.ToBackendColor(Fill),
            SelectedFontFamily?.Name ?? Data.Family,
            FontSize,
            SelectedFontStyle?.Slant ?? Data.Slant,
            SelectedFontStyle?.Weight ?? Data.Weight,
            LetterSpacing,
            null, // TODO: stroke
            0 // TODO: strokeWidth
        );

        _sync = true;
    }
}
