using System;
using Mapress.Backend;

namespace Mapress.Services;

public sealed class BackendService(ushort width, ushort height)
{
    private readonly RustBackend _backend = new(width, height);

    public byte[] Data()
    {
        _backend.Test();
        var bytes = _backend.Snapshot()!;
        if (bytes is null)
        {
            Serilog.Log.Warning("Failed to get snapshot");
            return [];
        }

        return bytes;
    }

    public void RenderDocument(Guid id)
    {
        _backend.RenderDocument(DocumentService.Current.Get(id)!.Data);
    }
}