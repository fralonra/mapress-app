using System;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Reactive.Disposables.Fluent;
using System.Reactive.Linq;
using DynamicData;
using DynamicData.Binding;
using Mapress.Actions;
using Mapress.Models;
using Mapress.Services;
using Mapress.Tools;
using ReactiveUI;
using ReactiveUI.SourceGenerators;

namespace Mapress.ViewModels;

public partial class NodeConfigViewModel : ToolConfigViewModelBase<NodeTool>
{
    // private readonly ObservableCollection<SymbolViewModel> _nodes;
    // public ReadOnlyObservableCollection<SymbolViewModel> Nodes { get; }

    [Reactive] private bool _hasNodeSelected;
    // [Reactive] private bool _isPairOfNodes;
    [Reactive] private bool _isSingleNode;
    [Reactive] private double _x;
    [Reactive] private double _y;

    public NodeConfigViewModel() : base(NodeTool.ToolKey)
    {
        if (_tool is null)
        {
            return;
        }

        this.WhenAnyValue(
                x => x.X,
                x => x.Y
            )
            .Throttle(TimeSpan.FromMilliseconds(16))
            .Subscribe(_ =>
            {
                if (!HasNodeSelected || _tool.HitTestedId is null)
                {
                    return;
                }

                var documentId = (Guid)WorkspaceService.Current.CurrentDocumentId!;
                var markId = (ulong)_tool.HitTestedId;

                var mark = MarkService.Current.Get(documentId, markId)!;
                if (mark is BlockMarkModel block)
                {
                    var index = _tool.NodeIndexes.First();
                    var path = block.Exterior;
                    var node = path[index];
                    path[index] = new(X, Y);
                    path = [.. path];
                }
                else if (mark is LineMarkModel line)
                {
                    var index = _tool.NodeIndexes.First();
                    var path = line.Path;
                    var node = path[index];
                    path[index] = new(X, Y);
                    path = [.. path];
                }
            });

        var indexesPipeline = _tool.NodeIndexes
            .ToObservableChangeSet()
            .ToCollection()
            .Subscribe(value =>
            {
                HasNodeSelected = value.Count > 0;
                IsSingleNode = value.Count == 1;

                if (IsSingleNode)
                {
                    var documentId = (Guid)WorkspaceService.Current.CurrentDocumentId!;
                    var markId = (ulong)_tool.HitTestedId!;

                    var mark = MarkService.Current.Get(documentId, markId)!;
                    if (mark is BlockMarkModel block)
                    {
                        var node = block.Exterior[value.First()];
                        X = node.X;
                        Y = node.Y;
                    }
                    else if (mark is LineMarkModel line)
                    {
                        var node = line.Path[value.First()];
                        X = node.X;
                        Y = node.Y;
                    }
                }
                else
                {
                    X = 0;
                    Y = 0;
                }
            });
        this.WhenActivated(d =>
        {
            indexesPipeline.DisposeWith(d);
        });
    }

    [ReactiveCommand]
    private void AddNode()
    {
        if (!HasNodeSelected)
        {
            return;
        }

        var documentId = (Guid)WorkspaceService.Current.CurrentDocumentId!;
        var markId = (ulong)_tool!.HitTestedId!;

        Backend.Point[]? path = null;

        var mark = MarkService.Current.Get(documentId, markId)!;
        if (mark is BlockMarkModel block)
        {
            path = block.Exterior;
        }
        else if (mark is LineMarkModel line)
        {
            // Always add new node after first selected node
            // Unless the selected node is the last one
            path = line.Path;
        }

        if (path is null)
        {
            return;
        }

        Trace.Assert(path.Length > 1, "Invalid line path");

        var selectedIndex = _tool.NodeIndexes.First();
        var selectedPoint = path[selectedIndex];
        var index = selectedIndex + 1;

        Avalonia.Point point;
        if (selectedIndex == path.Length - 1)
        {
            index -= 1;
            var lastPoint = path[selectedIndex - 1];
            point = new(
                (selectedPoint.X + lastPoint.X) * 0.5,
                (selectedPoint.Y + lastPoint.Y) * 0.5
            );
        }
        else
        {
            var nextPoint = path[selectedIndex + 1];
            point = new(
                (selectedPoint.X + nextPoint.X) * 0.5,
                (selectedPoint.Y + nextPoint.Y) * 0.5
            );
        }

        if (mark is BlockMarkModel)
        {
            var action = new BlockAction("Add node")
            {
                DocumentId = documentId,
                MarkId = markId
            };
            action.InsertPoint(index, point);

            ActionService.Current?.ExecuteCommand(action);
        }
        else if (mark is LineMarkModel)
        {
            var action = new LineAction("Add node")
            {
                DocumentId = documentId,
                MarkId = markId
            };
            action.InsertPoint(index, point);

            ActionService.Current?.ExecuteCommand(action);
        }

        MarkService.Current.DeselectAllNodes(documentId, markId);
        MarkService.Current.SelectNode(documentId, markId, index);
    }

    [ReactiveCommand]
    private void RemoveNode()
    {
        if (!HasNodeSelected)
        {
            return;
        }

        var documentId = (Guid)WorkspaceService.Current.CurrentDocumentId!;
        var markId = (ulong)_tool!.HitTestedId!;

        var mark = MarkService.Current.Get(documentId, markId)!;
        if (mark.IsBlock() || mark.IsLine())
        {
            var indexes = _tool.NodeIndexes.ToList();
            indexes.Sort();
            indexes.Reverse();

            if (mark is BlockMarkModel)
            {
                var action = new BlockAction("Remove node")
                {
                    DocumentId = documentId,
                    MarkId = markId
                };
                foreach (var index in indexes)
                {
                    action.RemovePoint(index);
                }

                ActionService.Current?.ExecuteCommand(action);
            }
            else if (mark is LineMarkModel)
            {
                var action = new LineAction("Remove node")
                {
                    DocumentId = documentId,
                    MarkId = markId
                };
                foreach (var index in indexes)
                {
                    action.RemovePoint(index);
                }

                ActionService.Current?.ExecuteCommand(action);
            }

            MarkService.Current.DeselectAllNodes(documentId, markId);
        }
    }
}