using System;
using Mapress.Backend;
using Mapress.Models;

namespace Mapress.Services;

public sealed class BackendService(ushort width, ushort height)
{
    private RustBackend _backend = new(width, height);
    private readonly Resources _resources = new();

    private double _scale = 1;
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
        var raw = _backend.Snapshot(viewport)!;
        if (raw is null)
        {
            Serilog.Log.Warning("Failed to get snapshot");
            return null;
        }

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
        var document = DocumentService.Current.Get(id)!;
        _backend.LayoutDocument(
            ProjectService.Current.Get(document.ProjectId)!.Data,
            document.Data,
            _resources
        );
    }

    public void Render()
    {
        _backend.Render();
    }

    public void Resize(ushort width, ushort height)
    {
        _backend = new(width, height);
        _backend.Scale(_scale);
        _backend.Translate(_translateX, _translateY);
    }

    public void Scale(double scale)
    {
        _backend.Scale(scale);
        _scale = scale;
    }

    public void SetPivot(double x, double y)
    {
        _backend.SetPivot(x, y);
    }

    public void Translate(double x, double y)
    {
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