using System;
using System.Collections.Generic;
using Mapress.Common;
using Mapress.Models;
using Mapress.Services;
using Mapress.ViewModels;

namespace Mapress.Actions;

public sealed class ResizeDocumentAction(string label) : ActionBase(label)
{
    private ushort _originalWidth;
    private ushort _originalHeight;

    private Dictionary<ulong, double[]>? _rasters;

    public required Guid DocumentId;
    public required ResizeParameters Parameters;

    public override void Execute()
    {
        var document = DocumentService.Current.Get(DocumentId)!;

        _originalWidth = document.Width;
        _originalHeight = document.Height;

        if (_rasters is null)
        {
            _rasters = [];
            foreach (var layerId in document.Layers)
            {
                var layer = LayerService.Current.Get(DocumentId, layerId)!;
                if (layer is RasterLayerModel model)
                {
                    var raw = model.TryRasterRaw()!;
                    var buffer = Utils.GenerateSpan<double>(raw);
                    _rasters.Add(layerId, buffer.ToArray());
                }
            }
        }

        document.Resize(Parameters);
    }

    public override void Undo()
    {
        var document = DocumentService.Current.Get(DocumentId)!;

        document.Resize(new(
            _originalWidth,
            _originalHeight,
            -Parameters.OffsetX,
            -Parameters.OffsetY
        ));

        foreach (var layerId in document.Layers)
        {
            var layer = LayerService.Current.Get(DocumentId, layerId)!;
            if (layer is RasterLayerModel model)
            {
                model.TrySetRaster(_rasters![layerId]);
            }
        }
    }
}