using System;
using System.Collections.Generic;
using System.Linq;
using Mapress.Actions;
using Mapress.Common;

namespace Mapress.Services;

public sealed class ActionService : NotifyPropChanged
{
    private readonly Stack<IAction> _redoStack = new();
    private readonly Stack<IAction> _undoStack = new();

    public bool CanRedo => _redoStack.Count > 0;
    public bool CanUndo => _undoStack.Count > 0;

    public static ActionService? Current
    {
        get
        {
            var project = DataNotifierService.Current.CurrentProject;
            var documentId = project?.Document;
            if (documentId is Guid id)
            {
                return DocumentService.Current.GetActions(id);
            }
            return null;
        }
    }

    public void ExecuteCommand(IAction command)
    {
        command.Execute();

        _redoStack.Clear();
        OnPropChanged(nameof(CanRedo));

        if (_undoStack.Count == 0 || _undoStack.First() != command)
        {
            _undoStack.Push(command);
            OnPropChanged(nameof(CanUndo));
        }
    }

    public void Redo()
    {
        if (!CanRedo)
        {
            return;
        }

        var command = _redoStack.Pop();
        command.Execute();
        OnPropChanged(nameof(CanRedo));

        _undoStack.Push(command);
        OnPropChanged(nameof(CanUndo));
    }

    public void Undo()
    {
        if (!CanUndo)
        {
            return;
        }

        var command = _undoStack.Pop();
        command.Undo();
        OnPropChanged(nameof(CanUndo));

        _redoStack.Push(command);
        OnPropChanged(nameof(CanRedo));
    }
}