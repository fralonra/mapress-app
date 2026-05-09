using Mapress.Models;
using Mapress.Settings;

namespace Mapress.Services;

public static class ProjectService
{
    public static void NewDocument(ProjectModel data)
    {
        var idx = data.Data.NewDocument();
        if (idx is uint index)
        {
            var doc = data.Data.GetDocument(index);
            if (doc is null)
            {
                return;
            }

            doc.SetName("Untitled Document");
            doc.SetWidth(DefaultValues.DocumentWidth);
            doc.SetHeight(DefaultValues.DocumentHeight);
            doc.NewLayerRaster();
            doc.NewLayerVector();

            data.Documents.Add(new DocumentModel(doc));
        }
    }

    public static void RemoveDocument(ProjectModel data, int index)
    {
        if (data.Data.RemoveDocument((uint)index))
        {
            data.Documents.RemoveAt(index);
        }
    }
}