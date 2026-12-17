using System;
using System.Collections.Generic;
using System.Linq;
using System.Reactive.Linq;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Input;
using Mapress.Common;
using Mapress.Models;
using Mapress.Services;
using Mapress.Tools;
using ReactiveUI;
using ReactiveUI.SourceGenerators;

namespace Mapress.ViewModels;

public partial class DocumentCanvasViewModel : ViewModelBase, IPaletteChangedNotify, ISymbolSetChangedNotify
{
    private readonly BackendService _backend;
    private readonly CanvasModel _canvas = new();
    private readonly DocumentModel _data;

    private IDisposable? _brushPipeline;

    private Rect[]? _boundingBoxes;
    private Point[]? _highlightNodes;
    private Point[][]? _lineSegments;

    private bool _syncModel = true;
    private bool _syncUI = false;

    private bool _backendLocked = false;
    private bool _needRedraw = false;
    private bool _needRelayout = false;
    private bool _needUpdateBoundingBoxes = false;
    private bool _needUpdateHighlightNodes = false;
    private bool _needUpdateLineSegments = false;

    public Guid Id { get; }

    public Rect RenderBounds { get; private set; }

    [Reactive] private bool _redrawFlag;

    [Reactive] private Size _canvasSize;
    [Reactive] private Rect _viewport;

    [Reactive] private double _scrollBarHMaximum;
    [Reactive] private double _scrollBarHOffset;
    [Reactive] private double _scrollBarHViewport;
    [Reactive] private double _scrollBarVMaximum;
    [Reactive] private double _scrollBarVOffset;
    [Reactive] private double _scrollBarVViewport;

    [Reactive] private Cursor _cursor;
    [Reactive] private Rect _paper;
    [Reactive] private double _scale = 1;
    [Reactive] private Vector _translate;

    [Reactive] private double _brushSize;
    [Reactive] private bool _brushNeedsRendered;
    [Reactive] private bool _brushVisible = true;
    [Reactive] private double _gridSpacing = SettingService.Current.Settings.GridSpacing;
    [Reactive] private bool _gridVisible;
    [Reactive] private double _nodeHandleSize = SettingService.Current.Settings.NodeHandleSize;

