using System;
using Avalonia.Controls;
using Mapress.Services;
using Mapress.ViewModels;

namespace Mapress.Views;

public partial class EditorWindow : Window
{
    public EditorWindow()
    {
        InitializeComponent();

        DataContext = new EditorWindowViewModel();

        HotKeyService.Current.Subscribe(this);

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
    }

    protected override void OnClosed(EventArgs e)
    {
        HotKeyService.Current.UnSubscribe(typeof(EditorWindow));
    }
}