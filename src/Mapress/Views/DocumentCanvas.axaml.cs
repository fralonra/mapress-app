using System;
using System.Reactive.Disposables.Fluent;
using System.Reactive.Linq;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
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
                        SettingService.Current.CanvasSettings.TranslateStep
                    );
                    e.Handled = true;
                    break;
                case Key.Right:
                    ViewModel?.TranslateX(
                        -SettingService.Current.CanvasSettings.TranslateStep
                    );
                    e.Handled = true;
                    break;
                case Key.Up:
                    ViewModel?.TranslateY(
                        SettingService.Current.CanvasSettings.TranslateStep
                    );
                    e.Handled = true;
                    break;
                case Key.Down:
                    ViewModel?.TranslateY(
                        -SettingService.Current.CanvasSettings.TranslateStep
                    );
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
        ViewModel?.HandlePaperPointerDown(e);
    }

    private void OnDrawingAreaPaperPointerMove(object? sender, PaperPointerEventArgs e)
    {
        ViewModel?.HandlePaperPointerMove(e);
    }

    private void OnDrawingAreaPaperPointerUp(object? sender, PaperPointerEventArgs e)
    {
        ViewModel?.HandlePaperPointerUp(e);
    }

    private void OnDrawingAreaPointerEntered(object? sender, PointerEventArgs e)
    {
        ViewModel?.HandlePointerEntered(e.GetPosition(DrawingArea));
    }

    private void OnDrawingAreaPointerWheelChanged(object? sender, PointerWheelEventArgs e)
    {
        if (e.Delta.Y == 0)
        {
            return;
        }

        if (e.KeyModifiers.HasFlag(KeyModifiers.Control))
        {
            if (ViewModel is not null)
            {
                var prePosition = SharedInfoService.Current.CanvasPointerPosition;
                ViewModel.Zoom(e.Delta.Y * SettingService.Current.CanvasSettings.ZoomStep);

                if (
                    SharedInfoService.Current.CanvasPointerPosition is Point currentPosition &&
                    prePosition is not null
                )
                {
                    ViewModel.TranslateCanvas(
                        (currentPosition.X - prePosition.Value.X) * ViewModel.Scale,
                        (currentPosition.Y - prePosition.Value.Y) * ViewModel.Scale
                    );
                }
            }
        }
        else if (e.KeyModifiers.HasFlag(KeyModifiers.Shift))
        {
            ViewModel?.TranslateX(e.Delta.Y * 10);
        }
        else
        {
            ViewModel?.TranslateY(e.Delta.Y * 10);
        }

        e.Handled = true;
    }

    private async Task Redraw()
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

    private void SetViewport()
    {
        ViewModel?.SetViewport(DrawingArea.Bounds);
    }
}