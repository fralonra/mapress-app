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

    //     public double Force(Vector2 vector)
    //     {
    //         // 1. Handle rotation (Angle)
    //         var cos = Math.Cos(-Angle);
    //         var sin = Math.Sin(-Angle);
    //         var localX = vector.X * cos - vector.Y * sin;
    //         var localY = vector.X * sin + vector.Y * cos;

    //         // 2. Handle Aspect Ratio (scales the height of the rectangle)
    //         var halfWidth = Size * 0.5;
    //         var halfHeight = Size * AspectRatio * 0.5;

    //         // Clamp BorderRadius so it doesn't exceed half of the smallest dimension
    //         var maxAllowedRadius = Math.Min(halfWidth, halfHeight);
    //         var r = Math.Clamp(BorderRadius * Size, 0, maxAllowedRadius);

    //         // 3. Transform to the positive quadrant (Symmetry allows us to check just one corner)
    //         var posX = Math.Abs(localX);
    //         var posY = Math.Abs(localY);

    //         // 4. Determine if we are outside the basic bounding box
    //         if (posX > halfWidth || posY > halfHeight)
    //         {
    //             return 0;
    //         }

    //         // 5. Calculate distance for the Rounded Corners
    //         // We find the center of the inner corner circle
    //         var innerCornerX = halfWidth - r;
    //         var innerCornerY = halfHeight - r;

    //         double distanceToEdge;

    //         if (posX > innerCornerX && posY > innerCornerY)
    //         {
    //             // We are inside the corner zone! Calculate distance from the corner circle's center
    //             var dx = posX - innerCornerX;
    //             var dy = posY - innerCornerY;
    //             var distanceFromCornerCenter = Math.Sqrt(dx * dx + dy * dy);

    //             if (distanceFromCornerCenter > r)
    //             {
    //                 return 0; // Outside the curved corner boundary
    //             }

    //             // In the corner, the "edge" is determined by how far we are along the circle's radius
    //             distanceToEdge = distanceFromCornerCenter / r;
    //         }
    //         else
    //         {
    //             // We are in the flat/straight edges or the center core of the rectangle
    //             // Normalize distance based on whichever axis is closer to its respective edge
    //             var distX = posX / halfWidth;
    //             var distY = posY / halfHeight;
    //             distanceToEdge = Math.Max(distX, distY);
    //         }

    //         // 6. Apply Hardness Falloff
    //         // If distanceToEdge is 0, it's the dead center. If 1, it's the exact outer edge.
    //         double intensity = 1;
    //         if (distanceToEdge > Hardness)
    //         {
    //             if (Hardness >= 1)
    //             {
    //                 intensity = 0;
    //             }
    //             else
    //             {
    //                 // Smooth falloff from the hardness threshold out to the edge
    //                 intensity = 1 - ((distanceToEdge - Hardness) / (1 - Hardness));
    //             }
    //         }

    //         // 7. Factor in global Opacity
    //         return Math.Clamp(intensity, 0, 1) * Opacity;
    //     }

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

        var hardness = Hardness * 0.5;
        // if (distance < hardness)
        // {
        //     return Opacity;
        // }

        var lengthRatio = Math.Max(dx, dy) / 0.5;
        var intensity = (1 - hardness) * lengthRatio;
        return Opacity * intensity;
    }
}