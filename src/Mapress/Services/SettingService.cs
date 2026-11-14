using System;
using System.IO;
using Mapress.Settings;
using YamlDotNet.Serialization;
using YamlDotNet.Serialization.NamingConventions;

namespace Mapress.Services;

public sealed class SettingService
{
    public static readonly string ResourceFolder = Path.Join(
        Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "Mapress"
    );
    public static readonly string ConfigFolder = Path.Join(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Mapress"
    );

    public static readonly string BrushesFolder = Path.Join(ResourceFolder, "Brushes");
    public static readonly string PaletteFolder = Path.Join(ResourceFolder, "Palettes");
    public static readonly string SymbolSetFolder = Path.Join(ResourceFolder, "SymbolSets");

    public static readonly string SettingsFile = Path.Join(ConfigFolder, "settings");

    public MapressSettings Settings { get; private set; }

    public static SettingService Current { get; } = new();

    private SettingService()
    {
        if (File.Exists(SettingsFile))
        {
            var deserializer = new DeserializerBuilder()
                .WithNamingConvention(CamelCaseNamingConvention.Instance)
                .Build();

            try
            {
                using var reader = new StreamReader(SettingsFile);
                Settings = deserializer.Deserialize<MapressSettings>(reader);
                return;
            }
            catch (Exception ex)
            {
                Serilog.Log.Error($"Failed to load settings: {ex}");
            }
        }

        Settings = new MapressSettings();
        Settings.Reset();
    }

    public void Reset()
    {
        Settings.Reset();
    }

    public void Save()
    {
        if (!Settings.HasChanged())
        {
            return;
        }

        var serializer = new SerializerBuilder()
            .ConfigureDefaultValuesHandling(
                DefaultValuesHandling.OmitDefaults | DefaultValuesHandling.OmitEmptyCollections
            )
            .WithNamingConvention(CamelCaseNamingConvention.Instance)
            .Build();

        try
        {
            using var writer = new StreamWriter(SettingsFile);
            serializer.Serialize(writer, Settings);
        }
        catch (Exception ex)
        {
            Serilog.Log.Error($"Failed to save settings: {ex}");
        }
    }
}