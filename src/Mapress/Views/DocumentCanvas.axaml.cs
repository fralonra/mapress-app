using System;
using System.Reactive.Disposables.Fluent;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Mapress.Common;
using Mapress.Controls;
using Mapress.Services;
using Mapress.ViewModels;
using ReactiveUI;
using ReactiveUI.Avalonia;

namespace Mapress.Views;

public partial class DocumentCanvas : ReactiveUserControl<DocumentCanvasViewModel>
{
    public DocumentCanvas()
    {
        InitializeComponent();

        DrawingArea.KeyDown += DrawingAreaKeyDown;
        DrawingArea.KeyUp += DrawingAreaKeyUp;
        DrawingArea.PaperPointerDown += DrawingAreaPaperPointerDown;
        DrawingArea.PaperPointerMove += DrawingAreaPaperPointerMove;
        DrawingArea.PaperPointerUp += DrawingAreaPaperPointerUp;
        DrawingArea.PointerEntered += DrawingAreaPointerEntered;
        DrawingArea.PointerWheelChanged += DrawingAreaPointerWheelChanged;
        DrawingArea.ScaleChanged += DrawingAreaScaleChanged;

        // ScrollViwer.ScrollChanged += ScrollViewerScrolled;
        // ScrollBarH.Scroll += ScrollBarHScrolled;
        // ScrollBarV.Scroll += ScrollBarVScrolled;

        // ScrollViewer.GetObservable(ScrollViewer.OffsetProperty)
        //     .Subscribe(offset =>
        //     {
        //         // Serilog.Log.Debug($"scroll {offset}");

        //         ViewModel?.TranslateToPortion(new Vector(
        //             offset.X / ScrollViewer.Extent.Width,
        //             offset.Y / ScrollViewer.Extent.Height
        //         ));
        //     });

        var documentPipeline = WorkspaceService.Current
            .WhenAnyValue(x => x.CurrentDocumentId)
            .Subscribe(SetDocument);
        var projectPipeline = WorkspaceService.Current
            .WhenAnyValue(x => x.CurrentProjectId)
            .Subscribe(SetProject);
        var redrawPipeline = CanvasService.Current
            .WhenAnyValue(x => x.RedrawFlag)
            .Subscribe(_ => Redraw());
        this.WhenActivated(d =>
        {
            documentPipeline.DisposeWith(d);
            projectPipeline.DisposeWith(d);
            redrawPipeline.DisposeWith(d);
        });
    }

    protected override void OnSizeChanged(SizeChangedEventArgs e)
    {
        ViewModel?.SetViewport(DrawingArea.Bounds);
    }

    private void DrawingAreaKeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyModifiers.HasFlag(KeyModifiers.None))
        {
            switch (e.Key)
            {
                case Key.Left:
                    ViewModel?.TranslateStep(
                        -SettingService.Current.AppSettings.TranslateStep,
                        0
                    );
                    e.Handled = true;
                    break;
                case Key.Right:
                    ViewModel?.TranslateStep(
                        SettingService.Current.AppSettings.TranslateStep,
                        0
                    );
                    e.Handled = true;
                    break;
                case Key.Up:
                    ViewModel?.TranslateStep(
                        0,
                        -SettingService.Current.AppSettings.TranslateStep
                    );
                    e.Handled = true;
                    break;
                case Key.Down:
                    ViewModel?.TranslateStep(
                        0,
                        SettingService.Current.AppSettings.TranslateStep
                    );
                    e.Handled = true;
                    break;
                case Key.OemMinus:
                    ViewModel?.Zoom(-SettingService.Current.AppSettings.ZoomStep);
                    e.Handled = true;
                    break;
                case Key.OemPlus:
                    ViewModel?.Zoom(SettingService.Current.AppSettings.ZoomStep);
                    e.Handled = true;
                    break;
            }
        }

        if (e.Handled)
        {
            return;
        }

        ViewModel?.HandleKeyDown(e.Key, e.KeyModifiers);
    }

    private void DrawingAreaKeyUp(object? sender, KeyEventArgs e)
    {
        ViewModel?.HandleKeyUp(e.Key, e.KeyModifiers);
    }

    private void DrawingAreaPaperPointerDown(object? sender, PaperPointerEventArgs e)
    {
        if (ViewModel?.HandlePaperPointerDown(e.Position) ?? false)
        {
            Redraw();
        }
    }

    private void DrawingAreaPaperPointerMove(object? sender, PaperPointerEventArgs e)
    {
        if (ViewModel?.HandlePaperPointerMove(e.Position) ?? false)
        {
            Redraw();
        }
    }

    private void DrawingAreaPaperPointerUp(object? sender, PaperPointerEventArgs e)
    {
        if (ViewModel?.HandlePaperPointerUp(e.Position) ?? false)
        {
            Redraw();
        }
    }

    private void DrawingAreaPointerEntered(object? sender, PointerEventArgs e)
    {
        ViewModel?.HandlePointerEntered(e.GetPosition(DrawingArea));
    }

    private void DrawingAreaPointerWheelChanged(object? sender, PointerWheelEventArgs e)
    {
        if (e.Delta.Y != 0 && e.KeyModifiers.HasFlag(KeyModifiers.Control))
        {
            ViewModel?.Zoom(e.Delta.Y * SettingService.Current.AppSettings.ZoomStep);
            e.Handled = true;
        }
    }

    private void DrawingAreaScaleChanged(object? sender, ValueChangedEventArgs<double> e)
    {
        SharedInfoService.Current.CanvasScale = e.Value;
    }

    private void Redraw()
    {
        if (ViewModel != null)
        {
            var viewport = ViewModel.DrawingBounds;
            if (viewport.Width > 0 && viewport.Height > 0)
            {
                Serilog.Log.Debug($"redraw {viewport}");
                DrawingArea.UpdateDocument(ViewModel.RenderDocument(), viewport);
            }

            // TODO: bbox cache
            DrawingArea.UpdateBoundingBoxes(ViewModel.GetBoundingBoxes());

            DrawingArea.RequestRedraw();
        }
    }

    // private void ScrollBarHScrolled(object? sender, ScrollEventArgs e)
    // {
    //     ViewModel?.TranslateXTo(e.NewValue);
    // }

    // private void ScrollBarVScrolled(object? sender, ScrollEventArgs e)
    // {
    //     Serilog.Log.Debug($"scrolled {e.NewValue}");
    //     ViewModel?.TranslateYTo(e.NewValue);
    // }

    // private void ScrollViewerScrolled(object? sender, ScrollChangedEventArgs e)
    // {
    //     ViewModel?.TranslateTo(e.);
    // }

    private void SetDocument(Guid? documentId)
    {
        if (documentId is Guid id)
        {
            ViewModel = WorkspaceService.Current.GetDocumentViewModel(id);

            // ViewModel?
            //     .WhenAnyValue(x => x.DrawingBounds)
            //     .Subscribe(_ => Redraw());

            Redraw();
        }
        else { }
    }

    private void SetProject(Guid? projectId)
    {
        if (projectId is Guid id)
        {
            var service = ProjectService.Current;
            var project = service.Get(id);
            if (project is null)
            {
                return;
            }

            var documentId = project.Document;
            if (documentId is null)
            {
                var docCount = project.GetDocumentCount();
                if (docCount == 0)
                {
                    documentId = service.NewDocument(id);
                }
                else
                {
                    documentId = service.GetDocumentIdOfIndex(id, 0);
                }
                WorkspaceService.Current.OpenDocument((Guid)documentId!);
            }

            SetDocument(documentId);
        }
        else { }
    }
}