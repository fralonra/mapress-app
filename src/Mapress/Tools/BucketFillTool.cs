using System;
using System.Collections.Generic;
using Avalonia;
using Mapress.Actions;
using Mapress.Common;
using Mapress.Services;
using Material.Icons;
using ReactiveUI.SourceGenerators;

namespace Mapress.Tools;

public sealed partial class BucketFillTool : ToolBase
{
    public const string ToolKey = "BucketFill";

    [Reactive] private double _threshole = 0.5;
    [Reactive] private double _value = 0;

    public BucketFillTool() : base(
        ToolKey,
        ToolKind.Raster,
        RequestedData.RasterW,
        MaterialIconKind.FormatColorFill,
        "Fill an entire area"
    )
    {
    }

    public override void OnPointerDown(PaperPointerEventArgs e, ToolData data)
    {
        var raw = data.Raster?.TryRasterRaw();
        if (raw is null || data.Raster is null)
        {
            return;
        }

        var modified = false;

        var action = new BucketFillAction("Brush")
        {
            Raw = raw
        };
        var buffer = Utils.GenerateSpan<double>(raw);

        var position = e.Position;
        var points = new Queue<Point>([position]);
        var visited = new HashSet<Point>();

        var document = DocumentService.Current.Get(data.Raster.DocumentId)!;
        var width = document.Width;
        var height = document.Height;

        var origin = buffer[(int)position.Y * width + (int)position.X];

        while (points.Count > 0)
        {
            var point = points.Dequeue();
            if (visited.Contains(point))
            {
                continue;
            }

            visited.Add(point);

            var index = (int)point.Y * width + (int)point.X;
            var value = buffer[index];
            if (Math.Abs(value - origin) <= Threshole)
            {
                var diff = Value - value;
                if (diff != 0)
                {
                    action.SetDiff(index, diff);
                    modified = true;
                }

                if (point.X > 0)
                {
                    var nextPoint = new Point(point.X - 1, point.Y);
                    points.Enqueue(nextPoint);
                }
                if (point.Y > 0)
                {
                    var nextPoint = new Point(point.X, point.Y - 1);
                    points.Enqueue(nextPoint);
                }
                if (point.X < width - 1)
                {
                    var nextPoint = new Point(point.X + 1, point.Y);
                    points.Enqueue(nextPoint);
                }
                if (point.Y < height - 1)
                {
                    var nextPoint = new Point(point.X, point.Y + 1);
                    points.Enqueue(nextPoint);
                }
            }
        }

        if (modified)
        {
            ActionService.Current?.ExecuteCommand(action);
        }
    }
}

