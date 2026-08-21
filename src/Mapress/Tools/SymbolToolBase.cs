using System;
using Material.Icons;

namespace Mapress.Tools;

public abstract class SymbolToolBase(
    string name,
    ToolKind kind,
    RequestedData dataFlags,
    MaterialIconKind icon,
    string toolTip
) : ToolBase(
    name,
    kind,
    dataFlags,
    icon,
    toolTip
)
{
    public ulong? SymbolId;
    public Guid? SymbolSetId
    {
        get;
        set
        {
            if (field != value)
            {
                field = value;
                SymbolId = null;
            }
        }
    }
}