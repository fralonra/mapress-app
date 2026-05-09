using System.ComponentModel;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Media;
using Mapress.Common;
using Mapress.Controls;
using Mapress.Services;
using Mapress.Settings;
using Mapress.ViewModels;
using ReactiveUI.SourceGenerators;

namespace Mapress.Views;

public partial class DocumentCanvas : UserControl
{
    private Cursor Cursor = Cursor.Default;

    public DocumentCanvas()
    {
        InitializeComponent();

        DataContext = new DocumentCanvasViewModel(null);

        // DrawingArea.BoundsChanged += BoundsChanged;
        // DrawingArea.CursorChanged += CursorChanged;
        // DrawingArea.ScaleChanged += ScaleChanged;

        // var project = ProjectService.Current;
        // project.PropChanged += ProjectPropChanged;
        // if (project.Document is null)
        // {
        // }
        // else
        // {
        //     SetDocument(project.Document);
        // }
    }

    protected override void OnKeyDown(KeyEventArgs e)
    {
        var handled = false;
        switch (e.Key)
        {
            case Key.Left:
                DrawingArea.TranslateX(-SettingService.Current.Settings.TranslateStep);
                handled = true;
                break;
            case Key.Right:
                DrawingArea.TranslateX(SettingService.Current.Settings.TranslateStep);
                handled = true;
                break;
            case Key.Up:
                DrawingArea.TranslateY(-SettingService.Current.Settings.TranslateStep);
                handled = true;
                break;
            case Key.Down:
                DrawingArea.TranslateY(SettingService.Current.Settings.TranslateStep);
                handled = true;
                break;
            case Key.OemMinus:
                DrawingArea.Zoom(-SettingService.Current.Settings.ZoomStep);
                handled = true;
                break;
            case Key.OemPlus:
                DrawingArea.Zoom(SettingService.Current.Settings.ZoomStep);
                handled = true;
                break;
        }

        if (handled)
        {
            DrawingArea.RequestRedraw();
            e.Handled = true;
        }
    }

    protected override void OnPointerWheelChanged(PointerWheelEventArgs e)
    {
        if (DrawingArea is null)
        {
            return;
        }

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
    }

    // private void BoundsChanged(object? sender, ValueChangedEventArgs<Rect> e)
    // {
    //     SizeControl.Width = e.Value.Width;
    //     SizeControl.Height = e.Value.Height;
    // }

    // private void CursorChanged(object? sender, ValueChangedEventArgs<Cursor> e)
    // {
    //     Serilog.Log.Debug("Cursor changed to {Cursor}", e.Value);
    //     Cursor = e.Value;
    // }


    // private void ScaleChanged(object? sender, ValueChangedEventArgs<float> e)
    // {
    //     SharedInfoService.Current.CanvasScale = e.Value;
    // }

    private void Draw()
    {
        // if (_document is not null && _backend is not null)
        // {
        //     _backend.RenderDocument(_document.Document);
        //     DrawingArea.Update(_backend.Data(), _document.Width, _document.Height);
        // }
        // DrawingArea.RequestRedraw();
    }
}