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
using Mapress.Backend;
using Mapress.Common;
using Mapress.Models;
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

        // loading local resources
        // PaletteService.LoadBuiltinResources();
        // SymbolSetService.LoadBuiltinResources();

        // TODO: loading resources from opened file if any

        RequestThemeChange();
        TestStartup();

        await TrySwitchWindow<StartupWindow>();

        // await TrySwitchWindow<EditorWindow>();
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

    // TEST this is for test !!!
    private void TestStartup()
    {
        // TryCreateBrushes();
        // TryCreatePalettes();
        // TryCreateSymbolSets();
        TryLoadBrushes();
        TryLoadPalettes();
        TryLoadSymbolSets();
        WorkspaceService.Current.NewProjectAndSetCurrent();

        static void TryCreateBrushes()
        {
            var brush = new Brush.Brush();
            Brush.Writer.Write(
                Path.Join(SettingService.BrushesFolder, $"{brush.Name}.yaml"),
                brush
            );
        }

        /// <exception cref="Backend.Exception"></exception>
        static void TryCreatePalettes()
        {
            {
                var palette = new Palette();
                palette.SetName("Default Terrain");

                palette.AddIsoLine(0, new Color(30, 90, 255, 255));
                palette.AddIsoLine(0.25, null);
                palette.AddIsoLine(0.5, null);
                palette.AddIsoLine(1, null);
                palette.SetBandColor(0, new Color(30, 144, 255, 255));
                palette.SetBandColor(1, new Color(0, 100, 0, 255));
                palette.SetBandColor(2, new Color(139, 69, 19, 255));
                palette.SetBandColor(3, new Color(128, 128, 128, 255));
                palette.SetBandColor(4, new Color(255, 255, 255, 255));

                palette.Save(Path.Join(
                    SettingService.PaletteFolder, $"{palette.GetId()}.yaml")
                );
            }

            {
                var palette = new Palette();
                palette.SetName("Default Terrain 2");

                palette.AddIsoLine(0, new Color(30, 90, 255, 255));
                palette.AddIsoLine(0.25, null);
                palette.AddIsoLine(0.5, null);
                palette.AddIsoLine(0.75, null);
                palette.AddIsoLine(1, null);
                palette.SetBandColor(0, new Color(182, 227, 219, 255));
                palette.SetBandColor(1, new Color(181, 186, 97, 255));
                palette.SetBandColor(2, new Color(124, 141, 76, 255));
                palette.SetBandColor(3, new Color(229, 217, 194, 255));
                palette.SetBandColor(4, new Color(114, 84, 40, 255));
                palette.SetBandColor(5, new Color(255, 255, 255, 255));

                palette.Save(Path.Join(
                    SettingService.PaletteFolder, $"{palette.GetId()}.yaml")
                );
            }
        }

        /// <exception cref="Backend.Exception"></exception>
        static void TryCreateSymbolSets()
        {
            {
                var symbolSet = new SymbolSet();
                symbolSet.SetName("Default");

                {
                    var symbolId = symbolSet.NewBlock();
                    if (symbolId is ulong id)
                    {
                        var symbol = symbolSet.GetSymbol(id);
                        symbol?.SetDesc("Block");
                        symbol?.NewBlockElement();
                        var element = symbol?.GetBlockElement(0);
                        element?.SetFill(new Fill.Color(new Color(255, 255, 0, 255)));
                    }
                }

                {
                    var symbolId = symbolSet.NewLine();
                    if (symbolId is ulong id)
                    {
                        var symbol = symbolSet.GetSymbol(id);
                        symbol?.SetDesc("Road");
                        symbol?.NewLineElement();
                        var element = symbol?.GetLineElement(0);
                        element?.SetFill(new Fill.Color(new Color(255, 255, 255, 255)));
                        element?.SetWidth(10);
                        element?.SetStroke(new Stroke.Color(new Color(0, 0, 0, 255)));
                        element?.SetStrokeWidth(1);
                    }
                }

                {
                    var symbolId = symbolSet.NewPoint();
                    if (symbolId is ulong id)
                    {
                        var symbol = symbolSet.GetSymbol(id);
                        symbol?.SetDesc("Village");
                        symbol?.NewPointElement();
                        var element = symbol?.GetPointElement(0);
                        element?.SetPattern(new Pattern.Svg(
                            """<svg xmlns="http://www.w3.org/2000/svg" width="48" height="48" version="1.1" viewBox="0 0 48 48"><circle cx="24" cy="24" r="10" style="fill:#ffffff;fill-opacity:1;stroke:#000000;stroke-width:2"/></svg>"""
                        , 24, 24, 48, 48));
                    }
                }

                symbolSet.Save(Path.Join(
                    SettingService.SymbolSetFolder, $"{symbolSet.GetId()}.yaml")
                );
            }
        }

        static void TryLoadBrushes()
        {
            foreach (string file in Directory.EnumerateFiles(SettingService.BrushesFolder, "*.yaml"))
            {
                var brush = Brush.Reader.Read(file);
                BrushService.Current.Register(brush);
            }
        }

        /// <exception cref="Backend.Exception"></exception>
        static void TryLoadPalettes()
        {
            foreach (string file in Directory.EnumerateFiles(SettingService.PaletteFolder, "*.yaml"))
            {
                try
                {
                    var palette = BackendMethods.LoadPalette(file);
                    var model = new PaletteModel(palette)
                    {
                        FileUri = new Uri(file)
                    };

                    PaletteService.Current.Register(model);
                }
                catch (System.Exception) { }
            }
        }

        /// <exception cref="Backend.Exception"></exception>
        static void TryLoadSymbolSets()
        {
            foreach (string file in Directory.EnumerateFiles(SettingService.SymbolSetFolder, "*.yaml"))
            {
                try
                {
                    var symbolSet = BackendMethods.LoadSymbolSet(file);
                    var model = new SymbolSetModel(symbolSet)
                    {
                        FileUri = new Uri(file)
                    };

                    SymbolSetService.Current.Register(model);
                }
                catch (System.Exception) { }
            }
        }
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
        if (prevWindow is CloseRequestWindow window && onClosed is Action)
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

        if (prevWindow is not CloseRequestWindow && onClosed is Action)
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