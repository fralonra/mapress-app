using Avalonia;
using Avalonia.Input;
using Avalonia.Media.Imaging;
using Material.Icons;
using Material.Icons.Avalonia;

public static class CursorHelper
{
    public static Cursor CreateFromIcon(MaterialIconKind kind, PixelPoint hotSpot)
    {
        var icon = new MaterialIcon
        {
            Kind = kind,
            Width = 32,
            Height = 32,
            Foreground = Avalonia.Media.Brushes.Wheat,
            Background = Avalonia.Media.Brushes.White,
        };

        icon.Measure(new Size(32, 32));
        icon.Arrange(new Rect(0, 0, 32, 32));

        var bitmap = new RenderTargetBitmap(new PixelSize(32, 32), new Vector(96, 96));
        bitmap.Render(icon);

        return new Cursor(bitmap, hotSpot);
    }
}