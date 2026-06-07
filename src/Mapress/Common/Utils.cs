using System;
using Mapress.Backend;

namespace Mapress.Common;

public static class Utils
{
    public static Span<double> GenerateSpan(VecRaw raw)
    {
        unsafe
        {
            byte* ptr = (byte*)raw.addr;
            int length = (int)raw.len;

            return new Span<double>(ptr, length);
        }
    }
}