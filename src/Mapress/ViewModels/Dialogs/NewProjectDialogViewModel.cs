namespace Mapress.ViewModels;

public partial class NewProjectDialogViewModel : DialogViewModelBase
{
    public override string Title { get; } = "Create a New Project";

    public NewProjectViewModel NewProject { get; } = new();

    public NewProjectParameter GetParameter()
    {
        return NewProject.GetParameter();
    }
}