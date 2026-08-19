using System;
using System.Diagnostics;
using System.Linq;
using System.Reactive.Disposables.Fluent;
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

    [Reactive] private string _name = string.Empty;

    public MarkViewModel(MarkModel data)
    {
        _data = data;

        Name = $"Mark {Id}";
    }

    [ReactiveCommand]
    private async Task RemoveAsync()
    {
        var window = LifetimeService.Current.MainWindow!;
        var dialog = new ConfirmDialog("Are you sure you want to delete this mark: " + Name + " ?");

        bool? result = await dialog.ShowDialog<bool?>(window);
        if (result == true)
        {
            var workspace = WorkspaceService.Current;
            var documentId = (Guid)workspace.CurrentDocumentId!;
            var layerId = (ulong)workspace.CurrentLayerId!;
            var layer = LayerService.Current.Get(documentId, layerId)!;

            if (layer is not VectorLayerModel model)
            {
                throw new UnreachableException("THIS SHOULD NOT HAPPEN");
            }

            ActionService.Current?.ExecuteCommand(
                new RemoveMarkAction("Remove mark")
                {
                    DocumentId = documentId,
                    Index = (ulong)model.Marks.IndexOf(Id),
                    LayerId = layerId,
                    MarkId = Id
                });
        }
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

            MarkService.Current.DeselectAllNodes(documentId, Id);
            ActionService.Current?.ExecuteCommand(command);
        }
    }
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

            var command = new ModifyLineAction("Simplify line")
            {
                DocumentId = (Guid)WorkspaceService.Current.CurrentDocumentId!,
                MarkId = Id
            };
            command.SetPath([.. simplified.Select(coord => new Point(coord.Item1, coord.Item2))]);

            ActionService.Current?.ExecuteCommand(command);
        }
    }
}

public sealed partial class PointMarkViewModel : MarkViewModel
{
    private IAction? _action;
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
                    if (_action is not MoveAction)
                    {
                        _action = new MoveAction("Move object")
                        {
                            DocumentId = _documentId,
                            MarkIds = [data.Id],
                        };
                    }

                    if (_action is MoveAction action)
                    {
                        action.Translate(
                            position.X - lastPosition.X,
                            position.Y - lastPosition.Y
                        );

                        ActionService.Current?.ExecuteCommand(action);
                    }
                }
            });

        var positionPipeline = data
            .WhenAnyValue(x => x.Position)
            .Subscribe(value =>
            {
                if (X != value.X || Y != value.Y)
                {
                    X = value.X;
                    Y = value.Y;
                }
            });
        this.WhenActivated(d => positionPipeline.DisposeWith(d));

        Disposables.Add(positionPipeline);
    }
}