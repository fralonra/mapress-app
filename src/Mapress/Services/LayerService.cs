using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using Mapress.Backend;
using Mapress.Models;

namespace Mapress.Services;

public sealed class LayerService : StoreServiceBase<LayerModel>
{
    private readonly Dictionary<Guid, ulong> _idMap = [];
    private readonly Dictionary<Guid, ObservableCollection<MarkModel>> _markMap = [];

    public override Guid Register(LayerModel data)
    {
        var id = base.Register(data);

        _idMap.Add(id, data.Id);

        if (data is VectorLayerModel vector)
        {
            _markMap.Add(id, new ObservableCollection<MarkModel>([]));
            foreach (var mark in vector.TryGetMarks())
            {
                RegisterMark(id, mark);
            }

        }

        return id;
    }

    public override void Remove(Guid id)
    {
        _idMap.Remove(id);
        _markMap.Remove(id);

        base.Remove(id);
    }

    public static LayerService Current { get; } = new();

    private LayerService() { }

    public ulong? GetId(Guid id)
    {
        return _idMap.GetValueOrDefault(id);
    }

    public ReadOnlyObservableCollection<MarkModel> GetMarks(Guid id)
    {
        // TODO: handle failure?
        return new(_markMap[id]);
    }

    public bool IsRaster(Guid id)
    {
        return Get(id)?.IsRaster() ?? false;
    }

    public bool IsVector(Guid id)
    {
        return Get(id)?.IsVector() ?? false;
    }

    public void RegisterMark(Guid id, Mark mark)
    {
        var marks = _markMap[id];
        if (mark.IsBlock())
        {
            marks.Add(new BlockMarkModel(mark));
        }
        else if (mark.IsLabel())
        {
            marks.Add(new LabelMarkModel(mark));
        }
        else if (mark.IsLine())
        {
            marks.Add(new LineMarkModel(mark));
        }
        else if (mark.IsPoint())
        {
            marks.Add(new PointMarkModel(mark));
        }
    }

    public void RemoveMark(Guid id, ulong markId)
    {
        var marks = _markMap[id];
        var mark = marks.FirstOrDefault(x => x.Id == markId)!;
        marks.Remove(mark);
    }
}