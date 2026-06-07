using Mapress.Tools;

namespace Mapress.Actions;

public sealed class SculptAction(string label,
    ToolData data
) : BrushActionBase(
    label,
    data
)
{
}