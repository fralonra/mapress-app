using System;
using Mapress.Backend;
using Mapress.Common;

namespace Mapress.Models;

public sealed class SymbolSetModel : NotifyPropChanged
{
    public SymbolSet Data { get; }
    public Guid Id { get; }
    public bool IsBuiltin { get; set; }

    public string Name
    {
        get => Data.GetName();
        set
        {
            if (Name != value)
            {
                Data.SetName(value);
                OnPropChanged();
            }
        }
    }

    public SymbolSetModel(SymbolSet data)
    {
        Data = data;

        var rawId = Data.GetId();
        if (Guid.TryParse(rawId, out Guid id))
        {
            Id = id;
        }
        else
        {
            throw new ApplicationException($"Failed to parse Guid from string: {rawId}");
        }
    }
}

public sealed class SymbolModel(Symbol data) : NotifyPropChanged
{
    public Symbol Data { get; } = data;

    public bool IsBlock()
    {
        return Data.IsBlock();
    }
}