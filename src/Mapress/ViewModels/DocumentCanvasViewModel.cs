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

    // private Rect _viewport;

    public ulong[]? _selectedMarks;

    // public Rect DrawingBounds { get; private set; }
    public Guid Id { get; }

    // [Reactive] private double _scrollX;
    // [Reactive] private double _scrollY;
    // [Reactive] private Size _viewportSize;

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

        // this.WhenAnyValue(x => x.CanvasSize)
        //     .Subscribe(value => _canvas.Size = value);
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
                x => x.Scale
            )
            .Throttle(TimeSpan.Zero)
            // .ObserveOn(RxApp.MainThreadScheduler)
            .Subscribe(_ => AdjustCanvas());
        this.WhenAnyValue(
                x => x.Viewport,
                x => x.Paper,
                x => x.Scale
            )
            .Throttle(TimeSpan.Zero)
            // .ObserveOn(RxApp.MainThreadScheduler)
            .Subscribe(_ => CalcDrawingBounds());
        this.WhenAnyValue(
                x => x.Viewport,
                x => x.DrawingBounds,
                x => x.Paper,
                x => x.Scale
            )
            .Throttle(TimeSpan.Zero)
            .Delay(TimeSpan.Zero)
            .ObserveOn(RxApp.MainThreadScheduler)
            .Subscribe(_ => CanvasService.Current.RequestRedraw());

        _canvas.WhenAnyValue(x => x.Cursor)
            .Subscribe(value => Cursor = value);
        _canvas.WhenAnyValue(x => x.Paper)
            .Subscribe(value =>
            {
                Serilog.Log.Debug($"paper {value}");
                Paper = value;

                CalcDrawingBounds();
                CanvasService.Current.RequestRedraw();
            });
        // _canvas.WhenAnyValue(x => x.Size)
        //     .Subscribe(value =>
        //     {
        //         CanvasSize = value;
        //         Serilog.Log.Debug($"cs {CanvasSize}");
        //     });
        _canvas.WhenAnyValue(x => x.Scale)
            .Subscribe(value =>
            {
                Serilog.Log.Debug($"scale {value}");
                _backend.Scale(value);
                Scale = value;

                CalcDrawingBounds();
                CanvasService.Current.RequestRedraw();
            });
        _canvas.WhenAnyValue(x => x.Translate)
            .Subscribe(value =>
            {
                Serilog.Log.Debug($"translate {value}");
                _backend.Translate(value.X, value.Y);
                Translate = value;

                CalcDrawingBounds();
                CanvasService.Current.RequestRedraw();
            });
        _canvas.WhenAnyValue(x => x.Viewport)
            .Subscribe(value =>
            {
                Serilog.Log.Debug($"viewport {value}");
                Viewport = value;

                CalcDrawingBounds();
                CanvasService.Current.RequestRedraw();
            });
        // _canvas.WhenAnyValue(x => x.Paper, x => x.Scale)
        //     .Subscribe(_ => CalcDrawingBounds());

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
        _backend.RenderDocument(Id);

        var scaledPaper = Paper * Scale;
        double pivotX = (Viewport.Width - scaledPaper.Width) * 0.5;
        double pivotY = (Viewport.Height - scaledPaper.Height) * 0.5;

        // var widthExceed = Paper.Width * Scale - _canvas.Viewport.Width;
        // var heightExceed = Paper.Height * Scale - _canvas.Viewport.Height;
        // if (widthExceed > 0)
        // {
        //     // pivotX = _canvas.Viewport.Width * 0.5;
        //     pivotX = widthExceed * 0.5;
        // }
        // if (heightExceed > 0)
        // {
        //     pivotY = heightExceed * 0.5;
        //     // pivotY = _canvas.Viewport.Height * 0.5;
        // }
        // if (widthExceed > 0 || heightExceed > 0)
        // {
        //     Serilog.Log.Debug($"render dosc pivot {pivotX} x {pivotY}");
        // }
        _backend.SetPivot(pivotX, pivotY);

        var viewport = new Backend.Rect(
            Math.Max(pivotX, 0),
            Math.Max(pivotY, 0),
            DrawingBounds.Width,
            DrawingBounds.Height
        );
        // Serilog.Log.Debug($"render doc paper {Paper * Scale}");
        // Serilog.Log.Debug($"render doc bounds {DrawingBounds}");
        // Serilog.Log.Debug($"render doc vp {viewport}");

        return _backend.Data(viewport);
    }

    public void SetPaper(ushort width, ushort height)
    {
        Paper = new Rect(-width * 0.5, -height * 0.5, width, height);
        // Serilog.Log.Debug($"vm paper {Paper}");
    }

    public void SetViewport(Rect bounds)
    {
        _canvas.Viewport = bounds.Translate(new Vector(-bounds.Width * 0.5, -bounds.Height * 0.5));
        Serilog.Log.Debug($"vm vp {_canvas.Viewport}");

        _backend.Resize((ushort)bounds.Width, (ushort)bounds.Height);
    }

    public void TranslateStep(double x, double y)
    {
        CanvasService.TranslateStep(_canvas, x, y);
    }

    public void TranslateToPortion(Vector translate)
    {
        // Serilog.Log.Debug($"ttp {translate}");
        CanvasService.TranslateTo(
            _canvas,
            new Vector(CanvasSize.Width * translate.X, CanvasSize.Height * translate.Y)
        );
    }

    // public void Translate(double x)
    // {
    //     CanvasService.TranslateX(_canvas, x);
    // }

    // public void TranslateXTo(double x)
    // {
    //     CanvasService.TranslateTo(
    //         _canvas,
    //         new(x, _canvas.Translate.Y)
    //     );
    // }

    // public void TranslateY(double y)
    // {
    //     CanvasService.TranslateY(_canvas, y);
    // }

    // public void TranslateYTo(double y)
    // {
    //     CanvasService.TranslateTo(
    //         _canvas,
    //         new(_canvas.Translate.X, y * CanvasSize.Height)
    //     );
    // }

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
        var bounds = Viewport.Union(Paper * Scale);
        CanvasSize = new(bounds.Width, bounds.Height);
        // CanvasSize = new(1197, 620);
        Serilog.Log.Debug($"adjust canvas {CanvasSize}");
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
        DrawingBounds = (Paper * Scale).Intersect(Viewport);
        Serilog.Log.Debug($"calc draw bounds {DrawingBounds}");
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