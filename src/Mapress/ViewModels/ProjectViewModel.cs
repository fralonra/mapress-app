using ReactiveUI.SourceGenerators;

namespace Mapress.ViewModels;

public record NewProjectParameter
{
    public const string DefaultName = "Untitled";

    public string Name { get; init; } = DefaultName;
    public string? Author { get; init; }
    public NewDocumentParameter? InitialDocument { get; init; }
}

public partial class NewProjectViewModel : ViewModelBase
{
    public NewDocumentViewModel NewDocument { get; } = new();

    [Reactive] private string? _author;
    [Reactive] private string _name = NewProjectParameter.DefaultName;

    public NewProjectParameter GetParameter()
    {
        return new NewProjectParameter
        {
            Name = Name,
            Author = Author,
            InitialDocument = NewDocument.GetParameter(),
        };
    }
}