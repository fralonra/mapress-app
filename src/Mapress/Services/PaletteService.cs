using Mapress.Backend;
using Mapress.Models;

namespace Mapress.Services;

public sealed class PaletteService : StoreServiceBase<PaletteModel>
{
    public static PaletteService Current { get; } = new();

    public void LoadBuiltinResources()
    {
        var palette = new Palette();
        palette.NewStop(0, new Color(30, 144, 255, 255), new Color(30, 90, 255, 255));
        palette.NewStop(0.25, new Color(0, 100, 0, 255), null);
        palette.NewStop(0.5, new Color(139, 69, 19, 255), null);
        palette.NewStop(1, new Color(128, 128, 128, 255), null);

        Register(new PaletteModel(palette));
    }
}