using System;

namespace Mapress.Tools;

public interface IToolWithMarkNotify
{
    void SetMarks(Guid Document, ulong[]? marks);
}