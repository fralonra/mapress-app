using System;
using System.Reactive.Disposables.Fluent;
using System.Reactive.Linq;
using System.Threading.Tasks;
using Mapress.Actions;
using Mapress.Models;
using Mapress.Services;
using Mapress.Views;
using ReactiveUI;
using ReactiveUI.SourceGenerators;

namespace Mapress.ViewModels;

public abstract partial class MarkViewModel : ViewModelBase
{
    public ulong Id { get; }

    [Reactive] private string _name = string.Empty;

    public MarkViewModel(MarkModel data)
    {
        Id = data.Id;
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
            ActionService.Current?.ExecuteCommand(
                new RemoveMarkAction("Remove mark")
                {
                    DocumentId = documentId,
                    Index = (ulong)LayerService.Current.GetMarkIndex(documentId, layerId, Id),
                    LayerId = layerId,
                    MarkId = Id
                });

            CanvasService.Current.RequestRedraw();
        }
    }
}

public sealed partial class BlockMarkViewModel(BlockMarkModel data) : MarkViewModel(data)
{
}

public sealed partial class LabelMarkViewModel(LabelMarkModel data) : MarkViewModel(data)
{
}

public sealed partial class LineMarkViewModel(LineMarkModel data) : MarkViewModel(data)
{
}

public sealed partial class PointMarkViewModel : MarkViewModel
{
    [Reactive] private double _x;
    [Reactive] private double _y;

    public PointMarkViewModel(PointMarkModel data) : base(data)
    {
        var position = data.Position;
        X = position.X;
        Y = position.Y;

        this.WhenAnyValue(
                x => x.X,
                x => x.Y
            )
            .Throttle(TimeSpan.Zero)
            .ObserveOn(RxApp.MainThreadScheduler)
            .Subscribe(_ => data.Position = new(X, Y));

        var positionPipeline = data
            .WhenAnyValue(x => x.Position)
            .Subscribe(value =>
            {
                if (X != value.X || Y != value.Y)
                {
                    X = value.X;
                    Y = value.Y;
                }
                else
                {
                    // Emitted by user interactions from this control
                    CanvasService.Current.RequestRedraw();
                }
            });
        this.WhenActivated(d => positionPipeline.DisposeWith(d));

        Disposables.Add(positionPipeline);
    }
}