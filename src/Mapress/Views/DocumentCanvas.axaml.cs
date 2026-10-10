using System;
using System.Reactive.Disposables.Fluent;
using System.Reactive.Linq;
using Avalonia.Controls;
using Avalonia.Input;
using Mapress.Controls;
using Mapress.Services;
using Mapress.ViewModels;
using ReactiveUI;
using ReactiveUI.Avalonia;

namespace Mapress.Views;

public partial class DocumentCanvas : ReactiveUserControl<DocumentCanvasViewModel>
{
    private IDisposable? _redrawPipeline;

    private Guid? _documentId;

    public DocumentCanvas()
    {
        InitializeComponent();

        DrawingArea.KeyDown += OnDrawingAreaKeyDown;
        DrawingArea.KeyUp += OnDrawingAreaKeyUp;
        DrawingArea.PaperPointerDown += OnDrawingAreaPaperPointerDown;
        DrawingArea.PaperPointerMove += OnDrawingAreaPaperPointerMove;
        DrawingArea.PaperPointerUp += OnDrawingAreaPaperPointerUp;
        DrawingArea.PointerEntered += OnDrawingAreaPointerEntered;
        DrawingArea.PointerWheelChanged += OnDrawingAreaPointerWheelChanged;

        var documentPipeline = WorkspaceService.Current
            .WhenAnyValue(x => x.CurrentDocumentId)
            .Subscribe(SetDocument);
        var projectPipeline = WorkspaceService.Current
            .WhenAnyValue(x => x.CurrentProjectId)
            .Subscribe(SetProject);
        var toolAuxiliariesPipeline = CanvasService.Current
            .WhenAnyValue(x => x.ToolAuxiliaries)
            .Subscribe(value =>
            {
                DrawingArea.UpdateToolAuxiliaries(value);
                if (_documentId is Guid id)
                {
                    ChoreographyService.RequestRedraw(id);
                }
            });
        this.WhenActivated(d =>
        {
            _redrawPipeline?.DisposeWith(d);
            documentPipeline.DisposeWith(d);
            projectPipeline.DisposeWith(d);
            toolAuxiliariesPipeline.DisposeWith(d);
        });
    }

    protected override void OnSizeChanged(SizeChangedEventArgs e)
    {
        SetViewport();
    }

    private void OnDrawingAreaKeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyModifiers.HasFlag(KeyModifiers.None))
        {
            switch (e.Key)
            {
                case Key.Left:
                    ViewModel?.TranslateX(
                        SettingService.Current.AppSettings.TranslateStep
                    );
                    e.Handled = true;
                    break;
                case Key.Right:
                    ViewModel?.TranslateX(
                        -SettingService.Current.AppSettings.TranslateStep
                    );
                    e.Handled = true;
                    break;
                case Key.Up:
                    ViewModel?.TranslateY(
                        SettingService.Current.AppSettings.TranslateStep
                    );
                    e.Handled = true;
                    break;
                case Key.Down:
                    ViewModel?.TranslateY(
                        -SettingService.Current.AppSettings.TranslateStep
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

    private void OnDrawingAreaKeyUp(object? sender, KeyEventArgs e)
    {
        ViewModel?.HandleKeyUp(e.Key, e.KeyModifiers);
    }

    private void OnDrawingAreaPaperPointerDown(object? sender, PaperPointerEventArgs e)
    {
        ViewModel?.HandlePaperPointerDown(e.Position);
    }

    private void OnDrawingAreaPaperPointerMove(object? sender, PaperPointerEventArgs e)
    {
        ViewModel?.HandlePaperPointerMove(e.Position);
    }

    private void OnDrawingAreaPaperPointerUp(object? sender, PaperPointerEventArgs e)
    {
        ViewModel?.HandlePaperPointerUp(e.Position);
    }

    private void OnDrawingAreaPointerEntered(object? sender, PointerEventArgs e)
    {
        ViewModel?.HandlePointerEntered(e.GetPosition(DrawingArea));
    }

    private void OnDrawingAreaPointerWheelChanged(object? sender, PointerWheelEventArgs e)
    {
        if (e.Delta.Y != 0 && e.KeyModifiers.HasFlag(KeyModifiers.Control))
        {
            ViewModel?.Zoom(e.Delta.Y * SettingService.Current.AppSettings.ZoomStep);
            e.Handled = true;
        }
    }

    private async void Redraw()
    {
        if (ViewModel is not null)
        {
            var viewport = ViewModel.Viewport;
            if (viewport.Width > 0 && viewport.Height > 0)
            {
                var data = await ViewModel.RenderDocument();
                if (data is Backend.VecRaw raw)
                {
                    DrawingArea.UpdateDocument(raw, viewport);
                }
            }

            // TODO: caches
            DrawingArea.UpdateBoundingBoxes(ViewModel.GetBoundingBoxes());
            DrawingArea.UpdateLineSegments(ViewModel.GetLineSegments());
            DrawingArea.UpdateHighlightNodes(ViewModel.GetHighlightNodes());

            DrawingArea.RequestRedraw();
        }
    }

    private void SetDocument(Guid? documentId)
    {
        if (documentId is Guid id)
        {
            if (_documentId == documentId)
            {
                return;
            }
            _documentId = documentId;

            _redrawPipeline?.Dispose();
            ViewModel?.Dispose();

            ViewModel = WorkspaceService.Current.GetDocumentViewModel(id);
            _redrawPipeline = ViewModel.WhenAnyValue(x => x.RedrawFlag)
                .Throttle(TimeSpan.Zero)
                .ObserveOn(RxApp.MainThreadScheduler)
                .Subscribe(_ => Redraw());

            SetViewport();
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
                    documentId = service.Get(id)!.Documents[0];
                }
                WorkspaceService.Current.OpenDocument((Guid)documentId!);
            }
        }
        else { }
    }

    private void SetViewport()
    {
        ViewModel?.SetViewport(DrawingArea.Bounds);
    }
}