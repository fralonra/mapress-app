using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Reactive.Disposables.Fluent;
using Avalonia.Media;
using Mapress.Models;
using Mapress.Services;
using ReactiveUI;
using ReactiveUI.SourceGenerators;

namespace Mapress.ViewModels;

public partial class SymbolSetViewModel : ViewModelBase
{
    private readonly SymbolSetModel _data;

    public Guid Id { get; }

    private readonly ObservableCollection<SymbolViewModel> _symbols;
    public ReadOnlyObservableCollection<SymbolViewModel> Symbols { get; private set; }

    [Reactive] private string _name = string.Empty;

    public SymbolSetViewModel(Guid id)
    {
        Id = id;

        _data = SymbolSetService.Current.Get(id)!;

        Name = _data.Name;

        _symbols = new ObservableCollection<SymbolViewModel>(
            _data.Symbols().Select(x => new SymbolViewModel(x))
        );
        Symbols = new(_symbols);

        this.WhenAnyValue(x => x.Name)
            .Subscribe(value => _data.Name = value);

        var namePipeline = _data
            .WhenAnyValue(x => x.Name)
            .Subscribe(value => Name = value);
        this.WhenActivated(d => namePipeline.DisposeWith(d));
    }

    private void PropChanged(object? sender, PropertyChangedEventArgs e)
    {
        switch (e.PropertyName)
        {
            case nameof(SymbolSetModel.Name):
                Name = _data.Name;
                break;
        }
    }
}

public partial class SymbolViewModel : ViewModelBase
{
    private readonly SymbolModel _data;

    [Reactive] private string _desc;
    [Reactive] private IImage? _thumbnail;

    public SymbolViewModel(SymbolModel data)
    {
        _data = data;

        Desc = _data.Desc;
        Thumbnail = _data.Thumbnail;

        this.WhenAnyValue(x => x.Desc)
            .Subscribe(value => _data.Desc = value);
    }
}