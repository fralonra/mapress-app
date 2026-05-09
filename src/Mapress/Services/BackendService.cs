using Mapress.Backend;
using Mapress.Models;

namespace Mapress.Services;

public sealed class BackendService(ushort width, ushort height)
{
    private readonly RustBackend _backend = new(width, height);

    public byte[] Data()
    {
        return _backend.Snapshot();
    }

    public void RenderDocument(DocumentModel document)
    {
        _backend.RenderDocument(document.Data);
    }
}