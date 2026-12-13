using System;
using System.Linq;
using Avalonia;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Svg;
using Mapress.Backend;
using Mapress.Common;

namespace Mapress.Models;

public abstract class SymbolModel : NotifyPropChanged
{
    public Symbol Data { get; }
    public ulong SymbolId { get; }
    public Guid SymbolSetId { get; }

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
        SymbolId = data.GetId();

        var rawSymbolSetId = Data.GetSymbolSet();
        if (Guid.TryParse(rawSymbolSetId, out Guid id))
        {
            SymbolSetId = id;
        }
        else
        {
            throw new ApplicationException($"Failed to parse symbol set Guid from string: {rawSymbolSetId}");
        }
    }

    public LabelStyle GetLabelStyle()
    {
        return Data.GetLabelStyle();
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
        return TryRenderThumbnail(targetSize);
    }

    public void SetLabelStyle(LabelStyle style)
    {
        Data.SetLabelStyle(style);
    }

    /// <exception cref="Backend.Exception"></exception>
    public abstract ulong TryAddElement();

    /// <exception cref="Backend.Exception"></exception>
    public abstract void TryRemoveElement(ulong index);

    /// <exception cref="Backend.Exception"></exception>
    protected abstract IImage? TryRenderThumbnail(PixelSize targetSize);
}

public sealed class BlockSymbolModel(Symbol data) : SymbolModel(data)
{
    /// <exception cref="Backend.Exception"></exception>
    public BlockElement TryGetElement(ulong index)
    {
        return Data.GetBlockElement(index);
    }

    /// <exception cref="Backend.Exception"></exception>
    public BlockElement[] TryGetElements()
    {
        return Data.GetBlockElements();
    }

    /// <exception cref="Backend.Exception"></exception>
    public override ulong TryAddElement()
    {
        return Data.NewBlockElement();
    }

    /// <exception cref="Backend.Exception"></exception>
    public override void TryRemoveElement(ulong index)
    {
        Data.RemoveBlockElement(index);
    }

    protected override IImage? TryRenderThumbnail(PixelSize targetSize)
    {
        var bitmap = new RenderTargetBitmap(targetSize);
        var rendered = false;

        using (var context = bitmap.CreateDrawingContext())
        {
            var rect = new Avalonia.Rect(0, 0, targetSize.Width, targetSize.Height);

            foreach (var element in TryGetElements())
            {
                var fill = element.GetFill();
                if (fill is Fill.Color color)
                {
                    context.DrawRectangle(
                        new SolidColorBrush(Utils.ToColor(color.V1).ToUInt32()),
                        null,
                        rect
                    );
                    rendered = true;
                }
                else if (fill is Fill.Pattern pattern)
                {
                    // TODO
                }

                foreach (var stroke in element.GetStroke())
                {
                    var (fillPen, strokePen) = LineSymbolModel.ResolvePens(stroke);
                    var fillWidth = stroke.GetWidth();
                    var strokeWidth = stroke.GetStrokeWidth();

                    if (fillPen is not null)
                    {
                        var y = targetSize.Height * 0.5;
                        context.DrawRectangle(
                            null,
                            fillPen,
                            rect.Deflate((fillWidth + strokeWidth) * 0.5)
                        );
                        rendered = true;
                    }

                    if (strokePen is not null)
                    {
                        context.DrawRectangle(
                            null,
                            strokePen,
                            rect.Deflate(strokeWidth * 0.5)
                        );
                        context.DrawRectangle(
                            null,
                            strokePen,
                            rect.Deflate(fillWidth + strokeWidth * 0.5)
                        );
                        rendered = true;
                    }
                }
            }
        }

        return rendered ? bitmap : null;
    }
}

public sealed class LineSymbolModel(Symbol data) : SymbolModel(data)
{
    /// <exception cref="Backend.Exception"></exception>
    public LineElement TryGetElement(ulong index)
    {
        return Data.GetLineElement(index);
    }

    /// <exception cref="Backend.Exception"></exception>
    public LineElement[] TryGetElements()
    {
        return Data.GetLineElements();
    }

    /// <exception cref="Backend.Exception"></exception>
    public override ulong TryAddElement()
    {
        return Data.NewLineElement();
    }

    /// <exception cref="Backend.Exception"></exception>
    public override void TryRemoveElement(ulong index)
    {
        Data.RemoveLineElement(index);
    }

