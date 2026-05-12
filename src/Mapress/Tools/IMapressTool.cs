using Avalonia.Media.Imaging;
using Mapress.Tool;

namespace Mapress.Tools;

public interface IMapressTool : ITool
{
    bool IsActivated { get; set; }
    Bitmap Icon { get; }
    ToolKind Kind { get; }
}