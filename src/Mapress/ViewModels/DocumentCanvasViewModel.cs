using System;
using System.ComponentModel;
using Avalonia;
using Avalonia.Input;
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

    public Guid Id { get; }

    public bool RedrawFlag { get; private set; } = false;

    [Reactive] private Vector _canvasSize;
    [Reactive] private Cursor _cursor;
    [Reactive] private Rect _paper;
    [Reactive] private double _scale = 1;
    [Reactive] private Vector _translate;
    [Reactive] private Rect _viewport;

    public DocumentCanvasViewModel(Guid id)
    {
        Id = id;

        var data = DocumentService.Current.Get(id)!;
        _backend = new BackendService(data.Width, data.Height);

        Cursor = _canvas.Cursor;

        _canvas.PropChanged += CanvasPropChanged;
        ToolService.Current.PropChanged += ToolPropChanged;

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

        SetPaper(data.Width, data.Height);
        RequestRedraw();
    }

    public void HandleKeyDown(Key key, KeyModifiers modifiers)
    {
        if (ToolService.Current.Tool is ToolBase tool)
        {
            var data = new ToolData(_canvas);
            tool.OnKeyDown(key, modifiers, data);
        }
    }

    public void HandleKeyUp(Key key, KeyModifiers modifiers)
    {
        if (ToolService.Current.Tool is ToolBase tool)
        {
            var data = new ToolData(_canvas);
            tool.OnKeyUp(key, modifiers, data);
        }
    }

    public void HandlePaperPointerDown(Point position)
    {
        if (ToolService.Current.Tool is ToolBase tool)
        {
            var data = new ToolData(_canvas);
            tool.OnPointerDown(position, data);
        }
    }

    public void HandlePaperPointerMove(Point position)
    {
        if (_canvas.IsPointInsidePaper(position))
        {
            SharedInfoService.Current.CanvasPointerPosition = position;
        }
        else
        {
            SharedInfoService.Current.CanvasPointerPosition = null;
        }

        if (ToolService.Current.Tool is ToolBase tool)
        {
            var data = new ToolData(_canvas);
            tool.OnMotion(position, data);
        }
    }

    public void HandlePaperPointerUp(Point position)
    {
        if (ToolService.Current.Tool is ToolBase tool)
        {
            var data = new ToolData(_canvas);
            tool.OnPointerUp(position, data);
        }
    }

    public void HandlePointerEntered(Point position)
    {
        if (ToolService.Current.Tool is ToolBase tool)
        {
            var data = new ToolData(_canvas);
            tool.OnPointerEnter(position, data);
        }
    }

    public byte[] Render()
    {
        _backend.RenderDocument(Id);
        return _backend.Data();
    }

    public void RequestRedraw()
    {
        RedrawFlag = !RedrawFlag;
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

    private void ToolPropChanged(object? sender, PropertyChangedEventArgs e)
    {
        switch (e.PropertyName)
        {
            case nameof(ToolService.Tool):
                if (ToolService.Current.Tool is ToolBase tool)
                {
                    var cursor = CursorService.Current.GetOrCreate(tool.IconKey, tool.Icon, 24, PixelPoint.Origin);

                    Cursor = cursor;
                }
                else
                {
                    Cursor = Cursor.Default;
                }
                break;
        }
    }

    private void AdjustCanvas()
    {
        var bounds = Viewport.Union(Paper * Scale);
        CanvasSize = new Vector(bounds.Width, bounds.Height);
    }
}