using System;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Linq;
using System.Reactive.Linq;
using System.Threading.Tasks;
using Mapress.Actions;
using Mapress.Algorithm;
using Mapress.Backend;
using Mapress.Controls;
using Mapress.Models;
using Mapress.Services;
using ReactiveUI;
using ReactiveUI.SourceGenerators;

namespace Mapress.ViewModels;

public abstract partial class MarkViewModel : ViewModelBase
{
    private IDisposable? _namePipeline;

    protected MarkModel _data;

    public ulong Id => _data.Id;
    public bool Suspended { get; private set; }

    [Reactive] private LabelViewModel? _labelViewModel;
    [Reactive] private string _name = string.Empty;

    public MarkViewModel(MarkModel data) : base()
    {
        _data = data;

        Resume();
    }

    public override void Dispose()
    {
        base.Dispose();

        Suspended = true;

        LabelViewModel?.Dispose();
        _namePipeline?.Dispose();
    }

    public virtual void Resume()
    {
        var labelPipeline = _data.WhenAnyValue(x => x.HasLabel)
            // .Throttle(TimeSpan.FromMicroseconds(16))
            .Subscribe(value =>
            {
                LabelViewModel?.Dispose();
                _namePipeline?.Dispose();

                if (value)
                {
                    var documentId = (Guid)WorkspaceService.Current.CurrentDocumentId!;
                    var model = LabelService.Current.GetOrRegister(documentId, Id)!;

                    SymbolModel? symbol = null;
                    if (_data is SymbolicMarkModel symbolic)
                    {
                        if (Guid.TryParse(symbolic.SymbolSetId, out Guid symbolSetId))
                        {
                            var symbol_set = SymbolSetService.Current.Get(symbolSetId);
                            var data = symbol_set?.GetSymbol(symbolic.SymbolId);
                            if (data is not null)
                            {
                                if (data.IsBlock())
                                {
                                    symbol = new BlockSymbolModel(data);
                                }
                                else if (data.IsLine())
                                {
                                    symbol = new LineSymbolModel(data);
                                }
                                else if (data.IsPoint())
                                {
                                    symbol = new PointSymbolModel(data);
                                }
                                else
                                {
                                    throw new UnreachableException("THIS SHOULD NOT HAPPEN");
                                }
                            }
                        }
                    }

                    LabelViewModel = new LabelViewModel(documentId, Id, model, symbol?.GetLabelStyle());

                    _namePipeline = LabelViewModel.WhenAnyValue(x => x.Text)
                        .Subscribe(value => Name = value);
                }
                else
                {
                    LabelViewModel = null;
                    _namePipeline = null;

                    Name = $"Mark {Id}";
                }
            });

        Disposables.Add(labelPipeline);
    }

    [ReactiveCommand]
    private async Task RemoveAsync()
    {
        await GlobalCmdsViewModel.Current.DeleteMarkCommand.Execute([Id]);
    }

    [ReactiveCommand]
    private void ToggleLabel()
    {
        var documentId = (Guid)WorkspaceService.Current.CurrentDocumentId!;

        var action = new ToggleMarkLabelAction("Toggle labels")
        {
            DocumentId = documentId,
            MarkIds = [Id]
        };

        ActionService.Current?.ExecuteCommand(action);
        ChoreographyService.MarkStaleBoundingBoxes(documentId);
    }
}

