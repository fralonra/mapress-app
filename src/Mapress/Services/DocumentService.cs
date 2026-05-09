using System.Linq;
using Mapress.Models;

namespace Mapress.Services;

public static class DocumentService
{
    public static void NewLayerRaster(DocumentModel data)
    {
        var id = data.Data.NewLayerRaster();
        if (id is ulong layerId)
        {
            AddLayer(data, layerId);
        }
    }

    public static void NewLayerVector(DocumentModel data)
    {
        var id = data.Data.NewLayerVector();
        if (id is ulong layerId)
        {
            AddLayer(data, layerId);
        }
    }

    public static void RemoveLayer(DocumentModel data, int id)
    {
        if (data.Data.RemoveLayer((ulong)id))
        {
            var index = data.Layers.Select((layer, idx) => new { layer, idx })
                .FirstOrDefault(x => x.layer.Id == (ulong)id)?.idx ?? -1;
            if (index >= 0)
            {
                data.Layers.RemoveAt(index);
            }
        }
    }

    private static void AddLayer(DocumentModel data, ulong id)
    {
        var layer = data.Data.GetLayer(id);
        if (layer is null)
        {
            return;
        }

        layer.SetName($"Layer {id}");
        data.Layers.Add(new LayerModel(layer));
    }
}