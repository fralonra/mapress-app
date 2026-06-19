using System;
using System.Collections.ObjectModel;
using System.Reactive.Disposables.Fluent;
using System.Reactive.Linq;
using DynamicData;
using DynamicData.Binding;
using Mapress.Models;
using Mapress.Services;
using ReactiveUI;
using ReactiveUI.SourceGenerators;

namespace Mapress.ViewModels.Windows;

public partial class ProjectSettingsWindowViewModel : ViewModelBase
{
    private readonly ProjectModel _data;

    public Guid Id { get; }

    private readonly ReadOnlyObservableCollection<DocumentViewModel> _documents;
    public ReadOnlyObservableCollection<DocumentViewModel> Documents => _documents;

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
        var documentsPipeline = ProjectService.Current.GetDocuments(id)
            .ToObservableChangeSet()
            .Transform(id => new DocumentViewModel(id)!)
            .ObserveOn(RxApp.MainThreadScheduler)
            .Bind(out _documents)
            .Subscribe();
        var namePipeline = _data
            .WhenAnyValue(x => x.Name)
            .Subscribe(value => Name = value);
        this.WhenActivated(d =>
        {
            authorPipeline.DisposeWith(d);
            documentsPipeline.DisposeWith(d);
            namePipeline.DisposeWith(d);
        });
    }

    [ReactiveCommand]
    private void Confirm()
    {
    }

    [ReactiveCommand]
    private void EditDocument(DocumentViewModel document)
    {
        // _data.Document = document.Id;
        WorkspaceService.Current.OpenDocument(document.Id);
    }

    [ReactiveCommand]
    private void NewDocument()
    {
        ProjectService.Current.NewDocument(Id);
    }

    [ReactiveCommand]
    private void RemoveDocument(DocumentViewModel document)
    {
        ProjectService.Current.RemoveDocument(Id, document.Id);
    }
}
