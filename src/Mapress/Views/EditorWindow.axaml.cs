using System;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Mapress.Services;
using Mapress.ViewModels;

namespace Mapress.Views;

public partial class EditorWindow : Window
{
    public EditorWindow()
    {
        InitializeComponent();

        DataContext = new EditorWindowViewModel();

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
        HotKeyService.Current.UnSubscribe(typeof(EditorWindow));
        RecentFilesService.Current.SaveToDisk();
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