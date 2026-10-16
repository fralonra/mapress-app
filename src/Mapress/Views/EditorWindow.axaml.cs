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
    }

    protected override void OnClosed(EventArgs e)
    {
        HotKeyService.Current.UnSubscribe(typeof(EditorWindow));
    }
}