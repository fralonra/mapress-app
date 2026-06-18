using System;

namespace Mapress.Tools;

[Flags]
public enum RequestedData
{
    None = 0,
    Canvas = 1 << 0,  // 00001 (1)
    RasterR = 1 << 1, // 00010 (2)
    RasterW = 1 << 2, // 00100 (4)
    VectorR = 1 << 3, // 01000 (8)
    VectorW = 1 << 4, // 10000 (16)

    Raster = RasterR | RasterW,
    Vector = VectorR | VectorW
}