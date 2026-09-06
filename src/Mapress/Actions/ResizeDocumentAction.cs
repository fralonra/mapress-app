using System;
using Mapress.Services;
using Mapress.ViewModels;

namespace Mapress.Actions;

public sealed class ResizeDocumentAction(string label) : ActionBase(label)
{
    private ushort _originalWidth;
    private ushort _originalHeight;

    public required Guid DocumentId;
    public required ResizeParameters Parameters;

    public override void Execute()
    {
        var document = DocumentService.Current.Get(DocumentId)!;

        _originalWidth = document.Width;
        _originalHeight = document.Height;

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
    }
}