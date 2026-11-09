using System;
using Mapress.Models;
using Mapress.Services;
using ReactiveUI;
using ReactiveUI.SourceGenerators;

namespace Mapress.ViewModels;

public record NewDocumentParameter
{
    public const string DefaultName = "Untitled Document";

    public string Name { get; init; } = DefaultName;
    public ushort Width { get; init; } = SettingService.Current.CanvasSettings.DocumentWidth;
    public ushort Height { get; init; } = SettingService.Current.CanvasSettings.DocumentHeight;
    public bool AddRasterLayer { get; init; }
    public bool AddVectorLayer { get; init; }
}

public partial class DocumentViewModel : ViewModelBase
{
    private readonly DocumentModel _data;

    public Guid Id { get; }

    [Reactive] private string _name;
    [Reactive] private ushort _width;
    [Reactive] private ushort _height;

    public DocumentViewModel(Guid id)
    {
        Id = id;

        _data = DocumentService.Current.Get(id)!;

        Name = _data.Name;
        Width = _data.Width;
        Height = _data.Height;

        this.WhenAnyValue(x => x.Name)
            .Subscribe(value => _data.Name = value);
        // this.WhenAnyValue(x => x.Width)
        //     .Subscribe(value => _data.Width = value);
        // this.WhenAnyValue(x => x.Height)
        //     .Subscribe(value => _data.Height = value);

        var namePipeline = _data
            .WhenAnyValue(x => x.Name)
            .Subscribe(value => Name = value);

        Disposables.Add(namePipeline);
    }
}

public partial class NewDocumentViewModel : ViewModelBase
{
    [Reactive] private string _name = NewDocumentParameter.DefaultName;
    [Reactive] private ushort _width = SettingService.Current.CanvasSettings.DocumentWidth;
    [Reactive] private ushort _height = SettingService.Current.CanvasSettings.DocumentHeight;
    [Reactive] private bool _addRasterLayer = true;
    [Reactive] private bool _addVectorLayer = true;

    public NewDocumentParameter GetParameter()
    {
        return new NewDocumentParameter
        {
            Name = Name,
            Width = Width,
            Height = Height,
            AddRasterLayer = AddRasterLayer,
            AddVectorLayer = AddVectorLayer,
        };
    }
}