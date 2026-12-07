using System;
using System.Diagnostics;
using System.Reactive;
using System.Reactive.Linq;
using System.Threading.Tasks;
using Avalonia.Media;
using Mapress.Backend;
using Mapress.Models;
using Mapress.Services;
using ReactiveUI;
using ReactiveUI.SourceGenerators;

namespace Mapress.ViewModels;

public partial class SymbolEditorWindowViewModel : ViewModelBase
{
    private IDisposable? _thumbnailPipeline;

    private readonly Symbol _originalData;

    public Interaction<Unit, Unit> CloseInteraction { get; } = new();

    [Reactive] private SymbolViewModel _data;
    [Reactive] private IImage? _thumbnail;

    public SymbolEditorWindowViewModel(Symbol symbol)
    {
        _originalData = symbol;

        ResetData();
    }

    public override void Dispose()
    {
        base.Dispose();

        _thumbnailPipeline?.Dispose();
    }

    private void ResetData()
    {
        _thumbnailPipeline?.Dispose();

        var data = BackendMethods.CloneSymbol(_originalData);
        if (data.IsBlock())
        {
            Data = new BlockSymbolViewModel(new BlockSymbolModel(data));
        }
        else if (data.IsLine())
        {
            Data = new LineSymbolViewModel(new LineSymbolModel(data));
        }
        else if (data.IsPoint())
        {
            Data = new PointSymbolViewModel(new PointSymbolModel(data));
        }
        else
        {
            throw new UnreachableException("THIS SHOULD NOT HAPPEN");
        }

        _thumbnailPipeline = Data
            .WhenAnyValue(x => x.Thumbnail)
            .Subscribe(value => Thumbnail = value);
    }

    [ReactiveCommand]
    private void AddElement()
    {
        Data.AddElement();
    }

    [ReactiveCommand]
    private async Task CancelAsync()
    {
        await CloseInteraction.Handle(Unit.Default);
    }

    [ReactiveCommand]
    private async Task ConfirmAsync()
    {
        var symbol = Data.Data;
        symbol.SetLabelStyle(Data.LabelViewModel.Data);

        var notEqual = !BackendMethods.IsSymbolsEqual(_originalData, Data.Data.Data);
        if (notEqual)
        {
            SymbolSetService.Current.UpdateSymbol(Data.SymbolSetId, Data.SymbolId, symbol.Data);

            // TODO: redraw only when needed
            ChoreographyService.MarkStaleBoundingBoxesCurrent();
            ChoreographyService.MarkDirtyCurrent();
        }

        await CloseInteraction.Handle(Unit.Default);
    }

    [ReactiveCommand]
    private void Reset()
    {
        ResetData();
    }

    [ReactiveCommand]
    private void UpdateThumbnail()
    {
        Data.UpdateThumbnail();
    }
}