using System;
using System.Numerics;

namespace Mapress.Algorithm;

public static class GeoUtils
{
    public static Vector2 GetClosestPointOnSegment(Vector2 point, Vector2 a, Vector2 b)
    {
        Vector2 segment = b - a;
        Vector2 ap = point - a;

        float lengthSquared = segment.LengthSquared();

        if (lengthSquared == 0)
        {
            return a;
        }

        float t = Vector2.Dot(ap, segment) / lengthSquared;
        t = Math.Clamp(t, 0, 1);

        return a + t * segment;
    }
}