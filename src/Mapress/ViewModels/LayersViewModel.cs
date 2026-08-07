using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Reactive.Disposables.Fluent;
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

        var layersPipeline = DocumentService.Current.GetLayers(documentId)
            .ToObservableChangeSet()
            .Transform(id =>
            {
                if (LayerService.Current.Get(DocumentId, id)!.IsRaster())
                {
                    return (LayerViewModel)new RasterLayerViewModel(DocumentId, id);
                }

                return new VectorLayerViewModel(DocumentId, id);
            })
            .ObserveOn(RxApp.MainThreadScheduler)
            .Bind(out _layers)
            .Subscribe();
        var layerPipeline = _document
            .WhenAnyValue(x => x.Layer)
            .Subscribe(value => SelectedLayer = Layers.FirstOrDefault(x => x.Id == value));
        this.WhenActivated(d =>
        {
            layerPipeline.DisposeWith(d);
            layersPipeline.DisposeWith(d);
        });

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
        var window = LifetimeService.Current.MainWindow!;
        var dialog = new NewLayerDialog();

        bool? result = await dialog.ShowDialog<bool?>(window);
        if (result == true)
        {
            var action = new AddLayerAction("Add raster layer")
            {
                DocumentId = DocumentId,
                IsRaster = true
            };
            ActionService.Current?.ExecuteCommand(action);

            if (action.LayerId is ulong id)
            {
                var layer = LayerService.Current.Get(DocumentId, id)!;
                if (layer is RasterLayerModel model && dialog.DataContext is NewLayerDialogViewModel vm)
                {
                    model.TrySetPalette(vm.SelectedPalette.Data);
                }
            }
        }
    }

    [ReactiveCommand]
    private async Task NewVectorLayerAsync()
    {
        var window = LifetimeService.Current.MainWindow!;
        var dialog = new NewLayerDialog();

        bool? result = await dialog.ShowDialog<bool?>(window);
        if (result == true)
        {
            ActionService.Current?.ExecuteCommand(
                new AddLayerAction("Add vector layer")
                {
                    DocumentId = DocumentId
                });
        }
    }

    [ReactiveCommand(CanExecute = nameof(_hasItemSelected))]
    private async Task RemoveSelectedLayerAsync()
    {
        if (SelectedLayer is null)
        {
            return;
        }

        var window = LifetimeService.Current.MainWindow!;
        var dialog = new ConfirmDialog("Are you sure you want to delete this layer: " + SelectedLayer.Name + " ?");

        bool? result = await dialog.ShowDialog<bool?>(window);
        if (result == true)
        {
            ActionService.Current?.ExecuteCommand(
                new RemoveLayerAction("Remove layer")
                {
                    DocumentId = DocumentId,
                    Index = (ulong)Layers.IndexOf(SelectedLayer),
                    LayerId = SelectedLayer.Id
                });

            CanvasService.Current.RequestRedraw();
        }
    }
}