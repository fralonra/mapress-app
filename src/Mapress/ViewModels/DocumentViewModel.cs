using System;
using System.ComponentModel;
using Mapress.Models;
using ReactiveUI;
using ReactiveUI.SourceGenerators;

namespace Mapress.ViewModels;

public partial class DocumentViewModel : ViewModelBase
{
    private readonly DocumentModel _data;
    public DocumentModel Document => _data;

    [Reactive] private string _name;
    [Reactive] private ushort _width;
    [Reactive] private ushort _height;

    public DocumentViewModel(DocumentModel data)
    {
        _data = data;
        _data.PropChanged += PropChanged;

        Name = _data.Name;
        Width = _data.Width;
        Height = _data.Height;

        this.WhenAnyValue(x => x.Name)
            .Subscribe(value => _data.Name = value);
        this.WhenAnyValue(x => x.Width)
            .Subscribe(value => _data.Width = value);
        this.WhenAnyValue(x => x.Height)
            .Subscribe(value => _data.Height = value);
    }

    private void PropChanged(object? sender, PropertyChangedEventArgs e)
    {
        switch (e.PropertyName)
        {
            case nameof(DocumentModel.Name):
                Name = _data.Name;
                break;
        }
    }
}