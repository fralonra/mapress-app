using System;
using System.Reactive.Disposables.Fluent;
using System.Reactive.Linq;
using Mapress.Models;
using Mapress.Services;
using ReactiveUI;
using ReactiveUI.SourceGenerators;

namespace Mapress.ViewModels;

public partial class LabelViewModel : ViewModelBase
{
    [Reactive] private string _fontFamily;
    [Reactive] private double _fontSize;
    [Reactive] private string _text;

    public LabelViewModel(LabelModel data)
    {
        FontFamily = data.FontFamily;
        FontSize = data.FontSize;
        Text = data.Text;

        this.WhenAnyValue(x => x.FontFamily)
            .Subscribe(value => data.FontFamily = value);
        this.WhenAnyValue(x => x.FontSize)
            .Subscribe(value => data.FontSize = value);
        this.WhenAnyValue(x => x.Text)
            .Subscribe(value => data.Text = value);

        var fontFamilyPipeline = data
            .WhenAnyValue(x => x.FontFamily)
            .Subscribe(value => FontFamily = value);
        var fontSizePipeline = data
            .WhenAnyValue(x => x.FontSize)
            .Subscribe(value => FontSize = value);
        var textPipeline = data
            .WhenAnyValue(x => x.Text)
            .Subscribe(value => Text = value);

        var redrawPipeline = data
            .WhenAnyValue(
                x => x.FontFamily,
                x => x.FontSize,
                x => x.Text
            )
            .Subscribe(_ => CanvasService.Current.RequestRedraw());
        this.WhenActivated(d =>
        {
            fontFamilyPipeline.DisposeWith(d);
            fontSizePipeline.DisposeWith(d);
            textPipeline.DisposeWith(d);
            redrawPipeline.DisposeWith(d);
        });
    }
}
