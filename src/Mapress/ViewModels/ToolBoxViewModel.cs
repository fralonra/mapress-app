using System;
using System.Collections.ObjectModel;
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

public interface IToolBoxItem;

public sealed partial class ToolBoxSeparatorViewModel : ReactiveObject, IToolBoxItem
{
    [Reactive] private bool _isVisible;
}

public sealed class ToolBoxToolViewModel(ToolBase tool) : IToolBoxItem
{
    public ToolBase Tool { get; } = tool;
}

public partial class ToolBoxViewModel : ViewModelBase
{
    private readonly ToolService _data = ToolService.Current;

    private IDisposable? _selectedMarkPipeline;

    private readonly ObservableCollection<IToolBoxItem> _tools;
    public ReadOnlyObservableCollection<IToolBoxItem> Tools { get; }

    [Reactive] private ToolKind _mode = ToolKind.Common;

    public ToolBoxViewModel()
    {
        _tools = new(
        [
            new ToolBoxToolViewModel(new ZoomTool()),
            new ToolBoxToolViewModel(new SelectTool()),
            new ToolBoxToolViewModel(new InspectTool()),
            new ToolBoxSeparatorViewModel(),
            new ToolBoxToolViewModel(new NodeTool()),
            new ToolBoxToolViewModel(new PointTool()),
            new ToolBoxToolViewModel(new LineTool()),
            new ToolBoxToolViewModel(new BlockTool()),
            new ToolBoxToolViewModel(new LabelTool()),
            new ToolBoxSeparatorViewModel(),
            new ToolBoxToolViewModel(new BrushTool()),
            new ToolBoxToolViewModel(new SculptTool()),
            new ToolBoxToolViewModel(new BulldozerTool()),
            new ToolBoxToolViewModel(new BucketFillTool()),
        ]);
        Tools = new(_tools);

        foreach (var item in Tools)
        {
            if (item is ToolBoxToolViewModel tool)
            {
                _data.AddTool(tool.Tool);
            }
        }

        var tools = new (string, Func<UserControl>)[]
        {
            (ZoomTool.ToolKey, () => new ZoomConfig()),
            (InspectTool.ToolKey, () => new InspectConfig()),
            (NodeTool.ToolKey, () => new NodeConfig()),
            (PointTool.ToolKey, () => new PointConfig()),
            (LineTool.ToolKey, () => new LineConfig()),
            (BlockTool.ToolKey, () => new BlockConfig()),
            (LabelTool.ToolKey, () => new LabelConfig()),
            (BrushTool.ToolKey, () => new BrushConfig()),
            (SculptTool.ToolKey, () => new SculptConfig()),
            (BulldozerTool.ToolKey, () => new BulldozerConfig()),
            (BucketFillTool.ToolKey, () => new BucketFillConfig()),
        };

        foreach (var (key, view) in tools)
        {
            _data.RegisterConfig(key, view);
        }

        this.WhenAnyValue(x => x.Mode)
            .Subscribe(_ =>
            {
                ToolBoxSeparatorViewModel? lastSeparator = null;
                bool isToolsHiddenStraight = true;
                for (var i = 0; i < Tools.Count; i++)
                {
                    var item = Tools[i];
                    if (item is ToolBoxToolViewModel tool)
                    {
                        tool.Tool.IsVisible = tool.Tool.Kind.HasFlag(Mode);
                        if (isToolsHiddenStraight)
                        {
                            isToolsHiddenStraight = !tool.Tool.IsVisible;
                        }
                    }
                    else if (item is ToolBoxSeparatorViewModel separator)
                    {
                        lastSeparator?.IsVisible = !isToolsHiddenStraight;
                        lastSeparator = separator;

                        isToolsHiddenStraight = true;
                    }

                    lastSeparator?.IsVisible = !isToolsHiddenStraight;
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

        Disposables.Add(documentPipeline);
        Disposables.Add(layerPipeline);
        Disposables.Add(toolPipeline);
    }

    public override void Dispose()
    {
        base.Dispose();

        _selectedMarkPipeline?.Dispose();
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

        _data.Tool = tool;
        tool.IsActivated = true;
        tool.OnActivated();

        ChoreographyService.MarkStaleHighlightNodesCurrent();
        ChoreographyService.MarkStaleLineSegmentsCurrent();
    }
}