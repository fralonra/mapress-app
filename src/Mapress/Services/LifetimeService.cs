using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Input.Platform;
using Avalonia.Platform.Storage;
using Avalonia.Styling;
using Mapress.Common;
using Mapress.Settings;
using Mapress.Views;

namespace Mapress.Services;

public sealed class LifetimeService
{
    private readonly IClassicDesktopStyleApplicationLifetime _lifetime;

    private bool _preventShutdown;

    private readonly Dictionary<string, Window> _subWindows = [];

    public Window? MainWindow => _lifetime.MainWindow;

    public static LifetimeService Current { get; } = new();

    private LifetimeService()
    {
        if (Application.Current?.ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            _lifetime = desktop;
            _lifetime.ShutdownMode = ShutdownMode.OnExplicitShutdown;
        }
        else
        {
            throw new NotImplementedException("App lifetime not supported");
        }
    }

    public IClipboard? GetClipboard()
    {
        return GetTopLevel()?.Clipboard;
    }

    public IStorageProvider? GetStorageProvider()
    {
        return GetTopLevel()?.StorageProvider;
    }

    public void OpenSubWindow(string key, Func<Window> initializer)
    {
        if (MainWindow is null)
        {
            return;
        }

        if (!_subWindows.TryGetValue(key, out Window? value))
        {
            var window = initializer();
            window.Closed += (sender, e) =>
            {
                _subWindows.Remove(key);
            };
            window.Show(MainWindow);

            _subWindows.Add(key, window);
        }
        else
        {
            value.Activate();
        }

    }

    public async Task Startup()
    {
        // TODO: parse cli args

        CheckEnv();

        BrushService.LoadBuiltinResources();
        BrushService.LoadExternalResources();
        PaletteService.LoadBuiltinResources();
        PaletteService.LoadExternalResources();
        SymbolSetService.LoadBuiltinResources();
        SymbolSetService.LoadExternalResources();

        // TODO: loading resources from opened file if any

        RequestThemeChange();

        await TrySwitchWindow<StartupWindow>();
    }

    public async Task TrySwitchWindow<T>()
        where T : Window, new()
    {
        await TrySwitchWindow(() => new T());
    }

    public async Task TrySwitchWindow<T>(Func<T> initializer)
    where T : Window, new()
    {
        _preventShutdown = true;

        TryCloseMainWindow(() =>
        {
            _preventShutdown = false;

            var window = initializer();
            window.Closed += (sender, e) =>
            {
                if (!_preventShutdown)
                {
                    _lifetime.Shutdown();
                }
            };
            NotificationService.Current.Attach(window);

            _lifetime.MainWindow = window;
            MainWindow?.Show();
        });
    }

    public async Task TryShutdown()
    {
        TryCloseMainWindow();
    }

    public static void RequestThemeChange()
    {
        if (Application.Current is not { } app)
        {
            return;
        }

        app.RequestedThemeVariant = SettingService.Current.Settings.ColorSchemeVariant switch
        {
            ColorSchemeVariant.Dark => ThemeVariant.Dark,
            ColorSchemeVariant.Light => ThemeVariant.Light,
            _ => ThemeVariant.Default
        };
    }

    private TopLevel? GetTopLevel()
    {
        if (MainWindow is null)
        {
            return null;
        }

        return TopLevel.GetTopLevel(MainWindow);
    }

    private void TryCloseMainWindow()
    {
        TryCloseMainWindow(null);
    }

    private void TryCloseMainWindow(Action? onClosed)
    {
        var prevWindow = MainWindow;
        if (prevWindow is IPostClosed window && onClosed is Action)
        {
            window.OnPostClosed((closed) =>
            {
                if (closed)
                {
                    onClosed.Invoke();
                }
                else
                {
                    window.OnPostClosed(null);
                }
            });
        }
        prevWindow?.Close();

        if (prevWindow is not IPostClosed && onClosed is Action)
        {
            onClosed.Invoke();
        }
    }

    private static void CheckEnv()
    {
        Directory.CreateDirectory(SettingService.ConfigFolder);
        Directory.CreateDirectory(SettingService.BrushesFolder);
        Directory.CreateDirectory(SettingService.PaletteFolder);
        Directory.CreateDirectory(SettingService.SymbolSetFolder);
    }
}