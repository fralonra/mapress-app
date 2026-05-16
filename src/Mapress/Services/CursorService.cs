using System;
using System.Collections.Generic;
using Avalonia;
using Avalonia.Input;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Material.Icons;

namespace Mapress.Services;

public sealed class CursorService
{
    private readonly Dictionary<string, Cursor> _cursorMap = [];

    public static CursorService Current { get; } = new();

    public Cursor? Get(string key)
    {
        return _cursorMap.GetValueOrDefault(key);
    }

    public Cursor GetOrCreate(string key, MaterialIconKind kind, int size, PixelPoint hotSpot)
    {
        var cursor = Get(key);
        if (cursor is not null)
        {
            return cursor;
        }

        cursor = CreateFromIcon(kind, size, hotSpot);
        Register(key, cursor);
        return Get(key)!;
    }

    public Cursor GetOrRegister(string key, Cursor value)
    {
        var cursor = Get(key);
        if (cursor is not null)
        {
            return cursor;
        }

        Register(key, value);
        return Get(key)!;
    }

    public void Register(string key, Cursor value)
    {
        _cursorMap.Add(key, value);
    }

    public static Cursor CreateFromIcon(MaterialIconKind kind, int size, PixelPoint hotSpot)
    {
        var geometry = Geometry.Parse(MaterialIconDataProvider.GetData(kind));

        var pixelSize = new PixelSize(size, size);
        var bitmap = new RenderTargetBitmap(pixelSize, new Vector(96, 96));

        using (var context = bitmap.CreateDrawingContext())
        {
            context.DrawRectangle(Brushes.Transparent, null, new Rect(0, 0, size, size));

            var bounds = geometry.Bounds;
            var scale = Math.Min(size / bounds.Width, size / bounds.Height);
            var transform = Matrix.CreateTranslation(-bounds.X, -bounds.Y) * Matrix.CreateScale(scale, scale);

            using (context.PushTransform(transform))
            {
                context.DrawGeometry(Brushes.Black, null, geometry);
            }
        }

        return new Cursor(bitmap, hotSpot);
    }
}