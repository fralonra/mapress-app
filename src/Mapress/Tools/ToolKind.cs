using System;

namespace Mapress.Tools;

[Flags]
public enum ToolKind
{
    Invalid = 0,
    Common = 1 << 0, // 0001 (1)
    Raster = 1 << 1, // 0010 (2)
    Vector = 1 << 2, // 0100 (4)

    All = Common | Raster | Vector
}
