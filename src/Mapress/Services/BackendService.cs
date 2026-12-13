using System;
using Mapress.Backend;
using Mapress.Models;

namespace Mapress.Services;

public sealed class BackendService(ushort width, ushort height)
{
    private RustBackend _backend = new(width, height);
    private readonly Resources _resources = new();

    private double _width = width;
    private double _height = height;

    private double _scale = 1;
    private double _pivotX = 0;
    private double _pivotY = 0;
    private double _translateX = 0;
    private double _translateY = 0;

    public void AddPalette(PaletteModel palette)
    {
        _resources.AddPalette(palette.Data);
    }

    public void AddSymbolSet(SymbolSetModel symbolSet)
    {
        _resources.AddSymbolSet(symbolSet.Data);
    }

    public VecRaw? Data(Rect viewport)
    {
        long startTime = System.Diagnostics.Stopwatch.GetTimestamp();

        var raw = _backend.Snapshot(viewport)!;

        TimeSpan elapsed = System.Diagnostics.Stopwatch.GetElapsedTime(startTime);
        Serilog.Log.Debug($"snapshot: {elapsed.TotalMilliseconds} ms");
        if (raw is null)
        {
            Serilog.Log.Warning("Failed to get snapshot");
            return null;
        }
        Serilog.Log.Debug($"raw: {raw.Addr} / {raw.Len}");

        return raw;
    }

    public Rect GetBoundingBox(ulong markId)
    {
        return _backend.GetBoundingBox(markId);
    }

    public HitTestResult? HitTest(double x, double y, double tolerance)
    {
        return _backend.HitTest(x, y, tolerance);
    }

    public HitTestResult[] HitTestMany(double x1, double y1, double x2, double y2)
    {
        return _backend.HitTestMany(x1, y1, x2, y2);
    }

    public void LayoutDocument(Guid id)
    {
        long startTime = System.Diagnostics.Stopwatch.GetTimestamp();

        var document = DocumentService.Current.Get(id)!;
        _backend.LayoutDocument(
            ProjectService.Current.Get(document.ProjectId)!.Data,
            document.Data,
            _resources
        );

        TimeSpan elapsed = System.Diagnostics.Stopwatch.GetElapsedTime(startTime);
        Serilog.Log.Debug($"layout doc: {elapsed.TotalMilliseconds} ms");
    }

    public void Render()
    {
        long startTime = System.Diagnostics.Stopwatch.GetTimestamp();

        _backend.Render();

        TimeSpan elapsed = System.Diagnostics.Stopwatch.GetElapsedTime(startTime);
        Serilog.Log.Debug($"render doc: {elapsed.TotalMilliseconds} ms");
    }

    public void Resize(ushort width, ushort height)
    {
        if (width == _width && height == _height)
        {
            return;
        }

        _backend.Resize(width, height);
        _width = width;
        _height = height;
    }

    public void Scale(double scale)
    {
        if (scale == _scale)
        {
            return;
        }

        _backend.Scale(scale);
        _scale = scale;
    }

    public void SetPivot(double x, double y)
    {
        if (x == _pivotX && y == _pivotY)
        {
            return;
        }

        _backend.SetPivot(x, y);
        _pivotX = x;
        _pivotY = y;
    }

    public void Translate(double x, double y)
    {
        if (x == _translateX && y == _translateY)
        {
            return;
        }

        _backend.Translate(x, y);
        _translateX = x;
        _translateY = y;
    }

    /// <exception cref="Exception"></exception>
    public void TryExportrDocument(Guid id, Rect viewport, string path)
    {
        var document = DocumentService.Current.Get(id)!;
        _backend.ExportDocumentToPng(
            ProjectService.Current.Get(document.ProjectId)!.Data,
            document.Data, _resources, viewport, path
        );
    }
}