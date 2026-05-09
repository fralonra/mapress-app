using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Reactive.Linq;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using DynamicData;
using DynamicData.Binding;
using Mapress.Models;
using Mapress.Services;
using Mapress.Views.Dialogs;
using ReactiveUI;
using ReactiveUI.SourceGenerators;

namespace Mapress.ViewModels;

public partial class LayersViewModel : ViewModelBase
{
    private readonly DocumentModel _document;

    [Reactive] private LayerViewModel? _layer;

    private readonly ReadOnlyObservableCollection<LayerViewModel> _layers;
    public ReadOnlyObservableCollection<LayerViewModel> Layers => _layers;

    private readonly IObservable<bool> _hasLayerSelected;

    public LayersViewModel(DocumentModel document)
    {
        // ProjectService.Current.PropChanged += ProjectPropChanged;

        // BindDocument(ProjectService.Current.Document);
        // if (_document is null)
        // {
        //     _layers = new ReadOnlyObservableCollection<LayerViewModel>([]);
        // }

        _document = document;
        _document.PropChanged += DocumentPropChanged;

        _document.Layers
            .ToObservableChangeSet()
            .Transform(layer => new LayerViewModel(layer))
            .ObserveOn(RxApp.MainThreadScheduler)
            .Bind(out _layers)
            .Subscribe();

        _hasLayerSelected = this.WhenAnyValue(x => x.Layer, (LayerViewModel? value) => value is not null);

        // this.WhenAnyValue(x => x.Layer)
        //     .Subscribe(value => _document?.Layer = value?.Layer);
    }

    private void DocumentPropChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
    {
        switch (e.PropertyName)
        {
            case nameof(DocumentModel.Layer):
                Layer = Layers.FirstOrDefault(x => x.Layer == _document.Layer);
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
    //     _document?.PropChanged += DocumentPropChanged;

    //     _document?.Layers
    //         .ToObservableChangeSet()
    //         .Transform(document => new LayerViewModel(document))
    //         .ObserveOn(RxApp.MainThreadScheduler)
    //         .Bind(out _layers)
    //         .Subscribe();
    // }

    private bool CanAddRasterLayer() => Layers.Count < 10;
    [ReactiveCommand(CanExecute = nameof(CanAddRasterLayer))]
    private void NewRasterLayer()
    {
        DocumentService.NewLayerRaster(_document);
    }

    private bool CanAddVectorLayer() => Layers.Count < 10;
    [ReactiveCommand(CanExecute = nameof(CanAddVectorLayer))]
    private void NewVectorLayer()
    {
        DocumentService.NewLayerVector(_document);
    }

    [ReactiveCommand]
    private void RemoveLayer(LayerViewModel layer)
    {
        DocumentService.RemoveLayer(_document, Layers.IndexOf(layer));
    }

    [ReactiveCommand(CanExecute = nameof(_hasLayerSelected))]
    private async Task RemoveSelectedLayerAsync()
    {
        if (Layer is null)
        {
            return;
        }

        if (Application.Current?.ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            var window = desktop.MainWindow;
            if (window is null)
            {
                return;
            }

            var dialog = new ConfirmDialog("Are you sure you want to delete this layer: " + Layer.Name + " ?");
            bool? result = await dialog.ShowDialog<bool?>(window);
            if (result == true)
            {
                DocumentService.RemoveLayer(_document, Layers.IndexOf(Layer));
            }
        }
    }
}