    protected override IImage? TryRenderThumbnail(PixelSize targetSize)
    {
        var bitmap = new RenderTargetBitmap(targetSize);
        var rendered = false;

        using (var context = bitmap.CreateDrawingContext())
        {
            foreach (var element in TryGetElements())
            {
                var (fillPen, strokePen) = ResolvePens(element);

                if (strokePen is not null)
                {
                    var y = targetSize.Height * 0.5;
                    context.DrawLine(strokePen, new(0, y), new(targetSize.Width, y));

                    rendered = true;
                }

                if (fillPen is not null)
                {
                    var y = targetSize.Height * 0.5;
                    context.DrawLine(fillPen, new(0, y), new(targetSize.Width, y));

                    rendered = true;
                }

                rendered = true;
            }
        }

        return rendered ? bitmap : null;
    }

    public static (Pen?, Pen?) ResolvePens(LineElement element)
    {
        var width = element.GetWidth();
        var strokeWidth = element.GetStrokeWidth();

        if (width <= 0 && strokeWidth <= 0)
        {
            return (null, null);
        }

        var baseDashArray = element.GetDashArray();
        var baseDashOffset = element.GetDashOffset();

        Pen? fillPen = null;
        Pen? strokePen = null;

        // Fill
        if (width > 0)
        {
            fillPen = new Pen();

            var fill = element.GetFill();
            if (fill is Fill.Color color)
            {
                fillPen.Brush = new SolidColorBrush(Utils.ToColor(color.V1).ToUInt32());
            }
            else if (fill is Fill.Pattern pattern) { }

            if (fillPen.Brush is not null)
            {
                var dashArray = element.GetDashArray()
                    .Select(x => x / width)
                    .ToArray();
                var dashOffset = element.GetDashOffset() / width;

                fillPen.DashStyle = new DashStyle(dashArray, dashOffset);
                fillPen.Thickness = width;
            }
        }

        // Stroke
        if (strokeWidth > 0)
        {
            strokePen = new Pen();

            var stroke = element.GetStroke();
            if (stroke is Stroke.Color color)
            {
                strokePen.Brush = new SolidColorBrush(Utils.ToColor(color.V1).ToUInt32());
            }

            if (strokePen.Brush is not null)
            {
                var strokePenWidth = strokeWidth * 2 + width;
                var dashArray = element.GetDashArray()
                    .Select(x => x / strokePenWidth)
                    .ToArray();
                var dashOffset = element.GetDashOffset() / strokePenWidth;

                strokePen.DashStyle = new DashStyle(dashArray, dashOffset);
                strokePen.Thickness = strokePenWidth;
            }
        }

        return (fillPen, strokePen);
    }
}

public sealed class PointSymbolModel(Symbol data) : SymbolModel(data)
{
    /// <exception cref="Backend.Exception"></exception>
    public PointElement TryGetElement(ulong index)
    {
        return Data.GetPointElement(index);
    }

    /// <exception cref="Backend.Exception"></exception>
    public PointElement[] TryGetElements()
    {
        return Data.GetPointElements();
    }

    /// <exception cref="Backend.Exception"></exception>
    public override ulong TryAddElement()
    {
        return Data.NewPointElement();
    }

    /// <exception cref="Backend.Exception"></exception>
    public override void TryRemoveElement(ulong index)
    {
        Data.RemovePointElement(index);
    }

    protected override IImage? TryRenderThumbnail(PixelSize targetSize)
    {
        var bitmap = new RenderTargetBitmap(targetSize);
        var rendered = false;

        using (var context = bitmap.CreateDrawingContext())
        {
            foreach (var element in TryGetElements())
            {
                var pattern = element.GetPattern();
                if (pattern is null)
                {
                    continue;
                }

                if (pattern is Pattern.Svg svg)
                {
                    try
                    {
                        var source = SvgSource.LoadFromSvg(svg.Source);
                        var image = new SvgImage
                        {
                            Source = source
                        };

                        var width = Math.Min(svg.Width, targetSize.Width);
                        var height = Math.Min(svg.Height, targetSize.Height);
                        var top = (targetSize.Height - height) * 0.5;
                        var left = (targetSize.Width - width) * 0.5;
                        var rect = new Avalonia.Rect(top, left, width, height);
                        context.DrawImage(image, rect);
                        rendered = true;
                    }
                    catch (System.Exception ex)
                    {
                        Serilog.Log.Error($"Failed to parse svg from text: {ex}");

                        // TODO: notification
                    }
                }
            }
        }

        return rendered ? bitmap : null;
    }
}

