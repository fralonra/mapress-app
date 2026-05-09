using System;
using System.ComponentModel;
using Avalonia;
using Avalonia.Input;
using Mapress.Common;
using Mapress.Services;
using Mapress.Settings;
using ReactiveUI;
using ReactiveUI.SourceGenerators;

namespace Mapress.ViewModels;

public partial class DocumentCanvasViewModel : ViewModelBase
{
    private BackendService? _backend;

    private DocumentViewModel? _data;

    [Reactive] private Cursor _cursor = Cursor.Default;
    [Reactive] private double _canvasWidth;
    [Reactive] private double _canvasHeight;
    [Reactive] private ushort _paperWidth;
    [Reactive] private ushort _paperHeight;

    public DocumentCanvasViewModel(DocumentViewModel data)
    {
        _data = data;

        // var project = ProjectService.Current;
        // project.PropChanged += ProjectPropChanged;
        // if (project.Document is null)
        // {
        // }
        // else
        // {
        //     SetDocument(project.Document);
        // }

        // if (doc is null)
        // {
        //     _data = null;
        //     PaperWidth = 0;
        //     PaperHeight = 0;
        //     _backend = new BackendService(DefaultValues.DocumentWidth, DefaultValues.DocumentHeight);
        // }
        // else
        // {
        PaperWidth = _data.Width;
        PaperHeight = _data.Height;
        _backend = new BackendService(_data.Width, _data.Height);
        // }
    }

    private void DrawingAreaBoundsChanged(object sender, ValueChangedEventArgs<Rect> e)
    {
        CanvasWidth = e.Value.Width;
        CanvasHeight = e.Value.Height;
    }

    private void DrawingAreaCursorChanged(object sender, ValueChangedEventArgs<Cursor> e)
    {
        Serilog.Log.Debug("Cursor changed to {Cursor}", e.Value);
        Cursor = e.Value;
    }

    private void DrawingAreaScaleChanged(object sender, ValueChangedEventArgs<float> e)
    {
        SharedInfoService.Current.CanvasScale = e.Value;
    }

    // private void ProjectPropChanged(object? sender, PropertyChangedEventArgs e)
    // {
    //     switch (e.PropertyName)
    //     {
    //         case nameof(ProjectService.Document):
    //             SetDocument(ProjectService.Current.Document);
    //             break;
    //     }
    // }

    private void Draw()
    {
        if (_data is not null && _backend is not null)
        {
            _backend.RenderDocument(_data.Document);
        }
    }

    // private void SetDocument(DocumentService? doc)
    // {
    //     if (doc is null)
    //     {
    //         _data = null;
    //         PaperWidth = 0;
    //         PaperHeight = 0;
    //         _backend = new BackendService(DefaultValues.DocumentWidth, DefaultValues.DocumentHeight);
    //     }
    //     else
    //     {
    //         _data = new DocumentViewModel(doc);
    //         PaperWidth = _data.Width;
    //         PaperHeight = _data.Height;
    //         _backend = new BackendService(_data.Width, _data.Height);
    //     }
    //     Draw();
    // }
}