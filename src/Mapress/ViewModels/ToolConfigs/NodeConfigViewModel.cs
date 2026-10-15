using System;
using System.Diagnostics;
using System.Linq;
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
    private readonly IObservable<bool> _hasSingleInteriorSelected;

    private bool _syncTool = true;

    private double _lastX;
    private double _lastY;

    private IAction? _action;

    private IDisposable? _nodePositionPipeline;

    [Reactive] private bool _hasNodeSelected;
    [Reactive] private bool _isSingleNode;
    [Reactive] private ulong? _selectedInteriorIndex;
    [Reactive] private int? _selectedSingleNodeIndex;
    [Reactive] private double _x;
    [Reactive] private double _y;

    public NodeConfigViewModel() : base(NodeTool.ToolKey)
    {
        if (_tool is null)
        {
            return;
        }

        _hasSingleInteriorSelected = this.WhenAnyValue(x => x.SelectedInteriorIndex, (ulong? value) => value is not null);

        this.WhenAnyValue(
                x => x.X,
                x => x.Y
            )
            // .Skip(1)
            // .Throttle(TimeSpan.FromMilliseconds(16))
            .Subscribe(_ =>
            {
                if (!_syncTool ||
                    !IsSingleNode ||
                    _tool.HitTestedId is null ||
                    (_lastX == X && _lastY == Y)
                )
                {
                    return;
                }

                var documentId = (Guid)WorkspaceService.Current.CurrentDocumentId!;
                var markId = (ulong)_tool.HitTestedId;

                _action ??= new MoveNodeAction("Move node")
                {
                    DocumentId = documentId,
                    MarkId = markId,
                    NodeIndexes = [_tool.NodeIndexes.First()]
                };

                if (_action is MoveNodeAction action)
                {
                    action.Translate(X - _lastX, Y - _lastY);
                }

                ActionService.Current?.ExecuteCommand(_action);
                ChoreographyService.MarkStaleBoundingBoxesCurrent();
                ChoreographyService.MarkStaleLineSegmentsCurrent();
                ChoreographyService.MarkStaleHighlightNodesCurrent();

                _lastX = X;
                _lastY = Y;
            });
        this.WhenAnyValue(x => x.SelectedSingleNodeIndex)
            .Subscribe(value =>
            {
                _nodePositionPipeline?.Dispose();
                _nodePositionPipeline = null;

                if (value is int index && _tool.HitTestedId is ulong markId && IsSingleNode)
                {
                    var documentId = (Guid)WorkspaceService.Current.CurrentDocumentId!;
                    var mark = MarkService.Current.Get(documentId, markId)!;
                    if (mark is BlockMarkModel block)
                    {
                        _nodePositionPipeline = block
                            .WhenAnyValue(
                                x => x.Exterior,
                                x => x.Interiors
                            )
                            .Subscribe(_ =>
                            {
                                var node = block.TryGetNode(index)!;
                                _syncTool = false;

                                _lastX = X;
                                _lastY = Y;
                                X = node.X;
                                Y = node.Y;

                                _syncTool = true;
                            });
                    }
                    else if (mark is LineMarkModel line)
                    {
                        _nodePositionPipeline = line
                            .WhenAnyValue(x => x.Path)
                            .Subscribe(value =>
                            {
                                _syncTool = false;

                                _lastX = X;
                                _lastY = Y;
                                X = value[index].X;
                                Y = value[index].Y;

                                _syncTool = true;
                            });
                    }
                }
            });

        var indexesPipeline = _tool.NodeIndexes
            .ToObservableChangeSet()
            .ToCollection()
            .Subscribe(value =>
            {
                _syncTool = false;

                HasNodeSelected = value.Count > 0;
                IsSingleNode = value.Count == 1;
                SelectedSingleNodeIndex = null;

                if (_tool.HitTestedId is ulong markId)
                {
                    var documentId = (Guid)WorkspaceService.Current.CurrentDocumentId!;
                    var mark = MarkService.Current.Get(documentId, markId)!;

                    if (IsSingleNode)
                    {
                        if (mark is BlockMarkModel block)
                        {
                            SelectedSingleNodeIndex = value.First();
                            var node = block.TryGetNode((int)SelectedSingleNodeIndex!)!;
                            X = node.X;
                            Y = node.Y;
                        }
                        else if (mark is LineMarkModel line)
                        {
                            SelectedSingleNodeIndex = value.First();
                            var node = line.Path[(int)SelectedSingleNodeIndex!];
                            X = node.X;
                            Y = node.Y;
                        }
                    }
                    else
                    {
                        X = 0;
                        Y = 0;
                    }

                    if (mark is BlockMarkModel model)
                    {
                        for (var i = 0; i < value.Count; i++)
                        {
                            var idx = model.GetIndexOfInterior(value.ElementAt(i));
                            if (idx is null)
                            {
                                SelectedInteriorIndex = null;
                                break;
                            }
                            else
                            {
                                var newInterior = (ulong)idx.Value.Item1;
                                if (SelectedInteriorIndex is null)
                                {
                                    SelectedInteriorIndex = newInterior;
                                }
                                else if (SelectedInteriorIndex != newInterior)
                                {
                                    SelectedInteriorIndex = null;
                                    break;
                                }
                            }
                        }
                    }
                    else
                    {
                        SelectedInteriorIndex = null;
                    }
                }
                else
                {
                    SelectedInteriorIndex = null;
                    X = 0;
                    Y = 0;
                }

                _lastX = X;
                _lastY = Y;
                _action = null;

                _syncTool = true;
            });

        Disposables.Add(indexesPipeline);
    }

    public override void Dispose()
    {
        base.Dispose();

        _nodePositionPipeline?.Dispose();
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
        var selectedIndex = _tool.NodeIndexes.First();
        ulong? interiorIndex = null;

        Backend.Point[]? path = null;

        var mark = MarkService.Current.Get(documentId, markId)!;
        if (mark is BlockMarkModel block)
        {
            var idx = block.GetIndexOfInterior(selectedIndex);
            if (idx is null)
            {
                path = block.Exterior;
            }
            else
            {
                interiorIndex = (ulong)idx.Value.Item1;
                selectedIndex = idx.Value.Item2;
                path = block.TryGetInterior((ulong)interiorIndex);
            }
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

        var selectedPoint = path[selectedIndex];
        var insertIndex = selectedIndex + 1;

        Avalonia.Point point;
        if (selectedIndex == path.Length - 1)
        {
            insertIndex -= 1;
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
            _action = new BlockAction("Add node")
            {
                DocumentId = documentId,
                MarkId = markId
            };
            if (_action is BlockAction action)
            {
                if (interiorIndex is ulong idx)
                {
                    action.InsertInteriorPoint(idx, insertIndex, point);
                }
                else
                {
                    action.InsertPoint(insertIndex, point);
                }
            }

            ActionService.Current?.ExecuteCommand(_action);
        }
        else if (mark is LineMarkModel)
        {
            _action = new LineAction("Add node")
            {
                DocumentId = documentId,
                MarkId = markId
            };
            if (_action is LineAction action)
            {
                action.InsertPoint(insertIndex, point);
            }

            ActionService.Current?.ExecuteCommand(_action);
        }

        MarkService.Current.DeselectAllNodes(documentId, markId);
        MarkService.Current.SelectNode(documentId, markId, _tool.NodeIndexes.First() + 1);
    }

    [ReactiveCommand(CanExecute = nameof(_hasSingleInteriorSelected))]
    private void RemoveInterior()
    {
        var documentId = (Guid)WorkspaceService.Current.CurrentDocumentId!;
        var markId = (ulong)_tool!.HitTestedId!;
        _action = new RemoveBlockInteriorAction("Remove interior ring")
        {
            DocumentId = documentId,
            Index = (ulong)SelectedInteriorIndex!,
            MarkId = markId
        };

        ActionService.Current?.ExecuteCommand(_action);

        SelectedInteriorIndex = null;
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
        if (mark is BlockMarkModel || mark is LineMarkModel)
        {
            var indexes = _tool.NodeIndexes.ToList();
            indexes.Sort();
            indexes.Reverse();

            if (mark is BlockMarkModel block)
            {
                _action = new BlockAction("Remove node")
                {
                    DocumentId = documentId,
                    MarkId = markId
                };

                if (_action is BlockAction action)
                {
                    foreach (var index in indexes)
                    {
                        var idx = block.GetIndexOfInterior(index);
                        if (idx is null)
                        {
                            action.RemovePoint(index);
                        }
                        else
                        {
                            action.RemoveInteriorPoint((ulong)idx.Value.Item1, idx.Value.Item2);
                        }
                    }
                }

                ActionService.Current?.ExecuteCommand(_action);
            }
            else if (mark is LineMarkModel)
            {
                _action = new LineAction("Remove node")
                {
                    DocumentId = documentId,
                    MarkId = markId
                };
                if (_action is LineAction action)
                {
                    foreach (var index in indexes)
                    {
                        action.RemovePoint(index);
                    }
                }

                ActionService.Current?.ExecuteCommand(_action);
            }

            MarkService.Current.DeselectAllNodes(documentId, markId);
        }
    }
}
