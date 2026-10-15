using System;
using System.Diagnostics;
using System.Linq;
using System.Reactive.Linq;
using System.Threading.Tasks;
using Mapress.Actions;
using Mapress.Algorithm;
using Mapress.Backend;
using Mapress.Models;
using Mapress.Services;
using Mapress.Views;
using ReactiveUI;
using ReactiveUI.SourceGenerators;

namespace Mapress.ViewModels;

public abstract partial class MarkViewModel : ViewModelBase
{
    protected MarkModel _data;

    public ulong Id => _data.Id;
    public bool Suspended { get; private set; }

    [Reactive] private LabelViewModel? _labelViewModel;
    [Reactive] private string _name = string.Empty;

    public MarkViewModel(MarkModel data)
    {
        _data = data;

        Name = $"Mark {Id}";

        Resume();
    }

    public override void Dispose()
    {
        base.Dispose();

        Suspended = true;

        LabelViewModel?.Dispose();
    }

    public virtual void Resume()
    {
        var labelPipeline = _data.WhenAnyValue(x => x.HasLabel)
            // .Throttle(TimeSpan.FromMicroseconds(16))
            .Subscribe(value =>
            {
                LabelViewModel?.Dispose();

                if (value)
                {
                    var documentId = (Guid)WorkspaceService.Current.CurrentDocumentId!;
                    var model = LabelService.Current.GetOrRegister(documentId, Id)!;

                    SymbolModel? symbol = null;

                    var symbol_id = _data.GetSymbolId();
                    var symbol_set_id = _data.GetSymbolSetId();
                    if (symbol_id is not null && symbol_set_id is not null)
                    {
                        if (Guid.TryParse(symbol_set_id, out Guid id))
                        {
                            var symbol_set = SymbolSetService.Current.Get(id);
                            var data = symbol_set?.GetSymbol((ulong)symbol_id);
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
                }
                else
                {
                    LabelViewModel = null;
                }
            });

        Disposables.Add(labelPipeline);
    }

    [ReactiveCommand]
    private async Task RemoveAsync()
    {
        var window = LifetimeService.Current.MainWindow!;
        var dialog = new ConfirmDialog($"Are you sure you want to delete this mark: {Name}?");

        var result = await dialog.ShowDialog<bool?>(window);
        if (result == true)
        {
            var workspace = WorkspaceService.Current;
            var documentId = (Guid)workspace.CurrentDocumentId!;
            var layerId = (ulong)workspace.CurrentLayerId!;
            var layer = LayerService.Current.Get(documentId, layerId)!;

            if (layer is not VectorLayerModel)
            {
                throw new UnreachableException("THIS SHOULD NOT HAPPEN");
            }

            ActionService.Current?.ExecuteCommand(
                new RemoveMarkAction("Remove mark")
                {
                    DocumentId = documentId,
                    MarkIds = [Id]
                });
        }
    }

    [ReactiveCommand]
    private void ToggleLabel()
    {
        var documentId = (Guid)WorkspaceService.Current.CurrentDocumentId!;

        var action = new ToggleMarkLabelAction("Toggle Labels")
        {
            DocumentId = documentId,
            MarkIds = [Id]
        };

        ActionService.Current?.ExecuteCommand(action);
    }
}

public sealed partial class BlockMarkViewModel(BlockMarkModel data) : MarkViewModel(data)
{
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
                var simplified = RamerDouglasPeucker.Simplify(new ReadOnlySpan<(double, double)>(path), SimplifyEpsilon);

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
                var simplified = RamerDouglasPeucker.Simplify(new ReadOnlySpan<(double, double)>(path), SimplifyEpsilon);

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

public sealed partial class LineMarkViewModel(LineMarkModel data) : MarkViewModel(data)
{
    [Reactive] private double _simplifyEpsilon = 1;

    [ReactiveCommand]
    private void Simplify()
    {
        if (_data is LineMarkModel model)
        {
            (double, double)[] path = [.. model.Path.Select(point => (point.X, point.Y))];
            var simplified = RamerDouglasPeucker.Simplify(new ReadOnlySpan<(double, double)>(path), SimplifyEpsilon);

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

public sealed partial class PointMarkViewModel : MarkViewModel
{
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
                var position = new Point(X, Y);
                var lastPosition = data.Position;
                if (!lastPosition.Equals(position))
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