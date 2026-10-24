using System;
using System.Collections.Generic;
using System.Numerics;
using Mapress.Common;

namespace Mapress.Brush;

public sealed class Brush : NotifyPropChanged
{
    private double _borderCircleDx;
    private double _borderCircleThreshold;

    public double Angle
    {
        get;
        set
        {
            var v = Math.Clamp(value, 0, 1);
            if (field != v)
            {
                field = v;
                OnPropChanged();
            }
        }
    } = 0;
    public double AspectRatio
    {
        get;
        set
        {
            var v = Math.Clamp(value, 0, 1);
            if (field != v)
            {
                field = v;
                OnPropChanged();
            }
        }
    } = 1;
    public double BorderRadius
    {
        get;
        set
        {
            var v = Math.Clamp(value, 0, 0.5);
            if (field != v)
            {
                field = v;

                OnBorderRadiusChanged();
                OnPropChanged();
            }
        }
    } = 0.5;
    public double Hardness
    {
        get;
        set
        {
            var v = Math.Clamp(value, 0, 1);
            if (field != v)
            {
                field = v;
                OnPropChanged();
            }
        }
    } = 1;
    public string Name
    {
        get;
        set
        {
            if (field != value)
            {
                field = value;
                OnPropChanged();
            }
        }
    } = string.Empty;
    public double Opacity
    {
        get;
        set
        {
            var v = Math.Clamp(value, 0, 1);
            if (field != v)
            {
                field = v;
                OnPropChanged();
            }
        }
    } = 1;

    public Brush()
    {
        OnBorderRadiusChanged();
    }

    public double Force(Vector2 vector)
    {
        var dx = Math.Abs(vector.X);
        var dy = Math.Abs(vector.Y);
        var borderCircleCenter = 0.5 - BorderRadius;

        if (BorderRadius > 0 && dx >= borderCircleCenter && dy >= borderCircleCenter)
        {
            var dxToBorderCircleCenter = Math.Abs(dx - borderCircleCenter);
            var dyToBorderCircleCenter = Math.Abs(dy - borderCircleCenter);
            if (dxToBorderCircleCenter * dxToBorderCircleCenter +
                dyToBorderCircleCenter * dyToBorderCircleCenter >
                BorderRadius * BorderRadius)
            {
                return 0;
            }
        }

        if (Hardness >= 1)
        {
            return Opacity;
        }

        var distance = MathF.Sqrt(dx * dx + dy * dy);
        if (distance == 0)
        {
            return Opacity;
        }

        float maxDistance;
        if (dx < borderCircleCenter || dy < borderCircleCenter)
        {
            if (dx > dy)
            {
                maxDistance = MathF.Sqrt(0.25f + dy * dy);
            }
            else
            {
                maxDistance = MathF.Sqrt(dx * dx + 0.25f);
            }
        }
        else
        {
            var dirX = dx / distance;
            var dirY = dy / distance;

            var b = 2 * (borderCircleCenter * dirX + borderCircleCenter * dirY);
            var c = 2 * borderCircleCenter * borderCircleCenter - BorderRadius * BorderRadius;
            var discriminant = b * b - 4 * c;

            maxDistance = discriminant >= 0 ?
                (-(float)b + MathF.Sqrt((float)discriminant)) * 0.5f :
                distance;
        }

        var lengthRatio = distance / maxDistance;
        if (lengthRatio < Hardness)
        {
            return Opacity;
        }

        var intensity = 1 - (lengthRatio - Hardness) / (1 - Hardness);
        return Opacity * intensity;
    }

    public double[] Thumbnail(int size)
    {
        List<double> res = [];

        var halfSize = size * 0.5;
        for (var x = 0; x < size; x++)
        {
            for (var y = 0; y < size; y++)
            {
                var dx = x - halfSize;
                var dy = y - halfSize;

                var relativePosition = new Vector2((float)(dx / size), (float)(dy / size)
                );
                res.Add(Force(relativePosition));
            }
        }

        return [.. res];
    }

    private void OnBorderRadiusChanged()
    {
        _borderCircleDx = 0.5 - BorderRadius;

        _borderCircleThreshold = Math.Sqrt(_borderCircleDx * _borderCircleDx * 2) + BorderRadius;
    }
}