    public DocumentCanvasViewModel(Guid id)
    {
        PaletteService.Current.RegisterPaletteWatcher(this);
        SymbolSetService.Current.RegisterSymbolSetWatcher(this);

        Id = id;

        _data = DocumentService.Current.Get(id)!;
        SetPaper(_data.Width, _data.Height);

        _backend = new BackendService(0, 0);

        // TODO: dynamically add/remove palette
        foreach (var (_, palette) in PaletteService.Current.List())
        {
            _backend.AddPalette(palette);
        }
        foreach (var (_, symbolSet) in SymbolSetService.Current.List())
        {
            _backend.AddSymbolSet(symbolSet);
        }

        Cursor = _canvas.Cursor;

        this.WhenAnyValue(x => x.ScrollBarHOffset)
            .Subscribe(value =>
            {
                if (!_syncUI)
                {
                    return;
                }

                _syncModel = false;

                var viewportCenterPortion = value + ScrollBarHViewport * 0.5;
                var viewportCenter = viewportCenterPortion / (ScrollBarHMaximum + ScrollBarHViewport);
                TranslateX((0.5 - viewportCenter) * CanvasSize.Width - Translate.X);

                _syncModel = true;
            });
        this.WhenAnyValue(x => x.ScrollBarVOffset)
            .Subscribe(value =>
            {
                if (!_syncUI)
                {
                    return;
                }

                _syncModel = false;

                var viewportCenterPortion = value + ScrollBarVViewport * 0.5;
                var viewportCenter = viewportCenterPortion / (ScrollBarVMaximum + ScrollBarVViewport);
                TranslateY((0.5 - viewportCenter) * CanvasSize.Height - Translate.Y);

                _syncModel = true;
            });
        this.WhenAnyValue(x => x.Cursor)
            .Subscribe(value => _canvas.Cursor = value);
        this.WhenAnyValue(x => x.Paper)
            .Subscribe(value => _canvas.Paper = value);
        this.WhenAnyValue(x => x.Scale)
            .Subscribe(value => _canvas.Scale = value);
        this.WhenAnyValue(x => x.Translate)
            .Subscribe(value => _canvas.Translate = value);
        this.WhenAnyValue(x => x.Viewport)
            .Subscribe(value => _canvas.Viewport = value);
        this.WhenAnyValue(
                x => x.Viewport,
                x => x.Paper,
                x => x.Scale,
                x => x.Translate
            )
            .Subscribe(_ =>
            {
                _needRelayout = true;

                AdjustCanvas();
                CalcScrollBarProps();
            });
        this.WhenAnyValue(
                x => x.Viewport,
                x => x.Paper,
                x => x.Scale,
                x => x.Translate,
                x => x.BrushSize,
                x => x.BrushNeedsRendered,
                x => x.GridVisible
            )
            .Subscribe(_ => RequestRedraw());
        this.WhenAnyValue(x => x.BrushVisible)
            .Subscribe(_ =>
            {
                SetBrush();
                SetCursor();
            });

        _canvas.WhenAnyValue(x => x.Cursor)
            .Subscribe(value => Cursor = value);
        _canvas.WhenAnyValue(x => x.Paper)
            .Subscribe(value => Paper = value);
        _canvas.WhenAnyValue(x => x.Scale)
            .Subscribe(value =>
            {
                _backend.Scale(value);
                Scale = value;

                SharedInfoService.Current.CanvasScale = value;
            });
        _canvas.WhenAnyValue(x => x.Translate)
            .Subscribe(value =>
            {
                _backend.Translate(value.X, value.Y);
                Translate = value;
            });
        _canvas.WhenAnyValue(x => x.Viewport)
            .Subscribe(value =>
            {
                _backend.Resize((ushort)value.Width, (ushort)value.Height);
                Viewport = value;
            });

        var cursorPipeline = CanvasService.Current
            .WhenAnyValue(x => x.CursorFlag)
            .Subscribe(_ => SetCursor());
        var layerPipeline = _data
            .WhenAnyValue(x => x.Layer)
            .Subscribe(_ => SetCursor());
        var sizePipeline = _data
            .WhenAnyValue(x => x.Size)
            .Subscribe(value => SetPaper(value.Item1, value.Item2));
        var toolPipeline = ToolService.Current
           .WhenAnyValue(x => x.Tool)
           .Subscribe(_ =>
           {
               SetBrush();
               SetCursor();
           });

        Disposables.Add(cursorPipeline);
        Disposables.Add(layerPipeline);
        Disposables.Add(sizePipeline);
        Disposables.Add(toolPipeline);
    }

    public override void Dispose()
    {
        base.Dispose();

        _brushPipeline?.Dispose();

        PaletteService.Current.UnRegisterPaletteWatcher(this);
        SymbolSetService.Current.UnRegisterSymbolSetWatcher(this);
    }

    public void ExportrDocument(string path)
    {
        _backend.SetPivot(0, 0);
        _backend.Scale(1);
        _backend.Translate(0, 0);

        _backend.Render();

        var viewport = new Backend.Rect(
            0, 0,
            _data.Width,
            _data.Height
        );

        _backend.TryExportrDocument(Id, viewport, path);

        _backend.Scale(Scale);
        _backend.Translate(Translate.X, Translate.Y);
    }

    public Rect[]? GetBoundingBoxes()
    {
        if (!_needUpdateBoundingBoxes)
        {
            return _boundingBoxes;
        }

        if (_data.SelectedMarks.Count == 0)
        {
            _boundingBoxes = null;
        }
        else
        {
            var bboxes = _data.SelectedMarks
                .Select(value =>
                {
                    var bounds = _backend.GetBoundingBox(value);
                    return new Rect(
                        bounds.X,
                        bounds.Y,
                        bounds.Width,
                        bounds.Height
                    );
                });
            _boundingBoxes = [.. bboxes];
        }

        _needUpdateBoundingBoxes = false;
        return _boundingBoxes;
    }

