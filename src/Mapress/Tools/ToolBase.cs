using Avalonia;
using Avalonia.Input;
using Mapress.Tool;
using Material.Icons;
using ReactiveUI;
using ReactiveUI.SourceGenerators;

namespace Mapress.Tools;

public abstract partial class ToolBase(
    string name,
    ToolKind kind,
    MaterialIconKind icon,
    string toolTip
) : ReactiveObject, ITool
{
    public MaterialIconKind Icon { get; set; } = icon;
    public ToolKind Kind { get; } = kind;
    public string Name { get; } = name;
    public string ToolTip { get; } = toolTip;

    [Reactive]
    private bool _isActivated;

    public virtual void OnActivated() { }

    public virtual void OnKeyDown(Key key, KeyModifiers modifiers) { }

    public virtual void OnMotion(Vector position) { }

    public virtual void OnPointerDown(Vector position) { }

    public virtual void OnPointerUp(Vector position) { }
}