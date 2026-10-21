using System.Linq;
using Avalonia.Media;
using Avalonia.Media.Fonts;

namespace Mapress.Services;

public sealed class FontService
{
    public static readonly IFontCollection SystemFonts = FontManager.Current.SystemFonts;

    public static FontFamily? FindFontByName(string name)
    {
        return SystemFonts.FirstOrDefault(x => x.Name == name);
    }
}