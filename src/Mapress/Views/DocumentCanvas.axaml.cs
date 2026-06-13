using System;
using System.ComponentModel;
using System.Reactive.Disposables.Fluent;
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
    public DocumentCanvas()
    {
        InitializeComponent();

        // DataNotifierService.Current.PropertyChanged += DataChanged;

        SetProject(WorkspaceService.Current.GetCurrentProjectIdOrSetNew());

        this.WhenActivated(d =>
        {
            DataNotifierService.Current
                .WhenAnyValue(x => x.CurrentDocumentId)
                .Subscribe(value => SetDocument(value))
                .DisposeWith(d);
            DataNotifierService.Current
                .WhenAnyValue(x => x.CurrentProject)
                .Subscribe(_ => SetProject(WorkspaceService.Current.GetCurrentProjectIdOrSetNew()))
                .DisposeWith(d);
            SharedInfoService.Current
                .WhenAnyValue(x => x.RedrawFlag)
                .Subscribe(_ => Redraw())
                .DisposeWith(d);
        });
    }

    protected override void OnSizeChanged(SizeChangedEventArgs e)
    {
        ViewModel?.SetViewport(Bounds);
    }

    private void DataChanged(object? sender, PropertyChangedEventArgs e)
    {
        var service = DataNotifierService.Current;
        switch (e.PropertyName)
        {
            case nameof(DataNotifierService.CurrentDocumentId):
                SetDocument(service.CurrentDocumentId);
                break;
            case nameof(DataNotifierService.CurrentProject):
                SetProject(WorkspaceService.Current.GetCurrentProjectIdOrSetNew());
                break;
        }
    }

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
            ViewModel?.Zoom(e.Delta.Y * SettingService.Current.Settings.ZoomStep);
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
            DrawingArea.Update(ViewModel.Render(), (int)ViewModel.Paper.Width, (int)ViewModel.Paper.Height);
            DrawingArea.RequestRedraw();
        }
    }

    private void SetDocument(Guid? documentId)
    {
        if (documentId is Guid id)
        {
            ViewModel?.Dispose();

            ViewModel = new DocumentCanvasViewModel(id);

            DrawingArea.KeyDown += DrawingAreaKeyDown;
            DrawingArea.KeyUp += DrawingAreaKeyUp;
            DrawingArea.PaperPointerDown += DrawingAreaPaperPointerDown;
            DrawingArea.PaperPointerMove += DrawingAreaPaperPointerMove;
            DrawingArea.PaperPointerUp += DrawingAreaPaperPointerUp;
            DrawingArea.PointerEntered += DrawingAreaPointerEntered;
            DrawingArea.PointerWheelChanged += DrawingAreaPointerWheelChanged;
            DrawingArea.ScaleChanged += DrawingAreaScaleChanged;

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
                    project.Document = documentId;
                }
                else
                {
                    documentId = service.GetDocumentIdOfIndex(id, 0);
                    project.Document = documentId;
                }
            }

            SetDocument(documentId);
        }
        else { }
    }
}