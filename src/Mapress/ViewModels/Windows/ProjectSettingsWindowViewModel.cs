using System;
using System.Reactive;
using System.Reactive.Linq;
using System.Threading.Tasks;
using Mapress.Models;
using Mapress.Services;
using ReactiveUI;
using ReactiveUI.SourceGenerators;

namespace Mapress.ViewModels;

public partial class ProjectSettingsWindowViewModel : ViewModelBase
{
    private readonly ProjectModel _data;

    public Interaction<Unit, Unit> CloseInteraction { get; } = new();

    public Guid Id { get; }

    [Reactive] private string? _author;
    [Reactive] private string _name;

    public ProjectSettingsWindowViewModel(Guid id)
    {
        Id = id;

        _data = ProjectService.Current.Get(id)!;

        Author = _data.Author;
        Name = _data.Name;

        this.WhenAnyValue(x => x.Author)
            .Subscribe(value => _data.Author = value);
        this.WhenAnyValue(x => x.Name)
            .Subscribe(value => _data.Name = value);

        var authorPipeline = _data
            .WhenAnyValue(x => x.Author)
            .Subscribe(value => Author = value);
        var namePipeline = _data
            .WhenAnyValue(x => x.Name)
            .Subscribe(value => Name = value);

        Disposables.Add(authorPipeline);
        Disposables.Add(namePipeline);
    }

    [ReactiveCommand]
    private async Task CloseAsync() => await CloseInteraction.Handle(Unit.Default);
}
