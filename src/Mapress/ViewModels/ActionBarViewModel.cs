namespace Mapress.ViewModels;

public partial class ActionBarViewModel : ViewModelBase
{
    public GlobalCmdsViewModel Cmds { get; } = GlobalCmdsViewModel.Current;
}