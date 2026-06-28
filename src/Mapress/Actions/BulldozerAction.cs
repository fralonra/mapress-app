using Mapress.Tools;

namespace Mapress.Actions;

public sealed class BulldozerAction(
    string label,
    ToolData data
) : BrushActionBase(
    label,
    data
)
{
}