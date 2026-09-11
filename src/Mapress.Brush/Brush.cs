using System;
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
        var intensity = 1 - Hardness * lengthRatio;
        return Opacity * intensity;
    }

    private void OnBorderRadiusChanged()
    {
        _borderCircleDx = 0.5 - BorderRadius;

        _borderCircleThreshold = Math.Sqrt(_borderCircleDx * _borderCircleDx * 2) + BorderRadius;
    }
}