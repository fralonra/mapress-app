namespace Mapress.ViewModels;

public partial class EditorWindowViewModel : ViewModelBase
{
    public GlobalCmdsViewModel Cmds { get; } = GlobalCmdsViewModel.Current;
    public CanvasContextMenuViewModel CtxMenu { get; } = new();
}