public abstract partial class SymbolicMarkViewModel<T> : MarkViewModel, ISymbolChangedNotify, ISymbolSetChangedNotify
    where T : SymbolViewModel
{
    private bool _syncSymbol = true;

    protected ulong _symbolId;
    protected Guid _symbolSetId;

    protected abstract Collection<T> ValidSymbols { get; }

    [Reactive] private T _selectedSymbol;

    public SymbolicMarkViewModel(SymbolicMarkModel data) : base(data)
    {
        SymbolSetService.Current.RegisterSymbolWatcher(this);
        SymbolSetService.Current.RegisterSymbolSetWatcher(this);

        if (Guid.TryParse(data.SymbolSetId, out Guid symbolSetId))
        {
            _symbolId = data.SymbolId;
            _symbolSetId = symbolSetId;
        }
        else
        {
            throw new ApplicationException($"Failed to parse symbol set Guid from string: {symbolSetId}");
        }

        PairSymbol();

        this.WhenAnyValue(x => x.SelectedSymbol)
            .Skip(1)
            .Subscribe(value =>
            {
                // value may be set to null due to internal logic of
                // ComboBox, when SelectedItem is not inside ItemsSource,
                // thus would make the whole pipeline broken. So we skip
                // the subscribtion when value is null intentionally,
                // even if it's typed as non-nullable.
                if (!_syncSymbol || value is null)
                {
                    return;
                }

                var action = new ModifySymbolAction("Change symbol")
                {
                    DocumentId = (Guid)WorkspaceService.Current.CurrentDocumentId!,
                    MarkId = Id,
                    SymbolId = value.SymbolId,
                    SymbolSetId = value.SymbolSetId
                };
                ActionService.Current?.ExecuteCommand(action);
            });
    }

    public override void Dispose()
    {
        base.Dispose();

        SymbolSetService.Current.UnRegisterSymbolWatcher(this);
        SymbolSetService.Current.UnRegisterSymbolSetWatcher(this);
    }

    public override void Resume()
    {
        base.Resume();

        var symbolRefPipeline = ((SymbolicMarkModel)_data).WhenAnyValue(
                x => x.SymbolId,
                x => x.SymbolSetId
            )
            .Subscribe(value =>
            {
                if (Guid.TryParse(value.Item2, out Guid symbolSetId))
                {
                    _symbolId = value.Item1;
                    _symbolSetId = symbolSetId;

                    PairSymbol();
                }
                else
                {
                    throw new ApplicationException($"Failed to parse symbol set Guid from string: {symbolSetId}");
                }
            });

        Disposables.Add(symbolRefPipeline);
    }

    public void OnSymbolChanged(SymbolViewModel symbol)
    {
        if (symbol.SymbolSetId != _symbolSetId ||
            symbol.SymbolId != _symbolId ||
            symbol is not T viewModel)
        {
            return;
        }

        _syncSymbol = false;
        SelectedSymbol = viewModel;
        _syncSymbol = true;
    }

    public void OnSymbolSetRegistered(Guid id)
    {
        PairSymbol();
    }

    public void OnSymbolSetRemoved(Guid id)
    {
        PairSymbol();
    }

    private void PairSymbol()
    {
        _syncSymbol = false;

        var symbols = ValidSymbols;
        for (var i = 0; i < symbols.Count; i++)
        {
            var symbol = symbols[i];
            if (symbol.SymbolSetId == _symbolSetId && symbol.SymbolId == _symbolId)
            {
                SelectedSymbol = symbol;
                break;
            }
        }

        _syncSymbol = true;
    }
}

public sealed partial class BlockMarkViewModel(BlockMarkModel data) : SymbolicMarkViewModel<BlockSymbolViewModel>(data)
{
    protected override Collection<BlockSymbolViewModel> ValidSymbols => BlockSymbolSelect.Symbols;

    [Reactive] private double _simplifyEpsilon = 1;

    [ReactiveCommand]
    private void Simplify()
    {
        if (_data is BlockMarkModel model)
        {
            var hasChanged = false;

            var documentId = (Guid)WorkspaceService.Current.CurrentDocumentId!;
            var command = new ModifyBlockAction("Simplify block")
            {
                DocumentId = documentId,
                MarkId = Id
            };

            {
                (double, double)[] path = [.. model.Exterior.Select(point => (point.X, point.Y))];
                var simplified = RamerDouglasPeucker.Simplify(
                    new ReadOnlySpan<(double, double)>(path),
                    SimplifyEpsilon
                );

                if (simplified is not null)
                {
                    command.SetExterior([.. simplified.Select(coord => new Point(coord.Item1, coord.Item2))]);
                    hasChanged = true;
                }
            }

            for (var i = 0; i < model.Interiors.Length; i++)
            {
                var interior = model.Interiors[i];
                (double, double)[] path = [.. interior.Select(point => (point.X, point.Y))];
                var simplified = RamerDouglasPeucker.Simplify(
                    new ReadOnlySpan<(double, double)>(path),
                    SimplifyEpsilon
                );

                if (simplified is not null)
                {
                    command.SetInterior(i, [.. simplified.Select(coord => new Point(coord.Item1, coord.Item2))]);
                    hasChanged = true;
                }
            }

            if (!hasChanged)
            {
                return;
            }

            model.SelectedNodes.Clear();

            MarkService.Current.DeselectAllNodes(documentId, Id);
            ActionService.Current?.ExecuteCommand(command);
            ChoreographyService.MarkStaleHighlightNodes(documentId);
            ChoreographyService.MarkStaleLineSegments(documentId);
        }
    }
}

