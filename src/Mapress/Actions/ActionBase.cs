using Mapress.Tools;

namespace Mapress.Actions;

public abstract class ActionBase(string label, ToolData data) : IAction
{
    protected ToolData Data { get; } = data;

    public string Label { get; protected set; } = label;

    public abstract void Execute();

    public abstract void Undo();
}