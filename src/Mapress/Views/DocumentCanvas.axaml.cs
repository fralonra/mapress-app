using System;
using System.ComponentModel;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Mapress.Common;
using Mapress.Controls;
using Mapress.Services;
using Mapress.Tools;
using Mapress.ViewModels;
using ReactiveUI.Avalonia;

namespace Mapress.Views;

public partial class DocumentCanvas : ReactiveUserControl<DocumentCanvasViewModel>
{
    private readonly BackendService? _backend;
    private readonly Guid? _documentId;

    private readonly ushort _width;
    private readonly ushort _height;

    public DocumentCanvas()
    {
        InitializeComponent();

        var projectId = WorkspaceService.Current.GetCurrentProjectIdOrSetNew();
        var service = ProjectService.Current;
        var project = service.Get(projectId)!;
        var documentId = project.Document ?? service.NewDocumentAndSetCurrent(projectId);

        if (documentId is Guid id)
        {
            _documentId = id;
            ViewModel = new DocumentCanvasViewModel(id);

            var document = DocumentService.Current.Get(id)!;

            _width = document.Width;
            _height = document.Height;

            // ViewModel?.SetPaperSize(_width, _height);

            // DrawingArea.BoundsChanged += DrawingAreaBoundsChanged;
            // DrawingArea.ScaleChanged += DrawingAreaScaleChanged;
            DrawingArea.KeyDown += DrawingAreaKeyDown;
            DrawingArea.PointerDown += DrawingAreaPointerDown;
            DrawingArea.PointerReleased += DrawingAreaPointerReleased;
            DrawingArea.PointerWheelChanged += DrawingAreaPointerWheelChanged;

            _backend = new BackendService(_width, _height);

            Draw();
        }

        ToolService.Current.PropChanged += ToolPropChanged;
    }

    protected override void OnSizeChanged(SizeChangedEventArgs e)
    {
        ViewModel?.SetViewport(Bounds);
    }

    // private void DrawingAreaBoundsChanged(object? sender, ValueChangedEventArgs<Rect> e)
    // {
    //     SizeControl.Width = e.Value.Width;
    //     SizeControl.Height = e.Value.Height;
    // }

    private void DrawingAreaKeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyModifiers.HasFlag(KeyModifiers.None))
        {
            switch (e.Key)
            {
                case Key.Left:
                    ViewModel?.TranslateX(-SettingService.Current.Settings.TranslateStep);
                    e.Handled = true;
                    break;
                case Key.Right:
                    ViewModel?.TranslateX(SettingService.Current.Settings.TranslateStep);
                    e.Handled = true;
                    break;
                case Key.Up:
                    ViewModel?.TranslateY(-SettingService.Current.Settings.TranslateStep);
                    e.Handled = true;
                    break;
                case Key.Down:
                    ViewModel?.TranslateY(SettingService.Current.Settings.TranslateStep);
                    e.Handled = true;
                    break;
                case Key.OemMinus:
                    ViewModel?.Zoom(-SettingService.Current.Settings.ZoomStep);
                    e.Handled = true;
                    break;
                case Key.OemPlus:
                    ViewModel?.Zoom(SettingService.Current.Settings.ZoomStep);
                    e.Handled = true;
                    break;
            }
        }

        if (e.Handled)
        {
            return;
        }

        if (ToolService.Current.Tool is ToolBase tool)
        {
            tool.OnKeyDown(e.Key, e.KeyModifiers);
            e.Handled = true;
        }
    }

    private void DrawingAreaPointerDown(object? sender, PointerEventArgs e)
    {

    }

    private void DrawingAreaPointerReleased(object? sender, PointerEventArgs e)
    {
    }

    private void DrawingAreaPointerWheelChanged(object? sender, PointerWheelEventArgs e)
    {
        if (e.Delta.Y != 0 && e.KeyModifiers.HasFlag(KeyModifiers.Control))
        {
            ViewModel?.Zoom(e.Delta.Y * SettingService.Current.Settings.ZoomStep);
            e.Handled = true;
        }
    }

    // private void DrawingAreaScaleChanged(object? sender, ValueChangedEventArgs<double> e)
    // {
    //     SharedInfoService.Current.CanvasScale = e.Value;
    // }

    private void ToolPropChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(ToolService.Tool))
        {
            if (ToolService.Current.Tool is ToolBase tool)
            {
                var cursor = CursorService.Current.Get(tool.Name);
                if (cursor is null)
                {
                    cursor = CursorService.CreateFromIcon(tool.Icon, 24, PixelPoint.Origin);
                    CursorService.Current.Register(tool.Name, cursor);
                }

                DrawingArea.Cursor = cursor;
            }
            else
            {
                DrawingArea.Cursor = Cursor.Default;
            }
        }
    }

    private void Draw()
    {
        if (_backend is not null && _documentId is Guid id)
        {
            _backend.RenderDocument(id);
            DrawingArea.Update(_backend.Data(), _width, _height);
        }
        DrawingArea.RequestRedraw();
    }
}