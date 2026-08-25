using System;
using System.Reactive.Disposables.Fluent;
using Mapress.Services;
using Mapress.Views;
using ReactiveUI;
using ReactiveUI.SourceGenerators;

namespace Mapress.ViewModels;

public partial class MenuBarViewModel : ViewModelBase
{
    private readonly IObservable<bool> _hasActivedDocumentFlag;

    public GlobalCmdsViewModel Cmds { get; } = GlobalCmdsViewModel.Current;

    [Reactive] private bool _isGridVisible;
    [Reactive] private bool _hasActivedDocument;

    public MenuBarViewModel()
    {
        _hasActivedDocumentFlag = this.WhenAnyValue(x => x.HasActivedDocument, (bool value) => value);

        var documentPipeline = WorkspaceService.Current
            .WhenAnyValue(x => x.CurrentDocumentId)
            .Subscribe(value => HasActivedDocument = value is not null);
        this.WhenActivated(d => documentPipeline.DisposeWith(d));
    }

    [ReactiveCommand]
    private void OpenPaletteManager()
    {
        var window = new PaletteManagerWindow();
        LifetimeService.Current.OpenSubWindow(window);
    }

    [ReactiveCommand]
    private void OpenProjectSettings()
    {
        var window = new ProjectSettingsWindow();
        LifetimeService.Current.OpenSubWindow(window);
    }

    [ReactiveCommand]
    private void OpenSymbolSetManager()
    {
        var window = new SymbolSetManagerWindow();
        LifetimeService.Current.OpenSubWindow(window);
    }

    [ReactiveCommand(CanExecute = nameof(_hasActivedDocumentFlag))]
    private void ToggleGrid()
    {
        var documentId = WorkspaceService.Current.CurrentDocumentId;
        if (documentId is null)
        {
            return;
        }

        var viewModel = WorkspaceService.Current.GetDocumentViewModel((Guid)documentId!);
        viewModel?.ToggleGridVisibility();
    }
}
