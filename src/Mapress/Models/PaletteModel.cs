using System;
using Mapress.Backend;
using Mapress.Common;

namespace Mapress.Models;

public sealed class PaletteModel : NotifyPropChanged
{
    public Palette Data { get; }

    public Uri? FileUri;
    public Uri? ExternalFileUri;

    public Guid Id { get; }
    public bool IsBuiltin { get; init; }

    public string Name
    {
        get => Data.GetName();
        set
        {
            if (IsBuiltin)
            {
                throw new ApplicationException("Builtin palettes are read-only");
            }

            if (Name != value)
            {
                Data.SetName(value);
                OnPropChanged();
            }
        }
    }
    public bool UpdatedFlag
    {
        get;
        private set
        {
            if (IsBuiltin)
            {
                throw new ApplicationException("Builtin palettes are read-only");
            }

            if (field != value)
            {
                field = value;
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
        if (IsBuiltin)
        {
            throw new ApplicationException("Builtin palettes are read-only");
        }

        UpdatedFlag = !UpdatedFlag;
        return Data.AddIsoLine(value, stroke);
    }

    public Band[] Bands()
    {
        return Data.GetBands();
    }

    public void Clear()
    {
        if (IsBuiltin)
        {
            throw new ApplicationException("Builtin palettes are read-only");
        }

        Data.Clear();
        UpdatedFlag = !UpdatedFlag;
    }

    public IsoLine[] IsoLines()
    {
        return Data.GetIsoLines();
    }

    public void RemoveIsoLine(ulong index)
    {
        if (IsBuiltin)
        {
            throw new ApplicationException("Builtin palettes are read-only");
        }

        Data.RemoveIsoLine(index);
        UpdatedFlag = !UpdatedFlag;
    }

    public void SetBandColor(ulong index, Color color)
    {
        if (IsBuiltin)
        {
            throw new ApplicationException("Builtin palettes are read-only");
        }

        Data.SetBandColor(index, color);
        UpdatedFlag = !UpdatedFlag;
    }

    public void SetIsoStroke(ulong index, Color? stroke)
    {
        if (IsBuiltin)
        {
            throw new ApplicationException("Builtin palettes are read-only");
        }

        Data.SetIsoStroke(index, stroke);
        UpdatedFlag = !UpdatedFlag;
    }

    public void SetIsoValue(ulong index, double value)
    {
        if (IsBuiltin)
        {
            throw new ApplicationException("Builtin palettes are read-only");
        }

        Data.SetIsoValue(index, value);
        UpdatedFlag = !UpdatedFlag;
    }

    /// <exception cref="ApplicationException"></exception>
    /// <exception cref="Backend.Exception"></exception>
    public void TrySave()
    {
        if (FileUri is null)
        {
            throw new ApplicationException("'FileUri' property of PaletteModel should not be null when invoking TrySave method");
        }

        SaveImpl(FileUri);
    }

    /// <exception cref="ApplicationException"></exception>
    /// <exception cref="Backend.Exception"></exception>
    public void TrySaveAs()
    {
        if (ExternalFileUri is null)
        {
            throw new ApplicationException("'ExternalFileUri' property of PaletteModel should not be null when invoking TrySaveAs method");
        }

        SaveImpl(ExternalFileUri);
    }

    private void SaveImpl(Uri uri)
    {
        if (IsBuiltin)
        {
            throw new ApplicationException("Builtin palettes are read-only");
        }

        Data.Save(uri.LocalPath);
    }
}