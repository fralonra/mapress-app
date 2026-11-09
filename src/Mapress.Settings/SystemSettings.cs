using System;
using System.IO;

namespace Mapress.Settings;

public sealed class SystemSettings : ISettings
{
    public static readonly string ResourceFolder = Path.Join(
        Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "Mapress"
    );

    public string BrushesFolder;
    public string PaletteFolder;
    public string SymbolSetFolder;

    public SystemSettings()
    {
        Reset();
    }

    public void Reset()
    {
        BrushesFolder = Path.Join(ResourceFolder, "Brushes");
        PaletteFolder = Path.Join(ResourceFolder, "Palettes");
        SymbolSetFolder = Path.Join(ResourceFolder, "SymbolSets");
    }
}