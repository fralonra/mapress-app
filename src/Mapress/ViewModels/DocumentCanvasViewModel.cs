using System;
using System.Linq;
using System.Reactive.Disposables.Fluent;
using System.Reactive.Linq;
using Avalonia;
using Avalonia.Input;
using DynamicData;
using DynamicData.Binding;
using Mapress.Models;
using Mapress.Services;
using Mapress.Tools;
using ReactiveUI;
using ReactiveUI.SourceGenerators;

namespace Mapress.ViewModels;

public partial class DocumentCanvasViewModel : ViewModelBase
{
    private readonly BackendService _backend;
    private readonly CanvasModel _canvas = new();
    private readonly DocumentModel _data;

    public ulong[]? _selectedMarks;

    public Guid Id { get; }

    [Reactive] private bool _queueRedraw;

    [Reactive] private Rect _drawingBounds;
    [Reactive] private Rect _viewport;

    [Reactive] private Size _canvasSize;
    [Reactive] private Cursor _cursor;
    [Reactive] private Rect _paper;
    [Reactive] private double _scale = 1;
    [Reactive] private Vector _translate;

    public DocumentCanvasViewModel(Guid id)
    {
        Id = id;

        _data = DocumentService.Current.Get(id)!;
        SetPaper(_data.Width, _data.Height);

        _backend = new BackendService(_data.Width, _data.Height);

        // TODO: dynamically add/remove palette
        foreach (var (_, palette) in PaletteService.Current.List())
        {
            _backend.AddPalette(palette);
        }
        // TODO: dynamically add/remove symbol set
        foreach (var (_, symbolSet) in SymbolSetService.Current.List())
        {
            _backend.AddSymbolSet(symbolSet);
        }

        Cursor = _canvas.Cursor;

        this.WhenAnyValue(x => x.Cursor)
            .Subscribe(value => _canvas.Cursor = value);
        this.WhenAnyValue(x => x.Paper)
            .Subscribe(value => _canvas.Paper = value);
        this.WhenAnyValue(x => x.Scale)
            .Subscribe(value => _canvas.Scale = value);
        this.WhenAnyValue(x => x.Translate)
            .Subscribe(value => _canvas.Translate = value);
        this.WhenAnyValue(
                x => x.Viewport,
                x => x.Paper,
                x => x.Scale,
                x => x.Translate
            )
            .Subscribe(_ => AdjustCanvas());
        this.WhenAnyValue(
                x => x.Viewport,
                x => x.Paper,
                x => x.Scale,
                x => x.Translate
            )
            .Subscribe(_ => CalcDrawingBounds());
        this.WhenAnyValue(
                x => x.CanvasSize,
                x => x.DrawingBounds,
                x => x.Translate
            )
            .Sample(TimeSpan.FromMilliseconds(16))
            .ObserveOn(RxApp.MainThreadScheduler)
            .Subscribe(_ => QueueRedraw = true);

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
            .Subscribe(value => Viewport = value);

        var cursorPipeline = CanvasService.Current
            .WhenAnyValue(x => x.CursorFlag)
            .Subscribe(_ => SetCursor());
        var layerPipeline = _data
            .WhenAnyValue(x => x.Layer)
            .Subscribe(_ => SetCursor());
        var selectedMarksPipeline = DocumentService.Current.GetSelectedMarks(id)
            .ToObservableChangeSet()
            .ToCollection()
            .Subscribe(value =>
            {
                _selectedMarks = [.. value];
            });
        var toolPipeline = ToolService.Current
           .WhenAnyValue(x => x.Tool)
           .Subscribe(_ => SetCursor());
        this.WhenActivated(d =>
        {
            cursorPipeline.DisposeWith(d);
            layerPipeline.DisposeWith(d);
            selectedMarksPipeline.DisposeWith(d);
            toolPipeline.DisposeWith(d);
        });
    }

    public Rect[]? GetBoundingBoxes()
    {
        if (_selectedMarks is null)
        {
            return null;
        }

        var bboxes = _selectedMarks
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
        return [.. bboxes];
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

    public bool HandlePaperPointerDown(Point position)
    {
        if (ToolService.Current.Tool is ToolBase tool && tool.IsVisible)
        {
            return tool.OnPointerDown(position, BatchToolData(tool));
        }
        return false;
    }

    public bool HandlePaperPointerMove(Point position)
    {
        if (_canvas.IsPointInsidePaper(position))
        {
            SharedInfoService.Current.CanvasPointerPosition = position;
        }
        else
        {
            SharedInfoService.Current.CanvasPointerPosition = null;
        }

        if (ToolService.Current.Tool is ToolBase tool && tool.IsVisible)
        {
            return tool.OnMotion(position, BatchToolData(tool));
        }
        return false;
    }

    public bool HandlePaperPointerUp(Point position)
    {
        if (ToolService.Current.Tool is ToolBase tool && tool.IsVisible)
        {
            return tool.OnPointerUp(position, BatchToolData(tool));
        }
        return false;
    }

    public void HandlePointerEntered(Point position)
    {
        if (ToolService.Current.Tool is ToolBase tool && tool.IsVisible)
        {
            tool.OnPointerEnter(position, BatchToolData(tool));
        }
    }

    public bool HitTest(Point position)
    {
        var result = _backend.HitTest(position.X, position.Y);
        if (result is null)
        {
            return false;
        }

        DocumentService.Current.DeselecAllMarks(Id);
        DocumentService.Current.SelectMark(Id, result.Mark);

        return true;
    }

    public byte[] RenderDocument()
    {
        var paper = Paper * Scale;
        double pivotX = (Viewport.Width - paper.Width) * 0.5;
        double pivotY = (Viewport.Height - paper.Height) * 0.5;
        _backend.SetPivot(pivotX, pivotY);

        _backend.RenderDocument(Id);

        var viewport = new Backend.Rect(
            DrawingBounds.X + Viewport.Width * 0.5,
            DrawingBounds.Y + Viewport.Height * 0.5,
            Math.Round(DrawingBounds.Width),
            Math.Round(DrawingBounds.Height)
        );

        return _backend.Data(viewport);
    }

    public void SetPaper(ushort width, ushort height)
    {
        Paper = new Rect(-width * 0.5, -height * 0.5, width, height);
    }

    public void SetViewport(Rect bounds)
    {
        _canvas.Viewport = bounds.Translate(new Vector(-bounds.Width * 0.5, -bounds.Height * 0.5));

        _backend.Resize((ushort)bounds.Width, (ushort)bounds.Height);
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

        BatchLayerData(tool, data, _data);

        return data;

        static void BatchLayerData(ToolBase tool, ToolData data, DocumentModel document)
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

            var layer = LayerService.Current.Get((Guid)layerId)!;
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

    private void CalcDrawingBounds()
    {
        DrawingBounds = CanvasService.ProcessedPaper(_canvas).Intersect(Viewport);
    }
    }

    private void SetCursor()
    {
        var layerId = _data.Layer;
        if (layerId is null)
        {
            Cursor = Cursor.Default;
            return;
        }

        var layer = LayerService.Current.Get((Guid)layerId)!;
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
}