using Avalonia;
using Avalonia.Input;
using Mapress.Common;
using Mapress.Services;
using Mapress.Tool;
using Material.Icons;
using ReactiveUI;
using ReactiveUI.SourceGenerators;

namespace Mapress.Tools;

public abstract partial class ToolBase(
    string name,
    ToolKind kind,
    RequestedData dataFlags,
    MaterialIconKind icon,
    string toolTip
) : ReactiveObject, ITool<ToolData>
{
    public RequestedData DataFlags { get; } = dataFlags;

    public MaterialIconKind Icon { get; protected set; } = icon;

    public PixelPoint CursorOffset { get; protected set; } = new(12, 12);
    public bool CursorNeedReticle { get; protected set; } = true;
    public int CursorSize { get; protected set; } = 24;

    public ToolKind Kind { get; } = kind;

    public string Name { get; } = name;
    public string ToolTip { get; } = toolTip;

    public bool DisplayLineSegments { get; protected set; } = false;

    public virtual string CursorKey => Name;
    public virtual string DetailedTip => ToolTip;

    [Reactive] private MaterialIconKind _cursor = icon;
    [Reactive] private bool _isActivated;
    [Reactive] private bool _isVisible;

    public virtual void OnActivated()
    {
        SharedInfoService.Current.SetTip(DetailedTip);
    }

    public virtual void OnDeactivated()
    {
        SharedInfoService.Current.SetTip(null);
    }

    public virtual void OnKeyDown(Key key, KeyModifiers modifiers, ToolData data) { }

    public virtual void OnKeyUp(Key key, KeyModifiers modifiers, ToolData data) { }

    public virtual void OnMotion(PaperPointerEventArgs e, ToolData data) { }

    public virtual void OnPointerDown(PaperPointerEventArgs en, ToolData data) { }

    public virtual void OnPointerEnter(Point position, ToolData data) { }

    public virtual void OnPointerUp(PaperPointerEventArgs e, ToolData data) { }
}