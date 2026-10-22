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
        var distance = MathF.Sqrt(dx * dx + dy * dy);

        if (dx > _borderCircleDx && dy > _borderCircleDx && distance > _borderCircleThreshold)
        {
            return 0;
        }

        var lengthRatio = distance / 0.5;
        if (lengthRatio > Hardness)
        {
            var intensity = 1 - (lengthRatio - Hardness) / (1 - Hardness);
            return Opacity * intensity;
        }

        return 1;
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