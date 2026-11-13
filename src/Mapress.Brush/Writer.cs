using System.IO;
using YamlDotNet.Serialization;
using YamlDotNet.Serialization.NamingConventions;

namespace Mapress.Brush;

public sealed class Writer
{
    public static void Write(string path, Brush brush)
    {
        var serializer = new SerializerBuilder()
            .WithNamingConvention(CamelCaseNamingConvention.Instance)
            .Build();

        try
        {
            using var writer = new StreamWriter(path);
            serializer.Serialize(writer, brush);
        }
        catch (System.Exception ex)
        {
            Serilog.Log.Error($"Failed to save brush: {ex}");
        }
    }
}