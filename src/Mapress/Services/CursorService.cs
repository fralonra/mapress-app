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

    private CursorService() { }

    public Cursor? Get(string key)
    {
        return _cursorMap.GetValueOrDefault(key);
    }

    public Cursor GetOrCreate(string key, MaterialIconKind kind, int size, bool reticle, PixelPoint offset)
    {
        var cursor = Get(key);
        if (cursor is not null)
        {
            return cursor;
        }

        cursor = CreateFromIcon(kind, size, reticle, offset);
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
        _cursorMap[key] = value;
    }

    public static Cursor CreateFromIcon(MaterialIconKind kind, int size, bool reticle, PixelPoint offset)
    {
        var reticleSize = 16;

        PixelSize pixelSize;
        if (reticle)
        {
            pixelSize = new PixelSize(reticleSize / 2 + size + offset.X, reticleSize / 2 + size + offset.Y);
        }
        else
        {
            pixelSize = new PixelSize(size, size);
        }
        var bitmap = new RenderTargetBitmap(pixelSize, new Vector(96, 96));

        using (var context = bitmap.CreateDrawingContext())
        {
            if (reticle)
            {
                var geometry = Geometry.Parse(MaterialIconDataProvider.GetData(MaterialIconKind.Plus));
                var bounds = geometry.Bounds;
                var scale = Math.Min(reticleSize / bounds.Width, reticleSize / bounds.Height);
                using (context.PushTransform(
                    Matrix.CreateTranslation(-bounds.X, -bounds.Y) *
                    Matrix.CreateScale(scale, scale)
                ))
                {
                    context.DrawGeometry(Brushes.Black, null, geometry);
                }
            }

            {
                var geometry = Geometry.Parse(MaterialIconDataProvider.GetData(kind));
                var bounds = geometry.Bounds;
                var xPosition = -bounds.X;
                var yPosition = -bounds.Y;
                if (reticle)
                {
                    xPosition += offset.X;
                    yPosition += offset.Y;
                }
                var scale = Math.Min(size / bounds.Width, size / bounds.Height);
                using (context.PushTransform(
                    Matrix.CreateTranslation(xPosition, yPosition) *
                    Matrix.CreateScale(scale, scale)
                ))
                {
                    context.DrawGeometry(Brushes.Black, null, geometry);
                }
            }
        }

        PixelPoint hotSpot;
        if (reticle)
        {
            hotSpot = new PixelPoint(reticleSize / 2, reticleSize / 2);
        }
        else
        {
            hotSpot = new PixelPoint(-offset.X, -offset.Y);
        }

        return new Cursor(bitmap, hotSpot);
    }
}