    public Point[]? GetHighlightNodes()
    {
        if (!_needUpdateHighlightNodes)
        {
            return _highlightNodes;
        }

        List<Point> nodes = [];

        foreach (var markId in _data.SelectedMarks)
        {
            var mark = MarkService.Current.Get(Id, markId)!;
            if (mark is BlockMarkModel block)
            {
                foreach (var index in block.SelectedNodes)
                {
                    var point = block.TryGetNode(index)!;
                    nodes.Add(new(point.X, point.Y));
                }

                if (block.HighlightNode is int nodeIndex && !block.SelectedNodes.Contains(nodeIndex))
                {
                    var point = block.TryGetNode(nodeIndex)!;
                    nodes.Add(new(point.X, point.Y));
                }
            }
            else if (mark is LineMarkModel line)
            {
                foreach (var index in line.SelectedNodes)
                {
                    var point = line.Path[index];
                    nodes.Add(new(point.X, point.Y));
                }

                if (line.HighlightNode is int nodeIndex && !line.SelectedNodes.Contains(nodeIndex))
                {
                    var point = line.Path[nodeIndex];
                    nodes.Add(new(point.X, point.Y));
                }
            }
        }

        nodes.AddRange(CanvasService.Current.HighlightNodes);

        _highlightNodes = nodes.Count != 0 ? [.. nodes] : null;

        _needUpdateHighlightNodes = false;
        return _highlightNodes;
    }

    public Point[][]? GetLineSegments()
    {
        if (!_needUpdateLineSegments)
        {
            return _lineSegments;
        }

        if (_data.SelectedMarks.Count == 0 ||
            ToolService.Current.Tool is null ||
            !ToolService.Current.Tool.DisplayLineSegments)
        {
            _lineSegments = null;
        }
        else
        {
            List<Point[]> segments = [];

            var marks = _data.SelectedMarks
                .Select(value => MarkService.Current.Get(Id, value))
                .Where(x => x is BlockMarkModel || x is LineMarkModel);
            foreach (var mark in marks)
            {
                if (mark is BlockMarkModel block)
                {
                    var interiors = block.Interiors
                        .Select(value => value.Select(value => new Point(value.X, value.Y)));
                    foreach (var interior in interiors)
                    {
                        segments.Add([.. interior]);
                    }

                    segments.Add([.. block.Exterior.Select(value => new Point(value.X, value.Y))]);
                }
                else if (mark is LineMarkModel line)
                {
                    segments.Add([.. line.Path.Select(value => new Point(value.X, value.Y))]);
                }
            }

            _lineSegments = [.. segments];
        }

        _needUpdateLineSegments = false;
        return _lineSegments;
    }

    public void HandleKeyDown(Key key, KeyModifiers modifiers)
    {
        if (ToolService.Current.Tool is ToolBase tool && tool.IsVisible)
        {
            tool.OnKeyDown(key, modifiers, BatchToolData(tool));
        }
    }

    public void HandleKeyUp(Key key, KeyModifiers modifiers)
    {
        if (ToolService.Current.Tool is ToolBase tool && tool.IsVisible)
        {
            tool.OnKeyUp(key, modifiers, BatchToolData(tool));
        }
    }

    public void HandlePaperPointerDown(PaperPointerEventArgs e)
    {
        if (ToolService.Current.Tool is ToolBase tool && tool.IsVisible)
        {
            tool.OnPointerDown(e, BatchToolData(tool));
        }
    }

    public void HandlePaperPointerMove(PaperPointerEventArgs e)
    {
        if (_canvas.IsPointInsidePaper(e.Position))
        {
            SharedInfoService.Current.CanvasPointerPosition = e.Position;
        }
        else
        {
            SharedInfoService.Current.CanvasPointerPosition = null;
        }

        if (BrushVisible && BrushSize > 0)
        {
            RequestRedraw();
        }

        if (ToolService.Current.Tool is ToolBase tool && tool.IsVisible)
        {
            tool.OnMotion(e, BatchToolData(tool));
        }
    }

    public void HandlePaperPointerUp(PaperPointerEventArgs e)
    {
        if (ToolService.Current.Tool is ToolBase tool && tool.IsVisible)
        {
            tool.OnPointerUp(e, BatchToolData(tool));
        }
    }

    public void HandlePointerEntered(Point position)
    {
        if (ToolService.Current.Tool is ToolBase tool && tool.IsVisible)
        {
            tool.OnPointerEnter(position, BatchToolData(tool));
        }
    }

    public ulong? HitTest(Point position, double tolerance)
    {
        return _backend.HitTest(position.X, position.Y, tolerance)?.Mark;
    }

