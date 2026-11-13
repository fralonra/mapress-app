using System.IO;
using YamlDotNet.Serialization;
using YamlDotNet.Serialization.NamingConventions;

namespace Mapress.Brush;

public sealed class Reader
{
    public static Brush? Read(string path)
    {
        var deserializer = new DeserializerBuilder()
            .WithNamingConvention(CamelCaseNamingConvention.Instance)
            .Build();

        try
        {
            using var reader = new StreamReader(path);
            var brush = deserializer.Deserialize<Brush>(reader);
            return brush;
        }
        catch (System.Exception ex)
        {
            Serilog.Log.Error($"Failed to load brush: {ex}");
        }

        return null;
    }
}