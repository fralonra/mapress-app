using System;
using Avalonia.Input;
using Mapress.Services;
using ReactiveUI.SourceGenerators;

namespace Mapress.ViewModels;

public partial class DocumentCanvasViewModel : ViewModelBase
{
    private readonly BackendService _backend;

    public Guid Id { get; }

    [Reactive] private ushort _paperWidth;
    [Reactive] private ushort _paperHeight;

    public DocumentCanvasViewModel(Guid id)
    {
        Id = id;

        var data = DocumentService.Current.Get(id)!;
        PaperWidth = data.Width;
        PaperHeight = data.Height;

        _backend = new BackendService(PaperWidth, PaperHeight);
    }

    public byte[] Render()
    {
        _backend.RenderDocument(Id);
        return _backend.Data();
    }
}