public sealed class SymbolSetModel : NotifyPropChanged
{
    public SymbolSet Data { get; }

    public Uri? FileUri;
    public Uri? ExternalFileUri;

    public Guid Id { get; }
    public bool IsBuiltin { get; init; }

    public string Name
    {
        get => Data.GetName();
        set
        {
            if (IsBuiltin)
            {
                throw new ApplicationException("Builtin symbol sets are read-only");
            }

            if (Name != value)
            {
                Data.SetName(value);
                OnPropChanged();
            }
        }
    }
    public bool UpdatedFlag
    {
        get;
        private set
        {
            if (IsBuiltin)
            {
                throw new ApplicationException("Builtin symbol sets are read-only");
            }

            if (field != value)
            {
                field = value;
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
            throw new ApplicationException($"Failed to parse symbol set Guid from string: {rawId}");
        }
    }

    public Symbol? GetSymbol(ulong id)
    {
        try
        {
            return Data.GetSymbol(id);
        }
        catch (System.Exception ex)
        {
            Serilog.Log.Warning($"Failed to get symbol {id} from symbol set {Id}: {ex}");
        }

        return null;
    }

    public void SetSymbol(ulong id, Symbol symbol)
    {
        if (IsBuiltin)
        {
            throw new ApplicationException("Builtin symbol sets are read-only");
        }

        Data.SetSymbol(id, symbol);
        UpdatedFlag = !UpdatedFlag;
    }

    public Symbol[] Symbols()
    {
        return [.. Data.GetSymbols()];
    }

    public Symbol[] SymbolBlocks()
    {
        return [.. Data.GetSymbols().Where(x => x.IsBlock())];
    }

    public Symbol[] SymbolLines()
    {
        return [.. Data.GetSymbols().Where(x => x.IsLine())];
    }

    public Symbol[] SymbolPoints()
    {
        return [.. Data.GetSymbols().Where(x => x.IsPoint())];
    }

    /// <exception cref="Backend.Exception"></exception>
    public Symbol TryDuplicateSymbol(Symbol origin)
    {
        if (IsBuiltin)
        {
            throw new ApplicationException("Builtin symbol sets are read-only");
        }

        var symbol = Data.DuplicateSymbol(origin);
        UpdatedFlag = !UpdatedFlag;
        return symbol;
    }

    /// <exception cref="Backend.Exception"></exception>
    public ulong TryNewBlock()
    {
        if (IsBuiltin)
        {
            throw new ApplicationException("Builtin symbol sets are read-only");
        }

        var id = Data.NewBlock();
        UpdatedFlag = !UpdatedFlag;
        return id;
    }

    /// <exception cref="Backend.Exception"></exception>
    public ulong TryNewLine()
    {
        if (IsBuiltin)
        {
            throw new ApplicationException("Builtin symbol sets are read-only");
        }

        var id = Data.NewLine();
        UpdatedFlag = !UpdatedFlag;
        return id;
    }

    /// <exception cref="Backend.Exception"></exception>
    public ulong TryNewPoint()
    {
        if (IsBuiltin)
        {
            throw new ApplicationException("Builtin symbol sets are read-only");
        }

        var id = Data.NewPoint();
        UpdatedFlag = !UpdatedFlag;
        return id;
    }

    /// <exception cref="Backend.Exception"></exception>
    public void TryRemoveSymbol(ulong id)
    {
        if (IsBuiltin)
        {
            throw new ApplicationException("Builtin symbol sets are read-only");
        }

        Data.RemoveSymbol(id);
        UpdatedFlag = !UpdatedFlag;
    }

    /// <exception cref="ApplicationException"></exception>
    /// <exception cref="Backend.Exception"></exception>
    public void TrySave()
    {
        if (FileUri is null)
        {
            throw new ApplicationException("'FileUri' property of SymbolSetModel should not be null when invoking TrySave method");
        }

        SaveImpl(FileUri);
    }

    /// <exception cref="ApplicationException"></exception>
    /// <exception cref="Backend.Exception"></exception>
    public void TrySaveAs()
    {
        if (ExternalFileUri is null)
        {
            throw new ApplicationException("'ExternalFileUri' property of SymbolSetModel should not be null when invoking TrySaveAs method");
        }

        SaveImpl(ExternalFileUri);
    }

    private void SaveImpl(Uri uri)
    {
        if (IsBuiltin)
        {
            throw new ApplicationException("Builtin symbol sets are read-only");
        }

        Data.Save(uri.LocalPath);
    }
}
