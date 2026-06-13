using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Reactive.Linq;
using Avalonia.Controls;
using DynamicData;
using DynamicData.Binding;
using Mapress.Models;
using Mapress.Services;
using Mapress.Tools;
using Mapress.Views.ToolConfigs;
using ReactiveUI;
using ReactiveUI.SourceGenerators;

namespace Mapress.ViewModels;

public partial class ToolBoxViewModel : ViewModelBase
{
    private readonly ToolService _data = ToolService.Current;
    private readonly DocumentModel _document;

    public Guid DocumentId { get; }

    private readonly ReadOnlyObservableCollection<ToolBase> _tools;
    public ReadOnlyObservableCollection<ToolBase> Tools => _tools;

    [Reactive] private ToolKind _mode = ToolKind.Common;

    public ToolBoxViewModel(Guid documentId)
    {
        DocumentId = documentId;

        var service = DocumentService.Current;

        _document = service.Get(documentId)!;
        _document.PropertyChanged += DocumentPropChanged;

        _data.AddTools(
        [
            new ZoomTool(),
            new SelectTool(),
            new BrushTool(),
            new SculptTool(),
            new BucketFillTool()
        ]);

        var tools = new List<(string, UserControl)>
        {
            (ZoomTool.ToolKey, new ZoomConfig()),
            (BrushTool.ToolKey, new BrushConfig()),
            (SculptTool.ToolKey, new SculptConfig()),
            (BucketFillTool.ToolKey, new BucketFillConfig()),
        };

        foreach (var (key, view) in tools)
        {
            _data.RegisterConfig(key, view);
        }

        _data.Tools
            .ToObservableChangeSet()
            .Filter(tool => tool is ToolBase)
            .Transform(tool => (ToolBase)tool)
            .ObserveOn(RxApp.MainThreadScheduler)
            .Bind(out _tools)
            .Subscribe();

        this.WhenAnyValue(x => x.Mode)
            .Subscribe(_ =>
            {
                Serilog.Log.Debug("mode watcher");
                foreach (var tool in Tools)
                {
                    tool.IsVisible = tool.Kind.HasFlag(Mode);
                }
            });
    }

    private void DocumentPropChanged(object? sender, PropertyChangedEventArgs e)
    {
        switch (e.PropertyName)
        {
            case nameof(DocumentModel.Layer):
                var layerId = _document.Layer;
                Serilog.Log.Debug($"mode before changed {Mode}");
                if (layerId is Guid id)
                {
                    var layer = LayerService.Current.Get(id)!;
                    if (layer.IsRaster())
                    {
                        Mode = ToolKind.Raster;
                    }
                    else
                    {
                        Mode = ToolKind.Vector;
                    }
                    Serilog.Log.Debug($"mode after changed {Mode}");
                }
                else
                {
                    Mode = ToolKind.Common;
                }
                break;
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
        }

        tool.IsActivated = true;
        tool.OnActivated();
        _data.Tool = tool;
    }
}