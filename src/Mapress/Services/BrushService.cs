using System.Collections.Generic;
using System.Collections.ObjectModel;
using Mapress.ViewModels;

namespace Mapress.Services;

public sealed class BrushService
{
    private readonly List<BrushViewModel> _list = [];
    public ReadOnlyCollection<BrushViewModel> List;

    public static BrushService Current { get; } = new();

    private BrushService()
    {
        List = new(_list);
    }

    public void Register(Brush.Brush data)
    {
        _list.Add(new BrushViewModel(data));
    }
}