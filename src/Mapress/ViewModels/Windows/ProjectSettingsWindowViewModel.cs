using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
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

        var service = ProjectService.Current;

        _data = service.Get(id)!;
        _data.PropertyChanged += PropChanged;

        Author = _data.Author;
        Name = _data.Name;

        this.WhenAnyValue(x => x.Author)
            .Subscribe(value => _data.Author = value);
        this.WhenAnyValue(x => x.Name)
            .Subscribe(value => _data.Name = value);

        var documentsPipeline = service.GetDocuments(id)
            .ToObservableChangeSet()
            .Transform(id => new DocumentViewModel(id)!)
            .ObserveOn(RxApp.MainThreadScheduler)
            .Bind(out _documents)
            .Subscribe();
        this.WhenActivated(d => documentsPipeline.DisposeWith(d));
    }

    private void PropChanged(object? sender, PropertyChangedEventArgs e)
    {
        switch (e.PropertyName)
        {
            case nameof(ProjectModel.Author):
                Author = _data.Author;
                break;
            case nameof(ProjectModel.Name):
                Name = _data.Name;
                break;
        }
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
