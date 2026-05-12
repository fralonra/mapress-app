using System;
using System.ComponentModel;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Mapress.Common;
using Mapress.Controls;
using Mapress.Services;
using Mapress.Tools;

namespace Mapress.Views;

public partial class DocumentCanvas : UserControl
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

            var document = DocumentService.Current.Get(id)!;

            _width = document.Width;
            _height = document.Height;

            DrawingArea.SetPaperSize(_width, _height);

            DrawingArea.BoundsChanged += BoundsChanged;
            DrawingArea.ScaleChanged += ScaleChanged;

            _backend = new BackendService(_width, _height);

            Draw();
        }

        ToolService.Current.PropChanged += ToolPropChanged;
    }

    protected override void OnKeyDown(KeyEventArgs e)
    {
        switch (e.Key)
        {
            case Key.Left:
                DrawingArea.TranslateX(-SettingService.Current.Settings.TranslateStep);
                e.Handled = true;
                break;
            case Key.Right:
                DrawingArea.TranslateX(SettingService.Current.Settings.TranslateStep);
                e.Handled = true;
                break;
            case Key.Up:
                DrawingArea.TranslateY(-SettingService.Current.Settings.TranslateStep);
                e.Handled = true;
                break;
            case Key.Down:
                DrawingArea.TranslateY(SettingService.Current.Settings.TranslateStep);
                e.Handled = true;
                break;
            case Key.OemMinus:
                DrawingArea.Zoom(-SettingService.Current.Settings.ZoomStep);
                e.Handled = true;
                break;
            case Key.OemPlus:
                DrawingArea.Zoom(SettingService.Current.Settings.ZoomStep);
                e.Handled = true;
                break;
        }

        if (e.Handled)
        {
            DrawingArea.RequestRedraw();
        }
    }

    protected override void OnPointerWheelChanged(PointerWheelEventArgs e)
    {
        if (e.Delta.Y != 0 && e.KeyModifiers.HasFlag(KeyModifiers.Control))
        {
            DrawingArea.Zoom(e.Delta.Y * SettingService.Current.Settings.ZoomStep);
            DrawingArea.RequestRedraw();
            e.Handled = true;
        }
    }

    protected override void OnSizeChanged(SizeChangedEventArgs e)
    {
        DrawingArea.SetViewportBounds(Bounds);
        DrawingArea.RequestRedraw();
    }

    private void BoundsChanged(object? sender, ValueChangedEventArgs<Rect> e)
    {
        SizeControl.Width = e.Value.Width;
        SizeControl.Height = e.Value.Height;
    }

    private void ScaleChanged(object? sender, ValueChangedEventArgs<float> e)
    {
        SharedInfoService.Current.CanvasScale = e.Value;
    }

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