using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Reactive.Linq;
using System.Threading.Tasks;
using Avalonia;
using DynamicData;
using DynamicData.Binding;
using Mapress.Actions;
using Mapress.Models;
using Mapress.Services;
using Mapress.Views;
using ReactiveUI;
using ReactiveUI.SourceGenerators;

namespace Mapress.ViewModels;

public partial class LayersViewModel : ViewModelBase
{
    private readonly DocumentModel _document;

    private readonly IObservable<bool> _hasItemSelected;

    public Guid DocumentId { get; }

    private readonly ReadOnlyObservableCollection<LayerViewModel> _layers;
    public ReadOnlyObservableCollection<LayerViewModel> Layers => _layers;

    [Reactive] private LayerViewModel? _selectedLayer;

    public LayersViewModel(Guid documentId)
    {
        DocumentId = documentId;

        _document = DocumentService.Current.Get(documentId)!;

        _hasItemSelected = this.WhenAnyValue(x => x.SelectedLayer, (LayerViewModel? value) => value is not null);

        this.WhenAnyValue(x => x.SelectedLayer)
            .Subscribe(value => _document.Layer = value?.Id);

        var layersPipeline = DocumentService.Current.Get(documentId)!.Layers
            .ToObservableChangeSet()
            .Transform(id => LayerService.Current.GetOrRegisterViewModel(DocumentId, id))
            .ObserveOn(RxApp.MainThreadScheduler)
            .Bind(out _layers)
            .Subscribe();
        var layerPipeline = _document
            .WhenAnyValue(x => x.Layer)
            .Subscribe(value => SelectedLayer = Layers.FirstOrDefault(x => x.Id == value));

        Disposables.Add(layerPipeline);
        Disposables.Add(layersPipeline);
    }

    public void MoveLayer(int from, int to)
    {
        var action = new MoveLayerAction("Move layer")
        {
            DocumentId = DocumentId,
            From = from,
            To = to
        };
        ActionService.Current?.ExecuteCommand(action);
    }

    [ReactiveCommand]
    private async Task NewRasterLayerAsync()
    {
        await GlobalCmdsViewModel.Current.NewLayerRasterCommand.Execute();
    }

    [ReactiveCommand]
    private async Task NewVectorLayerAsync()
    {
        await GlobalCmdsViewModel.Current.NewLayerVectorCommand.Execute();
    }

    [ReactiveCommand(CanExecute = nameof(_hasItemSelected))]
    private async Task RemoveSelectedLayerAsync()
    {
        if (SelectedLayer is null)
        {
            return;
        }

        await GlobalCmdsViewModel.Current.DeleteLayerCommand.Execute(SelectedLayer.Id);
    }
}