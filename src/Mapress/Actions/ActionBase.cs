namespace Mapress.Actions;

public abstract class ActionBase(string label) : IAction
{
    public string Label { get; protected set; } = label;

    public abstract void Execute();

    public abstract void Undo();
}