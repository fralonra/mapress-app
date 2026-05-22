using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Mapress.Views;
using Mapress.Views.Windows;

namespace Mapress.Services;

public sealed class LifetimeService
{
    private readonly IClassicDesktopStyleApplicationLifetime _lifetime;

    public Window? MainWindow => _lifetime.MainWindow;

    public static LifetimeService Current { get; } = new();

    public LifetimeService()
    {
        if (Application.Current?.ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            _lifetime = desktop;
        }
        else
        {
            throw new NotImplementedException("App lifetime not supported");
        }
    }

    public void CloseEditor()
    {
        SwitchWindow(new StartupWindow());
    }

    public void OpenEditor()
    {
        SwitchWindow(new EditorWindow());
    }

    public void OpenSubWindow(Window window)
    {
        if (MainWindow is null)
        {
            return;
        }
        window.Show(MainWindow);
    }

    public void Shutdown()
    {
        _lifetime.Shutdown();
    }

    public void Startup()
    {
        // TODO: parse cli args

        PaletteService.Current.LoadBuiltinResources();

        // SwitchWindow(new StartupWindow());

        OpenEditor();
    }

    private void SwitchWindow(Window window)
    {
        var prevWindow = MainWindow;

        _lifetime.MainWindow = window;
        MainWindow?.Show();

        prevWindow?.Close();
    }
}