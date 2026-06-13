using System;
using System.ComponentModel;
using System.Linq;
using Avalonia;
using Avalonia.Input;
using Mapress.Models;
using Mapress.Services;
using Mapress.Tools;
using ReactiveUI;
using ReactiveUI.SourceGenerators;

namespace Mapress.ViewModels;

public partial class DocumentCanvasViewModel : ViewModelBase, IDisposable
{
    private readonly BackendService _backend;
    private readonly CanvasModel _canvas = new();

    public Guid Id { get; private set; }

    [Reactive] private Vector _canvasSize;
    [Reactive] private Cursor _cursor;
    [Reactive] private Rect _paper;
    [Reactive] private double _scale = 1;
    [Reactive] private Vector _translate;
    [Reactive] private Rect _viewport;

    public DocumentCanvasViewModel(Guid id)
    {
        Id = id;
        Serilog.Log.Debug($"new doc {id}");

        var data = DocumentService.Current.Get(id)!;
        data.PropertyChanged += DocumentPropChanged;

        _backend = new BackendService(data.Width, data.Height);
        SetPaper(data.Width, data.Height);

        // TEST this is test
        {
            _backend.AddPalette(PaletteService.Current.List().First().Value);
        }

        Cursor = _canvas.Cursor;

        _canvas.PropertyChanged += CanvasPropChanged;
        ToolService.Current.PropertyChanged += ToolPropChanged;

        this.WhenAnyValue(x => x.CanvasSize)
            .Subscribe(value => _canvas.Size = value);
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
        this.WhenAnyValue(x => x.Paper, x => x.Scale)
            .Subscribe(_ => AdjustCanvas());
    }

    public void Dispose()
    {
        _canvas.PropertyChanged -= CanvasPropChanged;
        ToolService.Current.PropertyChanged -= ToolPropChanged;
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

    public byte[] Render()
    {
        _backend.RenderDocument(Id);
        return _backend.Data();
    }

    public void SetData(Guid id)
    {
        {
            var data = DocumentService.Current.Get(Id)!;
            data.PropertyChanged -= DocumentPropChanged;
        }

        Serilog.Log.Debug($"doc {id}");
        Id = id;

        {
            var data = DocumentService.Current.Get(id)!;
            data.PropertyChanged += DocumentPropChanged;

            _backend.Resize(data.Width, data.Height);
            SetPaper(data.Width, data.Height);
        }
    }

    public void SetPaper(ushort width, ushort height)
    {
        Paper = new Rect(-width * 0.5, -height * 0.5, width, height);
    }

    public void SetViewport(Rect bounds)
    {
        Viewport = bounds.Translate(new Vector(-bounds.Width * 0.5, -bounds.Height * 0.5));
    }

    public void TranslateTo(Vector translate)
    {
        CanvasService.Current.TranslateTo(_canvas, translate);
    }

    public void TranslateX(double x)
    {
        CanvasService.Current.TranslateX(_canvas, x);
    }

    public void TranslateY(double y)
    {
        CanvasService.Current.TranslateY(_canvas, y);
    }

    public void Zoom(double delta)
    {
        CanvasService.Current.Zoom(_canvas, delta);
    }

    public void ZoomTo(double scale)
    {
        CanvasService.Current.ZoomTo(_canvas, scale);
    }

    private void CanvasPropChanged(object? sender, PropertyChangedEventArgs e)
    {
        switch (e.PropertyName)
        {
            case nameof(CanvasModel.Cursor):
                Cursor = _canvas.Cursor;
                break;
            case nameof(CanvasModel.Paper):
                Paper = _canvas.Paper;
                break;
            case nameof(CanvasModel.Size):
                CanvasSize = _canvas.Size;
                break;
            case nameof(CanvasModel.Scale):
                Scale = _canvas.Scale;
                break;
            case nameof(CanvasModel.Translate):
                Translate = _canvas.Translate;
                break;
            case nameof(CanvasModel.Viewport):
                Viewport = _canvas.Viewport;
                break;
        }
    }

    private void DocumentPropChanged(object? sender, PropertyChangedEventArgs e)
    {
        switch (e.PropertyName)
        {
            case nameof(DocumentModel.Layer):
                Serilog.Log.Debug("layer changed");
                SetCursor();
                break;
        }
    }

    private void ToolPropChanged(object? sender, PropertyChangedEventArgs e)
    {
        switch (e.PropertyName)
        {
            case nameof(ToolService.Tool):
                Serilog.Log.Debug("tool changed");
                SetCursor();
                break;
        }
    }

    private void AdjustCanvas()
    {
        var bounds = Viewport.Union(Paper * Scale);
        CanvasSize = new Vector(bounds.Width, bounds.Height);
    }

    private ToolData BatchToolData(ToolBase tool)
    {
        var data = new ToolData();

        if (tool.DataFlags.HasFlag(RequestedData.Canvas))
        {
            data.Canvas = _canvas;
        }
        if (tool.DataFlags.HasFlag(RequestedData.Raster))
        {
            var document = DocumentService.Current.Get(Id)!;
            var layerId = document.Layer;
            if (layerId is Guid id)
            {
                var layer = LayerService.Current.Get(id)!;
                if (layer is RasterLayerModel model)
                {
                    data.Raster = model;
                }
            }
        }

        return data;
    }

    private void SetCursor()
    {
        if (ToolService.Current.Tool is ToolBase tool)
        {
            Cursor cursor;
            if (tool.IsVisible)
            {
                Serilog.Log.Debug("is vi");
                cursor = CursorService.Current.GetOrCreate(
                   tool.CursorKey, tool.Cursor, tool.CursorSize, tool.CursorNeedReticle, tool.CursorOffset
               );
            }
            else
            {
                Serilog.Log.Debug("not vi");
                cursor = new Cursor(StandardCursorType.No);
            }

            Cursor = cursor;
        }
        else
        {
            Cursor = Cursor.Default;
        }
    }
}