using Mapress.Tool;
using Material.Icons;

namespace Mapress.Tools;

public interface IMapressTool : ITool
{
    bool IsActivated { get; set; }
    MaterialIconKind Icon { get; }
    ToolKind Kind { get; }
}