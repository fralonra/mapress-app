using Avalonia;

namespace Mapress.Tool;

public abstract class AuxiliaryPrimitive
{
}

public sealed class AuxiliaryLine(Point[] data) : AuxiliaryPrimitive
{
    public Point[] Data => data;
}

public sealed class AuxiliaryLineDash(Point[] data) : AuxiliaryPrimitive
{
    public Point[] Data => data;
}

public sealed class AuxiliaryRect(Rect data) : AuxiliaryPrimitive
{
    public Rect Data => data;
}

public sealed class AuxiliaryRectDash(Rect data) : AuxiliaryPrimitive
{
    public Rect Data => data;
}

public sealed class AuxiliaryRectSolid(Rect data) : AuxiliaryPrimitive
{
    public Rect Data => data;
}