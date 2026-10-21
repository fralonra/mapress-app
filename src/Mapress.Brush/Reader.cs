using System.IO;
using YamlDotNet.Serialization;
using YamlDotNet.Serialization.NamingConventions;

namespace Mapress.Brush;

public sealed class Reader
{
    public static Brush Read(string path)
    {
        var deserializer = new DeserializerBuilder()
            .WithNamingConvention(CamelCaseNamingConvention.Instance)
            .Build();

        using var reader = new StreamReader(path);
        var brush = deserializer.Deserialize<Brush>(reader);
        return brush;
    }
}