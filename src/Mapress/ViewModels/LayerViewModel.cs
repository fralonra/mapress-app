using System;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Linq;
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

    public Guid DocumentId { get; }
    public ulong Id { get; }

    public bool Suspended { get; private set; }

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
                ChoreographyService.MarkDirty(DocumentId);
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
                ChoreographyService.MarkDirty(DocumentId);
            });

        Resume();
    }

    public override void Dispose()
    {
        base.Dispose();

        Suspended = true;
    }

    public virtual void Resume()
    {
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

        Disposables.Add(namePipeline);
        Disposables.Add(lockedPipeline);
        Disposables.Add(opacityPipeline);
        Disposables.Add(visiblePipeline);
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

    public GlobalCmdsViewModel Cmds { get; } = GlobalCmdsViewModel.Current;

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
            var palettePipeline = data.WhenAnyValue(x => x.PaletteId)
                .Subscribe(value =>
                {
                    SelectedPalette = Palettes.FirstOrDefault(x => x.Id == value);
                });

            Disposables.Add(palettePipeline);
        }

        this.WhenAnyValue(x => x.SelectedPalette)
            .Subscribe(value =>
            {
                if (_data is RasterLayerModel data && value is not null)
                {
                    data.PaletteId = value.Id;
                    ChoreographyService.MarkDirty(DocumentId);
                }
            });
    }
}

public sealed partial class VectorLayerViewModel : LayerViewModel
{
    private bool _syncService = true;
    private bool _syncViewModel = true;

    private ReadOnlyObservableCollection<MarkViewModel> _marks;
    public ReadOnlyObservableCollection<MarkViewModel> Marks => _marks;

    public ObservableCollectionExtended<MarkViewModel> SelectedMarks { get; } = [];

    public VectorLayerViewModel(Guid documentId, ulong id) : base(documentId, id)
    {
        if (_data is VectorLayerModel data)
        {
            SelectedMarks
                .ToObservableChangeSet()
                .ToCollection()
                .Subscribe(value =>
                {
                    if (!_syncService)
                    {
                        return;
                    }

                    _syncViewModel = false;

                    DocumentService.Current.DeselectAllMarks(documentId);
                    foreach (var mark in value)
                    {
                        DocumentService.Current.SelectMark(documentId, mark.Id);
                    }
                    ChoreographyService.MarkStaleBoundingBoxes(documentId);

                    _syncViewModel = true;
                });
        }
    }

    public override void Resume()
    {
        base.Resume();

        var marksPipeline = ((VectorLayerModel)_data).Marks
            .ToObservableChangeSet()
            .Transform(markId => MarkService.Current.GetOrRegisterViewModel(DocumentId, markId))
            .ObserveOn(RxApp.MainThreadScheduler)
            .Bind(out _marks)
            .Subscribe();
        var selectedMarksPipeline = DocumentService.Current.Get(DocumentId)!.SelectedMarks
            .ToObservableChangeSet()
            .Transform(id =>
            {
                var mark = Marks.FirstOrDefault(x => x.Id == id);
                return mark is not null ? Optional.Some(mark) : Optional.None<MarkViewModel>();
            })
            .Filter(optional => optional.HasValue)
            .Transform(optional => optional.Value)
            .ToCollection()
            .Subscribe(value =>
            {
                if (!_syncViewModel)
                {
                    return;
                }

                _syncService = false;

                SelectedMarks.Clear();
                foreach (var mark in value)
                {
                    if (!Marks.Contains(mark) || SelectedMarks.Contains(mark))
                    {
                        continue;
                    }

                    SelectedMarks.Add(mark);
                }

                _syncService = true;
            });

        Disposables.Add(marksPipeline);
        Disposables.Add(selectedMarksPipeline);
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