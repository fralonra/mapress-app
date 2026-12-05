using System;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Mapress.Common;
using Mapress.Services;
using Mapress.ViewModels;

namespace Mapress.Views;

public partial class EditorWindow : CloseRequestWindow<EditorWindowViewModel>
{
    public EditorWindow()
    {
        InitializeComponent();

        ViewModel = new EditorWindowViewModel();

        foreach (var key in ContextMenuKey.AllKeys)
        {
            if (this.TryGetResource(key.ToString(), out object? value))
            {
                if (value is ContextMenu menu)
                {
                    ContextMenuService.Current.Register(key, menu);
                }
            }
        }

        AddHandler(KeyDownEvent, OnKeyDown, RoutingStrategies.Tunnel, handledEventsToo: true);
    }

    protected override void OnClosed(EventArgs e)
    {
        base.OnClosed(e);

        HotKeyService.Current.UnSubscribe(typeof(EditorWindow));
        RecentFilesService.Current.SaveToDisk();

        if (WorkspaceService.Current.CurrentProjectId is Guid projectId)
        {
            WorkspaceService.Current.CloseProject(projectId);
        }
    }

    protected override void OnKeyDown(KeyEventArgs e)
    {
        base.OnKeyDown(e);

        if (WorkspaceService.Current.CurrentDocumentId is not Guid documentId)
        {
            return;
        }

        var viewModel = WorkspaceService.Current.GetDocumentViewModel(documentId);
        viewModel?.HandleKeyDown(e.Key, e.KeyModifiers);
    }

    protected async override Task<bool> ShouldClose()
    {
        if (WorkspaceService.Current.CurrentProjectId is not Guid projectId)
        {
            return true;
        }

        var project = ProjectService.Current.Get(projectId);
        if ((project?.HasUnsavedMetaChanges ?? false) ||
            (ActionService.Current?.HasUnsavedChanges ?? false))
        {
            var dialog = new QuitConfirmDialog();
            return await dialog.ShowDialog<bool?>(this) ?? false;
        }

        return true;
    }

    private void OnKeyDown(object? sender, KeyEventArgs e)
    {
        var focusedElement = FocusManager.GetFocusedElement();
        if (focusedElement is TextBox)
        {
            return;
        }

        HotKeyService.Current.HandleHotKey(typeof(EditorWindow), e.Key, e.KeyModifiers);
    }
}