using Avalonia.Media;
using Mapress.Backend;

namespace Mapress.ViewModels;

public sealed class FontStyleViewModel
{
    public const string NormalLabel = "Normal";

    public string Name { get; }
    public FontSlant Slant { get; }
    public Backend.FontWeight Weight { get; }

    public FontStyleViewModel() : this(
        NormalLabel,
        FontSlant.Normal,
        Backend.FontWeight.Normal
    )
    {
    }

    public FontStyleViewModel(string name, FontSlant slant) : this(
        name,
        slant,
        Backend.FontWeight.Normal
    )
    {
    }

    public FontStyleViewModel(string name, Backend.FontWeight weight) : this(
        name,
        FontSlant.Normal,
        weight
    )
    {
    }

    public FontStyleViewModel(string name, FontSlant slant, Backend.FontWeight weight)
    {
        Name = name;
        Slant = slant;
        Weight = weight;
    }

    public FontStyleViewModel(Typeface typeface)
    {
        string weightLabel = string.Empty;
        var weight = (int)typeface.Weight;
        if (weight < 400)
        {
            Weight = Backend.FontWeight.Thin;
            weightLabel = "Thin";
        }
        else if (weight < 600)
        {
            Weight = Backend.FontWeight.Normal;
        }
        else
        {
            Weight = Backend.FontWeight.Bold;
            weightLabel = "Bold";
        }

        string slantLabel = string.Empty;
        switch (typeface.Style)
        {
            case FontStyle.Normal:
                Slant = FontSlant.Normal;
                break;
            case FontStyle.Italic:
                Slant = FontSlant.Italic;
                slantLabel = "Italic";
                break;
            case FontStyle.Oblique:
                Slant = FontSlant.Oblique;
                slantLabel = "Oblique";
                break;
        }

        if (weightLabel.Length > 0 && slantLabel.Length > 0)
        {
            Name = weightLabel + " " + slantLabel;
        }
        else if (weightLabel.Length > 0)
        {
            Name = weightLabel;
        }
        else if (slantLabel.Length > 0)
        {
            Name = slantLabel;
        }
        else
        {
            Name = NormalLabel;
        }
    }
}
