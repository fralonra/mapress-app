using System;
using Avalonia;
using Mapress.Common;
using Mapress.Models;
using Mapress.Services;
using Material.Icons;
using ReactiveUI.SourceGenerators;

namespace Mapress.Tools;

public sealed partial class InspectTool : ToolBase
{
    public const string ToolKey = "Inspect";

    private Backend.VecRaw? _raw;

    private ushort _width;
    private ushort _height;

    [Reactive] private ulong? _hoveredId;

    public InspectTool() : base(
        ToolKey,
        ToolKind.Raster,
        RequestedData.RasterR,
        MaterialIconKind.Eyedropper,
        "Inspect raster data"
    )
    {
    }

    public override bool OnPointerDown(Point position, ToolData data)
    {
        _raw = data.Raster?.TryRasterRaw();
        if (_raw is null || data.Raster is null)
        {
            return false;
        }

        var document = DocumentService.Current.Get(data.Raster.DocumentId)!;
        _width = document.Width;
        _height = document.Height;

        var buffer = Utils.GenerateSpan<double>(_raw);
        Inspect(position, data.Raster, buffer);

        return false;
    }

    public void Inspect(Point position, RasterLayerModel data, Span<double> buffer)
    {
        var inspector = RasterInspectorService.Current;
        if (position.X < 0 || position.X >= _width ||
            position.Y < 0 || position.Y >= _height)
        {
            inspector.Inspected = false;
            return;
        }

        inspector.Inspected = true;
        inspector.Position = position;

        var index = (int)position.Y * _width + (int)position.X;
        inspector.Index = index;
        inspector.Value = buffer[index];
    }
}