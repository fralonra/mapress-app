using System;
using System.Collections.ObjectModel;
using System.Reactive.Disposables.Fluent;
using System.Reactive.Linq;
using Avalonia.Controls;
using DynamicData;
using DynamicData.Binding;
using Mapress.Services;
using Mapress.Tools;
using Mapress.Views;
using ReactiveUI;
using ReactiveUI.SourceGenerators;

namespace Mapress.ViewModels;

public partial class ToolBoxViewModel : ViewModelBase
{
    private readonly ToolService _data = ToolService.Current;

    private IDisposable? _selectedMarkPipeline;

    private readonly ReadOnlyObservableCollection<ToolBase> _tools;
    public ReadOnlyObservableCollection<ToolBase> Tools => _tools;

    [Reactive] private ToolKind _mode = ToolKind.Common;

    public ToolBoxViewModel()
    {
        _data.AddTools(
        [
            new ZoomTool(),
            new SelectTool(),
            new NodeTool(),
            new BrushTool(),
            new SculptTool(),
            new BulldozerTool(),
            new BucketFillTool(),
            new PointTool(),
            new LineTool(),
            new BlockTool(),
            new LabelTool(),
        ]);

        var tools = new (string, Func<UserControl>)[]
        {
            (ZoomTool.ToolKey, () => new ZoomConfig()),
            (NodeTool.ToolKey, () => new NodeConfig()),
            (BrushTool.ToolKey, () => new BrushConfig()),
            (SculptTool.ToolKey, () => new SculptConfig()),
            (BulldozerTool.ToolKey, () => new BulldozerConfig()),
            (BucketFillTool.ToolKey, () => new BucketFillConfig()),
            (PointTool.ToolKey, () => new PointConfig()),
            (LineTool.ToolKey, () => new LineConfig()),
            (BlockTool.ToolKey, () => new BlockConfig()),
            (LabelTool.ToolKey, () => new LabelConfig()),
        };

        foreach (var (key, view) in tools)
        {
            _data.RegisterConfig(key, view);
        }

        var toolsPipeline = _data.Tools
            .ToObservableChangeSet()
            .Filter(tool => tool is ToolBase)
            .Transform(tool => (ToolBase)tool)
            .ObserveOn(RxApp.MainThreadScheduler)
            .Bind(out _tools)
            .Subscribe();

        this.WhenAnyValue(x => x.Mode)
            .Subscribe(_ =>
            {
                foreach (var tool in Tools)
                {
                    tool.IsVisible = tool.Kind.HasFlag(Mode);
                }
            });

        var toolPipeline = _data.WhenAnyValue(x => x.Tool)
            .Subscribe(value =>
            {
                if (value is not IToolWithMarkNotify notifier)
                {
                    return;
                }

                var documentId = WorkspaceService.Current.CurrentDocumentId;
                if (documentId is null)
                {
                    return;
                }

                var selectedMarks = DocumentService.Current.Get((Guid)documentId)!.SelectedMarks;
                notifier.SetMarks((Guid)documentId, [.. selectedMarks]);
            });

        var documentPipeline = WorkspaceService.Current
            .WhenAnyValue(x => x.CurrentDocumentId)
            .Subscribe(value =>
            {
                _selectedMarkPipeline?.Dispose();
                _selectedMarkPipeline = null;

                if (value is Guid documentId)
                {
                    _selectedMarkPipeline = DocumentService.Current.Get(documentId)!.SelectedMarks
                        .ToObservableChangeSet()
                        .ToCollection()
                        .Subscribe(value =>
                        {
                            var tool = ToolService.Current.Tool;
                            if (tool is IToolWithMarkNotify notifier)
                            {
                                notifier.SetMarks(documentId, [.. value]);
                            }
                        });
                }
            });
        var layerPipeline = WorkspaceService.Current
            .WhenAnyValue(x => x.CurrentLayerId)
            .Subscribe(_ => SetMode());
        this.WhenActivated(d =>
        {
            _selectedMarkPipeline?.DisposeWith(d);
            documentPipeline.DisposeWith(d);
            layerPipeline.DisposeWith(d);
            toolPipeline.DisposeWith(d);
            toolsPipeline.DisposeWith(d);
        });
    }

    private void SetMode()
    {
        if (WorkspaceService.Current.CurrentDocumentId is Guid documentId &&
            WorkspaceService.Current.CurrentLayerId is ulong layerId)
        {
            var layer = LayerService.Current.Get(documentId, layerId);
            if (layer?.IsRaster() ?? false)
            {
                Mode = ToolKind.Raster;
            }
            else if (layer?.IsVector() ?? false)
            {
                Mode = ToolKind.Vector;
            }
        }
        else
        {
            Mode = ToolKind.Common;
        }
    }

    [ReactiveCommand]
    private void ActivateTool(ToolBase tool)
    {
        if (tool.IsActivated)
        {
            return;
        }

        if (_data.Tool is ToolBase prevTool)
        {
            prevTool.IsActivated = false;
            prevTool.OnDeactivated();
        }

        tool.IsActivated = true;
        tool.OnActivated();
        _data.Tool = tool;

        CanvasService.Current.RequestRedraw();
    }
}