namespace Mapress.Actions;

public interface IAction
{
    void Execute();
    void Undo();
}