    public ulong[] HitTestMany(Rect rect)
    {
        return HitTestMany(rect.Left, rect.Top, rect.Right, rect.Bottom);
    }

    public ulong[] HitTestMany(double x1, double y1, double x2, double y2)
    {
        return [.. _backend.HitTestMany(x1, y1, x2, y2).Select(res => res.Mark)];
    }

    public void MarkDirty()
    {
        _needRedraw = true;
    }

    public void MarkStaleBoundingBoxes()
    {
        _needUpdateBoundingBoxes = true;
    }

    public void MarkStaleHighlightNodes()
    {
        _needUpdateHighlightNodes = true;
    }

    public void MarkStaleLineSegments()
    {
        _needUpdateLineSegments = true;
    }

    public void OnPaletteRegistered(Guid id)
    {
        _backend.AddPalette(PaletteService.Current.Get(id)!);
    }

    public void OnPaletteRemoved(Guid id)
    {
    }

    public void OnSymbolSetRegistered(Guid id)
    {
        _backend.AddSymbolSet(SymbolSetService.Current.Get(id)!);
    }

    public void OnSymbolSetRemoved(Guid id)
    {
    }

    public async Task<Backend.VecRaw?> RenderDocument()
    {
        if ((!_needRedraw && !_needRelayout) || _backendLocked)
        {
            return null;
        }

        _backendLocked = true;
        var data = await Task.Run(() =>
        {
            if (_needRelayout)
            {
                var paper = Paper * Scale;
                var pivotX = (Viewport.Width - paper.Width) * 0.5;
                var pivotY = (Viewport.Height - paper.Height) * 0.5;
                _backend.SetPivot(pivotX, pivotY);

                _needRelayout = false;
            }

            if (_needRedraw)
            {
                _backend.LayoutDocument(Id);
                _needRedraw = false;
            }

            _backend.Render();

            var viewport = new Backend.Rect(
                0, 0,
                Viewport.Width,
                Viewport.Height
            );
            RenderBounds = Viewport;

            return _backend.Data(viewport);
        });
        _backendLocked = false;

        if (_needRedraw || _needRelayout)
        {
            RequestRedraw();
        }

        return data;
    }

    public void RequestRedraw()
    {
        RedrawFlag = !RedrawFlag;
    }

    public void SetViewport(Rect bounds)
    {
        Viewport = bounds.Translate(new Vector(-bounds.Width * 0.5, -bounds.Height * 0.5));
    }

    public void ToggleBrushVisibility()
    {
        BrushVisible = !BrushVisible;
    }

    public void ToggleGridVisibility()
    {
        GridVisible = !GridVisible;
    }

    public void TranslateCanvas(double x, double y)
    {
        if (Paper.Width * Scale < Viewport.Width)
        {
            x = -Translate.X;
        }
        if (Paper.Height * Scale < Viewport.Height)
        {
            y = -Translate.Y;
        }

        CanvasService.Translate(_canvas, new Vector(x, y));
    }

    public void TranslateTo(double x, double y)
    {
        CanvasService.Translate(
            _canvas,
            new Vector(
                Paper.Width * 0.5 - x - Translate.X,
                Paper.Height * 0.5 - y - Translate.Y
            )
        );
    }

    public void TranslateToCenter()
    {
        TranslateTo(Paper.Width * 0.5, Paper.Height * 0.5);
    }

    public void TranslateX(double x)
    {
        TranslateCanvas(x, 0);
    }

    public void TranslateY(double y)
    {
        TranslateCanvas(0, y);
    }

    public void Zoom(double delta)
    {
        CanvasService.Zoom(_canvas, delta);
    }

    public void ZoomTo(double scale)
    {
        CanvasService.ZoomTo(_canvas, scale);
    }

    private void AdjustCanvas()
    {
        var bounds = Viewport.Union(CanvasService.ProcessedPaper(_canvas));
        CanvasSize = new(bounds.Width, bounds.Height);
    }

