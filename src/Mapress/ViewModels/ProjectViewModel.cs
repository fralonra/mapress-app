using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Reactive.Linq;
using DynamicData;
using DynamicData.Binding;
using Mapress.Models;
using Mapress.Services;
using ReactiveUI;
using ReactiveUI.SourceGenerators;

namespace Mapress.ViewModels;

public partial class ProjectViewModel : ViewModelBase
{
    private readonly ProjectModel _data;

    [Reactive] private string _author;
    [Reactive] private string _name;

    private readonly ReadOnlyObservableCollection<DocumentViewModel> _documents;
    public ReadOnlyObservableCollection<DocumentViewModel> Documents => _documents;

    public ProjectViewModel(ProjectModel data)
    {
        _data = data;
        _data.PropChanged += PropChanged;

        Author = _data.Author;
        Name = _data.Name;

        this.WhenAnyValue(x => x.Author)
            .Subscribe(value => _data.Author = value);
        this.WhenAnyValue(x => x.Name)
            .Subscribe(value => _data.Name = value);
        _data.Documents
            .ToObservableChangeSet()
            .Transform(document => new DocumentViewModel(document))
            .ObserveOn(RxApp.MainThreadScheduler)
            .Bind(out _documents)
            .Subscribe();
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
    private void EditDocument(DocumentViewModel document)
    {
        _data.Document = document.Document;
        NavigationService<ViewModelBase>.Current.NavigateTo(MainWindowTabId.Canvas);
    }

    [ReactiveCommand]
    private void NewDocument()
    {
        ProjectService.NewDocument(_data);
    }

    [ReactiveCommand]
    private void RemoveDocument(DocumentViewModel document)
    {
        ProjectService.RemoveDocument(_data, Documents.IndexOf(document));
    }
}