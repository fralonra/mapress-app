using System;
using Mapress.Backend;
using Mapress.Common;

namespace Mapress.Models;

public sealed class PaletteModel : NotifyPropChanged
{
    public Palette Data { get; }
    public Uri? FileUri;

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

    public PaletteModel(Palette data)
    {
        Data = data;

        var rawId = Data.GetId();
        if (Guid.TryParse(rawId, out Guid id))
        {
            Id = id;
        }
        else
        {
            throw new ApplicationException($"Failed to parse palette Guid from string: {rawId}");
        }
    }

    public ulong AddIsoLine(double value, Color? stroke)
    {
        return Data.AddIsoLine(value, stroke);
    }

    public Band[] Bands()
    {
        return Data.GetBands();
    }

    public void Clear()
    {
        Data.Clear();
    }

    public IsoLine[] IsoLines()
    {
        return Data.GetIsoLines();
    }

    public void RemoveIsoLine(double value)
    {
        Data.RemoveIsoLine(value);
    }

    public void SetBandColor(ulong index, Color color)
    {
        Data.SetBandColor(index, color);
    }

    /// <exception cref="ApplicationException"></exception>
    /// <exception cref="Backend.Exception"></exception>
    public void TrySave()
    {
        if (FileUri is null)
        {
            throw new ApplicationException("'FileUri' property of PaletteModel should not be null when invoking TrySave method");
        }

        Data.Save(FileUri.LocalPath);
    }
}