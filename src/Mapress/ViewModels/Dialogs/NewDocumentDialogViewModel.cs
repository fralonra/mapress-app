namespace Mapress.ViewModels;

public class NewDocumentDialogViewModel : DialogViewModelBase
{
    public override string Title { get; } = "Create a New Document";

    public NewDocumentViewModel NewDocument { get; } = new();

    public NewDocumentParameter GetParameter()
    {
        return NewDocument.GetParameter();
    }
}