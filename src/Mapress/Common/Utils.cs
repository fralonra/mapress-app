using System;
using Avalonia.Media;

namespace Mapress.Common;

public static class Utils
{
    public static Span<double> GenerateSpan(Backend.VecRaw raw)
    {
        unsafe
        {
            byte* ptr = (byte*)raw.Addr;
            int length = (int)raw.Len;

            return new Span<double>(ptr, length);
        }
    }

    public static Backend.Color ToBackendColor(Color color)
    {
        return new Backend.Color(color.R, color.G, color.B, color.A);
    }

    public static Color ToColor(Backend.Color color)
    {
        return new Color(color.A, color.R, color.G, color.B);
    }
}