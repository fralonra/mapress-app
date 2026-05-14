using System;
using Avalonia;
using Mapress.Services;
using ReactiveUI.SourceGenerators;

namespace Mapress.ViewModels;

public partial class DocumentCanvasViewModel : ViewModelBase
{
    private const double _translateMultiplier = 100;

    private readonly BackendService _backend;

    public Guid Id { get; }

    [Reactive] private Vector _canvasSize;
    [Reactive] private Rect _paper;
    [Reactive] private double _scale = 1;
    [Reactive] private Vector _translate = Vector.Zero;
    [Reactive] private Rect _viewport;
    // [Reactive] private double _translateX = 1;
    // [Reactive] private double _translateY = 1;

    public DocumentCanvasViewModel(Guid id)
    {
        Id = id;

        var data = DocumentService.Current.Get(id)!;
        // PaperWidth = data.Width;
        // PaperHeight = data.Height;
        SetPaper(data.Width, data.Height);

        _backend = new BackendService(data.Width, data.Height);
    }

    public byte[] Render()
    {
        _backend.RenderDocument(Id);
        return _backend.Data();
    }

    public void SetPaper(ushort width, ushort height)
    {
        // _paperWidth = width;
        // _paperHeight = height;
        Paper = new Rect(-width * 0.5, -height * 0.5, width, height);
        AdjustCanvas();
    }

    public void SetViewport(Rect bounds)
    {
        Viewport = bounds.Translate(new Vector(-bounds.Width * 0.5, -bounds.Height * 0.5));
        // AdjustCanvas();
    }

    public void TranslateTo(Vector translate)
    {
        var halfPaperWidth = Paper.Width * Scale * 0.5;
        var halfPaperHeight = Paper.Height * Scale * 0.5;

        var maxHalfWidth = Math.Max(Viewport.Width * 0.5, halfPaperWidth);
        var maxHalfHeight = Math.Max(Viewport.Height * 0.5, halfPaperHeight);

        translate = new Vector(
            Math.Clamp(translate.X, -maxHalfWidth + halfPaperWidth, maxHalfWidth - halfPaperWidth),
            Math.Clamp(translate.Y, -maxHalfHeight + halfPaperHeight, maxHalfHeight - halfPaperHeight)
        );
        Serilog.Log.Information($"draw pb {Paper} vb {Viewport} tx {translate}");
        Translate = translate;
    }

    public void TranslateX(double x)
    {
        TranslateTo(Translate.WithX(Translate.X + x * _translateMultiplier));
    }

    public void TranslateY(double y)
    {
        TranslateTo(Translate.WithY(Translate.Y + y * _translateMultiplier));
    }

    public void Zoom(double delta)
    {
        var step = Scale < 1 ? 0.5 : Scale > 2 ? 2 : 1;
        ZoomTo(Scale + step * delta);
    }

    public void ZoomTo(double scale)
    {
        Scale = Math.Clamp(scale, 0.1, 4);
        AdjustCanvas();

        SharedInfoService.Current.CanvasScale = Scale;
    }

    private void AdjustCanvas()
    {
        var bounds = Viewport.Union(Paper * Scale);
        CanvasSize = new Vector(bounds.Width, bounds.Height);
    }
}