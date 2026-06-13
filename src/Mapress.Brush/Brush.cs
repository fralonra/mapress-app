using System;
using System.Numerics;
using Mapress.Common;

namespace Mapress.Brush;

public sealed class Brush : NotifyPropChanged
{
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

    public double Force(Vector2 vector)
    {
        var dx = Math.Abs(vector.X);
        var dy = Math.Abs(vector.Y);

        var borderCircleDx = 0.5 - BorderRadius;
        var borderCircleDistance = Math.Sqrt(borderCircleDx * borderCircleDx + borderCircleDx * borderCircleDx);

        var distance = Math.Sqrt(dx * dx + dy * dy);
        if (dx > borderCircleDx && dy > borderCircleDx && distance > borderCircleDistance + BorderRadius)
        {
            return 0;
        }

        var lengthRatio = distance / 0.5;
        var intensity = 1 - Hardness * lengthRatio;
        return Opacity * intensity;
    }
}