using System;
using System.IO;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Input.Platform;
using Avalonia.Platform.Storage;
using Mapress.Backend;
using Mapress.Models;
using Mapress.Views;

namespace Mapress.Services;

public sealed class LifetimeService
{
    private readonly IClassicDesktopStyleApplicationLifetime _lifetime;

    public Window? MainWindow => _lifetime.MainWindow;

    public static LifetimeService Current { get; } = new();

    private LifetimeService()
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

    public IClipboard? GetClipboard()
    {
        return GetTopLevel()?.Clipboard;
    }

    public IStorageProvider? GetStorageProvider()
    {
        return GetTopLevel()?.StorageProvider;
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

        CheckEnv();

        // loading local resources
        // PaletteService.LoadBuiltinResources();
        // SymbolSetService.LoadBuiltinResources();

        // TODO: loading resources from opened file if any

        TestStartup();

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

    // TEST this is for test !!!
    private void TestStartup()
    {
        // TryCreateBrushes();
        // TryCreatePalettes();
        // TryCreateSymbolSets();
        TryLoadBrushes();
        TryLoadPalettes();
        TryLoadSymbolSets();
        CreateProject();

        static void CreateProject()
        {
            var projectId = WorkspaceService.Current.NewProjectAndSetCurrent();
            var documentId = ProjectService.Current.NewDocument(projectId);
            if (documentId is Guid docId)
            {
                var service = DocumentService.Current;
                var layerId = service.TryNewLayerRaster(docId);
                if (layerId is ulong id)
                {
                    var layer = LayerService.Current.Get(docId, id)!;
                    if (layer is RasterLayerModel model)
                    {
                        model.TrySetPalette(PaletteService.Current.List().First().Value.Data);
                    }
                }
                service.TryNewLayerVector(docId);
            }
            else
            {
            }
        }

        static void TryCreateBrushes()
        {
            var brush = new Brush.Brush();
            Brush.Writer.Write(
                Path.Join(SettingService.Current.SystemSettings.BrushesFolder, $"{brush.Name}.yaml"),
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
                    SettingService.Current.SystemSettings.PaletteFolder, $"{palette.GetId()}.yaml")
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
                    SettingService.Current.SystemSettings.PaletteFolder, $"{palette.GetId()}.yaml")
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
                    SettingService.Current.SystemSettings.SymbolSetFolder, $"{symbolSet.GetId()}.yaml")
                );
            }
        }

        static void TryLoadBrushes()
        {
            foreach (string file in Directory.EnumerateFiles(SettingService.Current.SystemSettings.BrushesFolder, "*.yaml"))
            {
                var brush = Brush.Reader.Read(file);

                BrushService.Current.Register(brush);
            }
        }

        /// <exception cref="Backend.Exception"></exception>
        static void TryLoadPalettes()
        {
            foreach (string file in Directory.EnumerateFiles(SettingService.Current.SystemSettings.PaletteFolder, "*.yaml"))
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
            foreach (string file in Directory.EnumerateFiles(SettingService.Current.SystemSettings.SymbolSetFolder, "*.yaml"))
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

    private static void CheckEnv()
    {
        Directory.CreateDirectory(SettingService.Current.SystemSettings.BrushesFolder);
        Directory.CreateDirectory(SettingService.Current.SystemSettings.PaletteFolder);
        Directory.CreateDirectory(SettingService.Current.SystemSettings.SymbolSetFolder);
    }
}