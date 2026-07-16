using System;
using Mapress.Backend;
using Mapress.Models;

namespace Mapress.Services;

public sealed class BackendService(ushort width, ushort height)
{
    private RustBackend _backend = new(width, height);
    private readonly Resources _resources = new();

    public void AddPalette(PaletteModel palette)
    {
        _resources.AddPalette(palette.Data);
    }

    public void AddSymbolSet(SymbolSetModel symbolSet)
    {
        _resources.AddSymbolSet(symbolSet.Data);
    }

    public byte[] Data(Rect viewport)
    {
        var bytes = _backend.Snapshot(viewport)!;
        if (bytes is null)
        {
            Serilog.Log.Warning("Failed to get snapshot");
            return [];
        }

        return bytes;
    }

    public Rect GetBoundingBox(ulong markId)
    {
        return _backend.GetBoundingBox(markId);
    }

    public HitTestResult? HitTest(double x, double y)
    {
        return _backend.HitTest(x, y);
    }

    public void RenderDocument(Guid id)
    {
        _backend.RenderDocument(DocumentService.Current.Get(id)!.Data, _resources);
    }

    public void Resize(ushort width, ushort height)
    {
        _backend = new(width, height);
    }

    public void Scale(double scale)
    {
        _backend.Scale(scale);
    }

    public void SetPivot(double x, double y)
    {
        _backend.SetPivot(x, y);
    }

    public void Translate(double x, double y)
    {
        _backend.Translate(x, y);
    }
}