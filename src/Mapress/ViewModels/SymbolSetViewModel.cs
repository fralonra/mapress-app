using System;
using System.ComponentModel;
using System.Reactive.Disposables.Fluent;
using Mapress.Models;
using Mapress.Services;
using ReactiveUI;
using ReactiveUI.SourceGenerators;

namespace Mapress.ViewModels;

public partial class SymbolSetViewModel : ViewModelBase
{
    public SymbolSetModel Data { get; }
    public Guid Id { get; }

    [Reactive] private string _name = string.Empty;

    public SymbolSetViewModel(Guid id)
    {
        Id = id;

        Data = SymbolSetService.Current.Get(id)!;

        Name = Data.Name;

        this.WhenAnyValue(x => x.Name)
            .Subscribe(value => Data.Name = value);

        var namePipeline = Data
            .WhenAnyValue(x => x.Name)
            .Subscribe(value => Name = value);
        this.WhenActivated(d => namePipeline.DisposeWith(d));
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
