using System;
using System.Collections.Generic;
using System.Linq;
using Avalonia;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Svg;
using Mapress.Backend;
using Mapress.Common;

namespace Mapress.Models;

public sealed class SymbolSetModel : NotifyPropChanged
{
    public SymbolSet Data { get; }
    public Guid Id { get; }
    public bool IsBuiltin { get; set; }

    public string Name
    {
        get => Data.GetName();
        set
        {
            if (Name != value)
            {
                Data.SetName(value);
                OnPropChanged();
            }
        }
    }

    public SymbolSetModel(SymbolSet data)
    {
        Data = data;

        var rawId = Data.GetId();
        if (Guid.TryParse(rawId, out Guid id))
        {
            Id = id;
        }
        else
        {
            throw new ApplicationException($"Failed to parse Guid from string: {rawId}");
        }
    }

    public List<SymbolModel> Symbols()
    {
        return [.. Data.GetSymbols().Select(x => new SymbolModel(x))];
    }
}

public sealed class SymbolModel : NotifyPropChanged
{
    public Symbol Data { get; }
    public IImage? Thumbnail { get; }

    public string Desc
    {
        get => Data.GetDesc();
        set
        {
            if (Desc != value)
            {
                Data.SetDesc(value);
                OnPropChanged();
            }
        }
    }

    public SymbolModel(Symbol data)
    {
        Data = data;
        Thumbnail = RenderThumbnail(new(48, 48));
    }

    public void AddBlock()
    {
        Data.AddBlockElement();
    }

    public void AddLine()
    {
        Data.AddLineElement();
    }

    public void AddPoint()
    {
        Data.AddPointElement();
    }

    public BlockElement? GetBlock(ulong index)
    {
        return Data.GetBlockElement(index);
    }

    public BlockElement[] GetBlocks()
    {
        return Data.GetBlockElements();
    }

    public LineElement? GetLine(ulong index)
    {
        return Data.GetLineElement(index);
    }

    public LineElement[] GetLines()
    {
        return Data.GetLineElements();
    }

    public PointElement? GetPoint(ulong index)
    {
        return Data.GetPointElement(index);
    }

    public PointElement[] GetPoints()
    {
        return Data.GetPointElements();
    }

    public bool IsBlock()
    {
        return Data.IsBlock();
    }

    public bool IsLine()
    {
        return Data.IsLine();
    }

    public bool IsPoint()
    {
        return Data.IsPoint();
    }

    public IImage? RenderThumbnail(PixelSize targetSize)
    {
        if (IsBlock())
        {
            return RenderBlock(this, targetSize);
        }
        if (IsLine())
        {
            return RenderLine(this, targetSize);
        }
        if (IsPoint())
        {
            return RenderPoint(this, targetSize);
        }

        return null;

        static IImage? RenderBlock(SymbolModel symbol, PixelSize targetSize)
        {
            var bitmap = new RenderTargetBitmap(targetSize);
            var rendered = false;

            using (var context = bitmap.CreateDrawingContext())
            {
                var rect = new Rect(0, 0, targetSize.Width, targetSize.Height);

                foreach (var element in symbol.GetBlocks())
                {
                    var fill = element.GetFill();
                    if (fill is Fill.Color color)
                    {
                        context.DrawRectangle(
                            new SolidColorBrush(Utils.ToColor(color.V1).ToUInt32()),
                            new Pen(Brushes.Black),
                            rect
                        );
                        rendered = true;
                    }
                    else if (fill is Fill.Pattern pattern) { }
                }
            }

            return rendered ? bitmap : null;
        }

        static IImage? RenderLine(SymbolModel symbol, PixelSize targetSize)
        {
            var bitmap = new RenderTargetBitmap(targetSize);
            var rendered = false;

            using (var context = bitmap.CreateDrawingContext())
            {
                foreach (var element in symbol.GetLines())
                {
                    var thickness = Math.Min(element.GetWidth(), targetSize.Height);

                    // FIll
                    if (thickness > 0)
                    {
                        var pen = new Pen();

                        var fill = element.GetFill();
                        if (fill is Fill.Color color)
                        {
                            pen.Brush = new SolidColorBrush(Utils.ToColor(color.V1).ToUInt32());
                        }
                        else if (fill is Fill.Pattern pattern) { }

                        if (pen.Brush is not null)
                        {
                            pen.DashStyle = new DashStyle(element.GetDashArray(), element.GetDashOffset());
                            pen.Thickness = thickness;

                            var y = targetSize.Height * 0.5;
                            context.DrawLine(pen, new Point(0, y), new Point(targetSize.Width, y));

                            rendered = true;
                        }
                    }

                    // Stroke
                    var stroke_width = element.GetStrokeWidth();
                    if (stroke_width == 0)
                    {
                        continue;
                    }

                    {
                        var pen = new Pen();

                        var stroke = element.GetStroke();
                        if (stroke is Stroke.Color color)
                        {
                            pen.Brush = new SolidColorBrush(Utils.ToColor(color.V1).ToUInt32());
                        }

                        if (pen.Brush is null)
                        {
                            continue;
                        }

                        var y1 = (targetSize.Height - thickness) * 0.5;
                        context.DrawLine(pen, new Point(0, y1), new Point(targetSize.Width, y1));

                        var y2 = targetSize.Height - y1;
                        context.DrawLine(pen, new Point(0, y2), new Point(targetSize.Width, y2));
                    }

                    rendered = true;
                }
            }

            return rendered ? bitmap : null;
        }

        static IImage? RenderPoint(SymbolModel symbol, PixelSize targetSize)
        {
            var bitmap = new RenderTargetBitmap(targetSize);
            var rendered = false;

            using (var context = bitmap.CreateDrawingContext())
            {
                var destinationRect = new Rect(0, 0, targetSize.Width, targetSize.Height);
                foreach (var element in symbol.GetPoints())
                {
                    var pattern = element.GetPattern();
                    if (pattern is null)
                    {
                        continue;
                    }

                    if (pattern is Pattern.Svg svg)
                    {
                        var source = SvgSource.LoadFromSvg(svg.Source);
                        var image = new SvgImage
                        {
                            Source = source
                        };

                        context.DrawImage(image, destinationRect);
                        rendered = true;
                    }
                }
            }

            return rendered ? bitmap : null;
        }
    }
}