    private ToolData BatchToolData(ToolBase tool)
    {
        var data = new ToolData();

        if (tool.DataFlags.HasFlag(RequestedData.Canvas))
        {
            data.Canvas = _canvas;
        }

        BatchLayerData(tool, data, Id, _data);

        return data;

        static void BatchLayerData(ToolBase tool, ToolData data, Guid id, DocumentModel document)
        {
            var requestRaster = (tool.DataFlags & RequestedData.Raster) != RequestedData.None;
            var requestVector = (tool.DataFlags & RequestedData.Vector) != RequestedData.None;
            if (!requestRaster && !requestVector)
            {
                return;
            }

            var layerId = document.Layer;
            if (layerId is null)
            {
                return;
            }

            var layer = LayerService.Current.Get(id, (ulong)layerId)!;
            if (requestRaster && layer.IsRaster())
            {
                if (layer.Locked && !tool.DataFlags.HasFlag(RequestedData.RasterR))
                {
                    return;
                }

                if (layer is RasterLayerModel model)
                {
                    data.Raster = model;
                }
            }
            else if (requestVector && layer.IsVector())
            {
                if (layer.Locked && !tool.DataFlags.HasFlag(RequestedData.VectorR))
                {
                    return;
                }

                if (layer is VectorLayerModel model)
                {
                    data.Vector = model;
                }
            }
        }
    }

    private void CalcScrollBarProps()
    {
        if (!_syncModel)
        {
            return;
        }

        _syncUI = false;

        var widthExceed = CanvasSize.Width - Viewport.Width;
        if (widthExceed > 0)
        {
            ScrollBarHMaximum = Math.Max(0, widthExceed) /
                Math.Min(SettingService.Current.Settings.TranslateStep, widthExceed);

            ScrollBarHViewport = ScrollBarHMaximum * Viewport.Width / widthExceed;

            ScrollBarHOffset = (0.5 - Translate.X / CanvasSize.Width) *
                (ScrollBarHMaximum + ScrollBarHViewport) - 0.5 * ScrollBarHViewport;
        }
        else
        {
            ScrollBarHMaximum = 0;
        }

        var heightExceed = CanvasSize.Height - Viewport.Height;
        if (heightExceed > 0)
        {
            ScrollBarVMaximum = Math.Max(0, heightExceed) /
                Math.Min(SettingService.Current.Settings.TranslateStep, heightExceed);

            ScrollBarVViewport = ScrollBarVMaximum * Viewport.Height / heightExceed;

            ScrollBarVOffset = (0.5 - Translate.Y / CanvasSize.Height) *
                (ScrollBarVMaximum + ScrollBarVViewport) - 0.5 * ScrollBarVViewport;
        }
        else
        {
            ScrollBarVMaximum = 0;
        }

        _syncUI = true;
    }

    private void SetBrush()
    {
        _brushPipeline?.Dispose();
        _brushPipeline = null;

        if (ToolService.Current.Tool is not BrushToolBaseWithoutGeneric tool)
        {
            BrushNeedsRendered = false;
            return;
        }

        tool.SetReticle(!BrushVisible);
        if (!BrushVisible)
        {
            BrushNeedsRendered = false;
            return;
        }

        BrushNeedsRendered = true;
        BrushSize = tool.Size;

        _brushPipeline = tool.WhenAnyValue(x => x.Size)
            .Subscribe(value => BrushSize = value);
    }

    private void SetCursor()
    {
        var layerId = _data.Layer;
        if (layerId is null)
        {
            Cursor = Cursor.Default;
            return;
        }

        var layer = LayerService.Current.Get(Id, (ulong)layerId)!;
        if (layer.Locked)
        {
            Cursor = new Cursor(StandardCursorType.No);
            return;
        }

        if (ToolService.Current.Tool is ToolBase tool)
        {
            if ((tool.Kind.HasFlag(ToolKind.Raster) && layer.IsRaster()) ||
                (tool.Kind.HasFlag(ToolKind.Vector) && layer.IsVector()))
            {
                Cursor = CursorService.Current.GetOrCreate(
                   tool.CursorKey, tool.Cursor, tool.CursorSize, tool.CursorNeedReticle, tool.CursorOffset
               );
            }
            else
            {
                Cursor = new Cursor(StandardCursorType.No);
            }
        }
        else
        {
            Cursor = Cursor.Default;
        }
    }

    private void SetPaper(ushort width, ushort height)
    {
        Paper = new Rect(-width * 0.5, -height * 0.5, width, height);
    }
}