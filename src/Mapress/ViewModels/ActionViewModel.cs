using Mapress.Actions;
using ReactiveUI.SourceGenerators;

namespace Mapress.ViewModels;

public partial class ActionViewModel : ViewModelBase
{
    public IAction Data { get; }

    [Reactive] private bool _isCurrent;
    [Reactive] private bool _isDone;
    [Reactive] private string _label;

    public ActionViewModel(IAction data, string label)
    {
        Data = data;
        Label = label;
    }
}