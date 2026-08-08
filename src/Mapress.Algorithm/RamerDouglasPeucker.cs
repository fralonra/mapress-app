using System;
using System.Collections.Generic;
using System.Linq;

namespace Mapress.Algorithm;

public static class RamerDouglasPeucker
{
    public static List<(double, double)>? Simplify(ReadOnlySpan<(double, double)> points, double epsilon)
    {
        if (points.Length < 3)
        {
            return null;
        }

        var keepFlags = new bool[points.Length];

        keepFlags[0] = true;
        keepFlags[points.Length - 1] = true;

        FlagPoints(points, keepFlags, 0, points.Length - 1, epsilon);

        if (keepFlags.All(keep => keep))
        {
            return null;
        }

        var simplified = new List<(double, double)>();
        for (int i = 0; i < points.Length; i++)
        {
            if (keepFlags[i])
            {
                simplified.Add(points[i]);
            }
        }

        return simplified;
    }

    private static void FlagPoints(ReadOnlySpan<(double, double)> points, bool[] keepFlags, int first, int last, double epsilon)
    {
        if (first + 1 >= last)
        {
            return;
        }

        double maxDistance = 0;
        int indexFarthest = 0;

        (double, double) start = points[first];
        (double, double) end = points[last];

        for (int i = first + 1; i < last; i++)
        {
            double distance = PerpendicularDistance(points[i], start, end);
            if (distance > maxDistance)
            {
                maxDistance = distance;
                indexFarthest = i;
            }
        }

        if (maxDistance > epsilon)
        {
            keepFlags[indexFarthest] = true;

            FlagPoints(points, keepFlags, first, indexFarthest, epsilon);
            FlagPoints(points, keepFlags, indexFarthest, last, epsilon);
        }
    }

    private static double PerpendicularDistance((double, double) pt, (double, double) lineStart, (double, double) lineEnd)
    {
        double dx = lineEnd.Item1 - lineStart.Item1;
        double dy = lineEnd.Item2 - lineStart.Item2;

        if (Math.Abs(dx) < double.Epsilon && Math.Abs(dy) < double.Epsilon)
        {
            return Math.Sqrt(Math.Pow(pt.Item1 - lineStart.Item1, 2) + Math.Pow(pt.Item2 - lineStart.Item2, 2));
        }

        double area = Math.Abs(dy * pt.Item1 - dx * pt.Item2 + lineEnd.Item1 * lineStart.Item2 - lineEnd.Item2 * lineStart.Item1);
        double bottom = Math.Sqrt(dx * dx + dy * dy);

        return area / bottom;
    }
}
