using Mapress.Tools;

namespace Mapress.Actions;

public sealed class BrushAction(
    string label,
    ToolData data
) : BrushActionBase(
    label,
    data
)
{
}