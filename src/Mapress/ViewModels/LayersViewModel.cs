using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Reactive.Disposables.Fluent;
using System.Reactive.Linq;
using System.Threading.Tasks;
using Avalonia;
using DynamicData;
using DynamicData.Binding;
using Mapress.Models;
using Mapress.Services;
using Mapress.ViewModels.Dialogs;
using Mapress.Views.Dialogs;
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

    [Reactive] private LayerViewModel? _layer;

    public LayersViewModel(Guid documentId)
    {
        DocumentId = documentId;

        var service = DocumentService.Current;

        _document = service.Get(documentId)!;
        _document.PropertyChanged += DocumentPropChanged;

        _hasItemSelected = this.WhenAnyValue(x => x.Layer, (LayerViewModel? value) => value != null);

        this.WhenAnyValue(x => x.Layer)
            .Subscribe(value => _document?.Layer = value?.Id);

        var layersPipeline = service.GetLayers(documentId)
            .ToObservableChangeSet()
            .Transform(id => new LayerViewModel(id))
            .ObserveOn(RxApp.MainThreadScheduler)
            .Bind(out _layers)
            .Subscribe();
        this.WhenActivated(d => layersPipeline.DisposeWith(d));
    }

    private void DocumentPropChanged(object? sender, PropertyChangedEventArgs e)
    {
        switch (e.PropertyName)
        {
            case nameof(DocumentModel.Layer):
                Layer = Layers.FirstOrDefault(x => x.Id == _document.Layer);
                break;
        }
    }

    // private void ProjectPropChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
    // {
    //     switch (e.PropertyName)
    //     {
    //         case nameof(ProjectService.Document):
    //             BindDocument(ProjectService.Current.Document);
    //             break;
    //     }
    // }

    // private void BindDocument(DocumentService? document)
    // {
    //     Serilog.Log.Information("Binding to document: {Document}", document?.Name);
    //     Serilog.Log.Information("Current selected layer: {Layer}", Layer?.Layer.Name);
    //     _document = document;
    //     _document?.PropertyChanged += DocumentPropChanged;

    //     _document?.Layers
    //         .ToObservableChangeSet()
    //         .Transform(document => new LayerViewModel(document))
    //         .ObserveOn(RxApp.MainThreadScheduler)
    //         .Bind(out _layers)
    //         .Subscribe();
    // }

    [ReactiveCommand]
    private async Task NewRasterLayerAsync()
    {
        var window = LifetimeService.Current.MainWindow!;
        var dialog = new NewLayerDialog();

        bool? result = await dialog.ShowDialog<bool?>(window);
        if (result == true)
        {
            var layerId = DocumentService.Current.NewLayerRaster(DocumentId);
            if (layerId is Guid id)
            {
                var layer = LayerService.Current.Get(id)!;
                if (layer is RasterLayerModel model && dialog.DataContext is NewLayerDialogViewModel vm)
                {
                    model.SetPalette(vm.SelectedPalette.Data);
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
            DocumentService.Current.NewLayerVector(DocumentId);
        }
    }

    [ReactiveCommand]
    private void RemoveLayer(LayerViewModel layer)
    {
        DocumentService.Current.RemoveLayer(DocumentId, layer.Id);
    }

    [ReactiveCommand(CanExecute = nameof(_hasItemSelected))]
    private async Task RemoveSelectedLayerAsync()
    {
        if (Layer is null)
        {
            return;
        }

        var window = LifetimeService.Current.MainWindow!;
        var dialog = new ConfirmDialog("Are you sure you want to delete this layer: " + Layer.Name + " ?");

        bool? result = await dialog.ShowDialog<bool?>(window);
        if (result == true)
        {
            DocumentService.Current.RemoveLayer(DocumentId, Layer.Id);
        }
    }
}