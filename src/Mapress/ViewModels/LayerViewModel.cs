using System;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Linq;
using System.Reactive.Disposables.Fluent;
using System.Reactive.Linq;
using DynamicData;
using DynamicData.Binding;
using DynamicData.Kernel;
using Mapress.Actions;
using Mapress.Models;
using Mapress.Services;
using ReactiveUI;
using ReactiveUI.SourceGenerators;

namespace Mapress.ViewModels;

public abstract partial class LayerViewModel : ViewModelBase
{
    protected readonly LayerModel _data;

    public Guid DocumentId;
    public ulong Id;

    [Reactive] private string _name = string.Empty;
    [Reactive] private bool _visible;
    [Reactive] private bool _locked;
    [Reactive] private double _opacity;

    [Reactive] private bool _isVector;

    public LayerViewModel(Guid documentId, ulong id)
    {
        DocumentId = documentId;
        Id = id;

        _data = LayerService.Current.Get(documentId, id)!;

        Name = _data.Name;
        Visible = _data.Visible;
        Locked = _data.Locked;
        Opacity = _data.Opacity;

        IsVector = _data.IsVector();

        this.WhenAnyValue(x => x.Name)
            .Subscribe(value =>
            {
                if (value.Trim() == string.Empty)
                {
                    _data.Name = $"Layer {_data.Id}";
                }
                else
                {
                    _data.Name = value;
                }
            });
        this.WhenAnyValue(x => x.Visible)
            .Subscribe(value =>
            {
                _data.Visible = value;
                CanvasService.Current.RequestRedraw();
            });
        this.WhenAnyValue(x => x.Locked)
            .Subscribe(value =>
            {
                _data.Locked = value;
                CanvasService.Current.RequestCursorChange();
            });
        this.WhenAnyValue(x => x.Opacity)
            .Subscribe(value =>
            {
                _data.Opacity = value;
                CanvasService.Current.RequestRedraw();
            });

        var namePipeline = _data
            .WhenAnyValue(x => x.Name)
            .Subscribe(value => Name = value);
        var lockedPipeline = _data
            .WhenAnyValue(x => x.Locked)
            .Subscribe(value => Locked = value);
        var opacityPipeline = _data
            .WhenAnyValue(x => x.Opacity)
            .Subscribe(value => Opacity = value);
        var visiblePipeline = _data
            .WhenAnyValue(x => x.Visible)
            .Subscribe(value => Visible = value);
        this.WhenActivated(d =>
        {
            namePipeline.DisposeWith(d);
            lockedPipeline.DisposeWith(d);
            opacityPipeline.DisposeWith(d);
            visiblePipeline.DisposeWith(d);
        });
    }

    [ReactiveCommand]
    private void ToggleLocked()
    {
        _data.Locked = !_data.Locked;
    }

    [ReactiveCommand]
    private void ToggleVisible()
    {
        _data.Visible = !_data.Visible;
    }
}

public sealed partial class RasterLayerViewModel : LayerViewModel
{
    private readonly ObservableCollection<PaletteViewModel> _palettes;
    public ReadOnlyObservableCollection<PaletteViewModel> Palettes { get; }

    [Reactive] private PaletteViewModel? _selectedPalette;

    public RasterLayerViewModel(Guid documentId, ulong id) : base(documentId, id)
    {
        _palettes = new ObservableCollection<PaletteViewModel>(
            PaletteService.Current.List().Select(x => new PaletteViewModel(x.Key))
        );
        Palettes = new(_palettes);

        Trace.Assert(Palettes.Count > 0, "No usable palettes found");

        if (_data is RasterLayerModel data)
        {
            SelectedPalette = Palettes.FirstOrDefault(x => x.Id == data.PaletteId);
        }

        this.WhenAnyValue(x => x.SelectedPalette)
            .Subscribe(value =>
            {
                if (_data is RasterLayerModel data && value is not null)
                {
                    data.TrySetPalette(PaletteService.Current.Get(value.Id)!.Data);
                    CanvasService.Current.RequestRedraw();
                }
            });
    }
}

public sealed partial class VectorLayerViewModel : LayerViewModel
{
    private bool _syncService = true;
    private bool _syncViewModel = true;

    private readonly ReadOnlyObservableCollection<MarkViewModel> _marks;
    public ReadOnlyObservableCollection<MarkViewModel> Marks => _marks;

    public ObservableCollectionExtended<MarkViewModel> SelectedMarks { get; } = [];

    public VectorLayerViewModel(Guid documentId, ulong id) : base(documentId, id)
    {
        if (_data is VectorLayerModel data)
        {
            SelectedMarks
                .ToObservableChangeSet()
                .ToCollection()
                .ObserveOn(RxApp.MainThreadScheduler)
                .Subscribe(value =>
                {
                    if (!_syncService)
                    {
                        return;
                    }

                    _syncViewModel = false;

                    DocumentService.Current.DeselecAllMarks(documentId);
                    foreach (var mark in value)
                    {
                        DocumentService.Current.SelectMark(documentId, mark.Id);
                    }

                    CanvasService.Current.RequestRedraw();

                    _syncViewModel = true;
                });

            var marksPipeline = data.Marks
                .ToObservableChangeSet()
                .Transform(markId =>
                {
                    // TODO: use simpler view model
                    var mark = MarkService.Current.Get(documentId, markId);
                    if (mark is BlockMarkModel block)
                    {
                        return (MarkViewModel)new BlockMarkViewModel(block);
                    }
                    if (mark is ExternalMarkModel external)
                    {
                        return new ExternalMarkViewModel(external);
                    }
                    if (mark is LabelMarkModel label)
                    {
                        return new LabelMarkViewModel(label);
                    }
                    if (mark is LineMarkModel line)
                    {
                        return new LineMarkViewModel(line);
                    }
                    if (mark is PointMarkModel point)
                    {
                        return new PointMarkViewModel(point);
                    }

                    throw new UnreachableException("THIS SHOULD NOT HAPPEN");
                })
                .ObserveOn(RxApp.MainThreadScheduler)
                .Bind(out _marks)
                .Subscribe();
            var selectedMarksPipeline = DocumentService.Current.Get(documentId)!.SelectedMarks
                .ToObservableChangeSet()
                .Transform(id =>
                {
                    var mark = Marks.FirstOrDefault(x => x.Id == id);
                    return mark is not null ? Optional.Some(mark) : Optional.None<MarkViewModel>();
                })
                .Filter(optional => optional.HasValue)
                .Transform(optional => optional.Value)
                .ObserveOn(RxApp.MainThreadScheduler)
                .Subscribe(value =>
                {
                    if (!_syncViewModel)
                    {
                        return;
                    }

                    _syncService = false;

                    SelectedMarks.Clone(value);

                    _syncService = true;
                });

            this.WhenActivated(d =>
            {
                marksPipeline.DisposeWith(d);
                selectedMarksPipeline.DisposeWith(d);
            });

            Disposables.Add(marksPipeline);
            Disposables.Add(selectedMarksPipeline);
        }
    }

    public void MoveMark(int from, int to)
    {
        var action = new MoveMarkAction("Move mark")
        {
            DocumentId = DocumentId,
            LayerId = Id,
            From = from,
            To = to
        };
        ActionService.Current?.ExecuteCommand(action);
    }
}