public sealed partial class ExternalMarkViewModel(ExternalMarkModel data) : MarkViewModel(data)
{
}

public sealed partial class LabelMarkViewModel(LabelMarkModel data) : MarkViewModel(data)
{
}

public sealed partial class LineMarkViewModel(LineMarkModel data) : SymbolicMarkViewModel<LineSymbolViewModel>(data)
{
    protected override Collection<LineSymbolViewModel> ValidSymbols => LineSymbolSelect.Symbols;

    [Reactive] private double _simplifyEpsilon = 1;

    [ReactiveCommand]
    private void Simplify()
    {
        if (_data is LineMarkModel model)
        {
            (double, double)[] path = [.. model.Path.Select(point => (point.X, point.Y))];
            var simplified = RamerDouglasPeucker.Simplify(
                new ReadOnlySpan<(double, double)>(path),
                SimplifyEpsilon
            );

            if (simplified is null)
            {
                return;
            }

            var documentId = (Guid)WorkspaceService.Current.CurrentDocumentId!;
            var command = new ModifyLineAction("Simplify line")
            {
                DocumentId = documentId,
                MarkId = Id
            };
            command.SetPath([.. simplified.Select(coord => new Point(coord.Item1, coord.Item2))]);

            model.SelectedNodes.Clear();

            MarkService.Current.DeselectAllNodes(documentId, Id);
            ActionService.Current?.ExecuteCommand(command);
            ChoreographyService.MarkStaleHighlightNodes(documentId);
            ChoreographyService.MarkStaleLineSegments(documentId);
        }
    }
}

public sealed partial class PointMarkViewModel : SymbolicMarkViewModel<PointSymbolViewModel>
{
    protected override Collection<PointSymbolViewModel> ValidSymbols => PointSymbolSelect.Symbols;

    private MoveAction? _action;
    private readonly Guid _documentId;

    [Reactive] private double _x;
    [Reactive] private double _y;

    public PointMarkViewModel(PointMarkModel data) : base(data)
    {
        _documentId = (Guid)WorkspaceService.Current.CurrentDocumentId!;

        var position = data.Position;
        X = position.X;
        Y = position.Y;

        this.WhenAnyValue(
                x => x.X,
                x => x.Y
            )
            .Throttle(TimeSpan.FromMilliseconds(16))
            .ObserveOn(RxApp.MainThreadScheduler)
            .Subscribe(_ =>
            {
                var position = new Avalonia.Point(X, Y);
                var lastPosition = data.Position;
                if (!new Avalonia.Point(lastPosition.X, lastPosition.Y).NearlyEquals(position))
                {
                    _action ??= new MoveAction("Move mark")
                    {
                        DocumentId = _documentId,
                        MarkIds = [data.Id],
                    };

                    if (_action is MoveAction action)
                    {
                        action.Translate(
                            position.X - lastPosition.X,
                            position.Y - lastPosition.Y
                        );

                        ActionService.Current?.ExecuteCommand(action);
                        ChoreographyService.MarkStaleBoundingBoxes(_documentId);
                    }
                }
            });
    }

    public override void Resume()
    {
        base.Resume();

        var positionPipeline = ((PointMarkModel)_data)
            .WhenAnyValue(x => x.Position)
            .Subscribe(value =>
            {
                if (X != value.X || Y != value.Y)
                {
                    X = value.X;
                    Y = value.Y;
                }
            });

        Disposables.Add(positionPipeline);
    }
}