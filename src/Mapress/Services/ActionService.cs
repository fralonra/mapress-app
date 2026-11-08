using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Reactive.Linq;
using Mapress.Actions;
using Mapress.Common;

namespace Mapress.Services;

public sealed class ActionService : NotifyPropChanged
{
    private readonly ObservableCollection<IAction> _actions = [];
    public ReadOnlyObservableCollection<IAction> History { get; }

    public bool HasUnsavedChanges
    {
        get;
        private set
        {
            if (field != value)
            {
                field = value;
                OnPropChanged();
            }
        }
    }

    public int Count => _actions.Count;
    public int Cursor { get; private set; }

    public bool CanRedo => Count > 0 && Cursor < Count - 1;
    public bool CanUndo => Count > 0 && Cursor >= 0;

    public static ActionService? Current
    {
        get
        {
            if (WorkspaceService.Current.CurrentDocumentId is Guid id)
            {
                return DocumentService.Current.Get(id)?.Action;
            }
            return null;
        }
    }

    public ActionService()
    {
        History = new(_actions);
        Cursor = Count - 1;
    }

    public void ExecuteCommand(IAction command)
    {
        command.Execute();

        if (Cursor < Count - 1)
        {
            while (Cursor < Count - 1)
            {
                _actions.RemoveAt(Count - 1);
            }
            OnPropChanged(nameof(CanRedo));
        }

        if (_actions.ElementAtOrDefault(Cursor) != command)
        {
            _actions.Add(command);
            Cursor = Count - 1;
            OnPropChanged(nameof(Cursor));
            OnPropChanged(nameof(CanUndo));
        }

        PostAction();
    }

    public void MarkChangesSaved()
    {
        HasUnsavedChanges = false;
    }

    public void Redo()
    {
        if (!CanRedo)
        {
            return;
        }

        Cursor += 1;
        _actions.ElementAt(Cursor).Execute();

        OnPropChanged(nameof(Cursor));
        OnPropChanged(nameof(CanRedo));
        OnPropChanged(nameof(CanUndo));

        PostAction();

        ChoreographyService.MarkStaleBoundingBoxesCurrent();
        ChoreographyService.MarkStaleHighlightNodesCurrent();
        ChoreographyService.MarkStaleLineSegmentsCurrent();
    }

    public void Undo()
    {
        if (!CanUndo)
        {
            return;
        }

        _actions.ElementAt(Cursor).Undo();
        Cursor -= 1;

        OnPropChanged(nameof(Cursor));
        OnPropChanged(nameof(CanUndo));
        OnPropChanged(nameof(CanRedo));

        PostAction();

        ChoreographyService.MarkStaleBoundingBoxesCurrent();
        ChoreographyService.MarkStaleHighlightNodesCurrent();
        ChoreographyService.MarkStaleLineSegmentsCurrent();
    }

    private void PostAction()
    {
        ChoreographyService.MarkDirtyCurrent();

        HasUnsavedChanges = true;
    }
}