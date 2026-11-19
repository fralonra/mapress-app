using System;
using System.ComponentModel;
using System.Reactive.Linq;
using Mapress.Models;
using Mapress.Services;
using ReactiveUI;
using ReactiveUI.SourceGenerators;

namespace Mapress.ViewModels;

public partial class SymbolSetViewModel : ViewModelBase
{
    public SymbolSetModel Data { get; }
    public Guid Id { get; }

    public bool IsBuiltin => Data.IsBuiltin;

    [Reactive] private bool _hasUnsavedChanges = false;
    [Reactive] private string _name = string.Empty;

    public SymbolSetViewModel(Guid id)
    {
        Id = id;

        Data = SymbolSetService.Current.Get(id)!;

        Name = Data.Name;

        this.WhenAnyValue(x => x.Name)
            .Skip(1)
            .Subscribe(value =>
            {
                Data.Name = value;
                HasUnsavedChanges = true;
            });

        var namePipeline = Data
            .WhenAnyValue(x => x.Name)
            .Skip(1)
            .Subscribe(value =>
            {
                Name = value;
                HasUnsavedChanges = true;
            });
        var symbolSetPipeline = Data
            .WhenAnyValue(x => x.SymbolsUpdatedFlag)
            .Skip(1)
            .Subscribe(_ => HasUnsavedChanges = true);

        Disposables.Add(namePipeline);
        Disposables.Add(symbolSetPipeline);
    }

    public void MarkChangesSaved()
    {
        HasUnsavedChanges = false;
    }

    private void PropChanged(object? sender, PropertyChangedEventArgs e)
    {
        switch (e.PropertyName)
        {
            case nameof(SymbolSetModel.Name):
                Name = Data.Name;
                break;
        }
    }
}
