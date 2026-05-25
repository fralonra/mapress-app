using Avalonia;
using Avalonia.Input;
using Material.Icons;

namespace Mapress.Tools;

public sealed class SelectTool : ToolBase
{
    public SelectTool() : base(
        "Select",
        ToolKind.Vector,
        RequestedData.None,
        MaterialIconKind.CursorDefault,
        "Select and move objects"
    )
    {
        CursorNeedReticle = false;
        CursorOffset = PixelPoint.Origin;
    }
}