using System.IO;
using System.Text.Json;
using System.Threading.Tasks;

namespace Mapress.ResourcePacker;

public class Packer
{
    public static async Task<T?> ReadJsonAsync<T>(string path)
    {
        using FileStream stream = File.OpenRead(path);
        return await JsonSerializer.DeserializeAsync<T>(stream);
    }

    public static async Task WriteJsonAsync(string path, object data)
    {
        await using FileStream stream = File.Create(path);
        await JsonSerializer.SerializeAsync(stream, data);
    }
}