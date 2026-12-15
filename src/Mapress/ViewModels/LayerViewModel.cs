using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Reactive.Linq;
using Avalonia.Threading;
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
        Locked = !Locked;
    }

    [ReactiveCommand]
    private void ToggleVisible()
    {
        Visible = !Visible;
    }
}

public sealed partial class RasterLayerViewModel : LayerViewModel
{
    public GlobalCmdsViewModel Cmds { get; } = GlobalCmdsViewModel.Current;

    [Reactive] private PaletteViewModel _selectedPalette;

    public RasterLayerViewModel(Guid documentId, ulong id) : base(documentId, id)
    {
        if (_data is RasterLayerModel data)
        {
            var palettePipeline = data.WhenAnyValue(x => x.PaletteId)
                .Subscribe(value =>
                {
                    Serilog.Log.Debug($"palette id: {value}");
                    var palettes = PaletteService.Current.PaletteViewModels;
                    Serilog.Log.Debug($"palettes: {string.Join(", ", palettes)}");
                    for (var i = 0; i < palettes.Count; i++)
                    {
                        var item = palettes[i];
                        if (item.Id == value)
                        {
                            SelectedPalette = item;
                            return;
                        }
                    }

                    // throw new UnreachableException("THIS SHOULD NOT HAPPEN");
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

    public GlobalCmdsViewModel Cmds { get; } = GlobalCmdsViewModel.Current;

    [Reactive] private bool _canPaste;
    [Reactive] private bool _hasSelectedMarks;
    [Reactive] private bool _hasSingleSelectedMark;

    public VectorLayerViewModel(Guid documentId, ulong id) : base(documentId, id)
    {
        if (_data is VectorLayerModel data)
        {
            SelectedMarks
                .ToObservableChangeSet()
                .ToCollection()
                .Subscribe(value =>
                {
                    HasSelectedMarks = SelectedMarks.Count > 0;
                    HasSingleSelectedMark = SelectedMarks.Count == 1;

                    if (!_syncService)
                    {
                        return;
                    }

                    _syncViewModel = false;

                    var document = DocumentService.Current.Get(documentId)!;
                    var selectedMarks = document.SelectedMarks;
                    var markIds = selectedMarks.ToArray();
                    foreach (var markId in markIds)
                    {
                        if (value.All(x => x.Id != markId))
                        {
                            DocumentService.Current.DeselectMark(documentId, markId);
                        }
                    }

                    foreach (var mark in value)
                    {
                        if (!markIds.Contains(mark.Id))
                        {
                            DocumentService.Current.SelectMark(documentId, mark.Id);
                        }
                    }

                    if (value.Count == 0)
                    {
                        if (document.MarkToBeSelected is ulong markId)
                        {
                            _syncViewModel = true;

                            Dispatcher.UIThread.Post(() =>
                            {
                                DocumentService.Current.SelectMark(documentId, markId);
                                document.MarkToBeSelected = null;
                            });

                            _syncViewModel = false;
                        }
                    }

                    ChoreographyService.MarkStaleBoundingBoxes(documentId);

                    _syncViewModel = true;
                });
        }
    }

    public override void Resume()
    {
        base.Resume();

        var canPastePipeline = ClipboardService.Current
            .WhenAnyValue(x => x.HasItems)
            .Subscribe(value => CanPaste = value);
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

                var marks = SelectedMarks.ToArray();
                foreach (var mark in marks)
                {
                    if (value.All(x => x.Id != mark.Id))
                    {
                        SelectedMarks.Remove(mark);
                    }
                }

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

        Disposables.Add(canPastePipeline);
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

    [ReactiveCommand]
    private void MoveDown()
    {
        if (!HasSingleSelectedMark)
        {
            return;
        }

        var from = Marks.IndexOf(SelectedMarks.First());
        if (from > 0)
        {
            MoveMark(from, from - 1);
        }
    }

    [ReactiveCommand]
    private void MoveToBottom()
    {
        if (!HasSingleSelectedMark)
        {
            return;
        }

        var from = Marks.IndexOf(SelectedMarks.First());
        if (from > 0)
        {
            MoveMark(from, 0);
        }
    }

    [ReactiveCommand]
    private void MoveToTop()
    {
        if (!HasSingleSelectedMark)
        {
            return;
        }

        var from = Marks.IndexOf(SelectedMarks.First());
        if (from < Marks.Count - 1)
        {
            MoveMark(from, Marks.Count - 1);
        }
    }

    [ReactiveCommand]
    private void MoveUp()
    {
        if (!HasSingleSelectedMark)
        {
            return;
        }

        var from = Marks.IndexOf(SelectedMarks.First());
        if (from < Marks.Count - 1)
        {
            MoveMark(from, from + 1);
        }
    }
}