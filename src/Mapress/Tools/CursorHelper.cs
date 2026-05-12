using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Platform;
using Material.Icons;
using Material.Icons.Avalonia;

public static class CursorHelper
{
    public static Cursor CreateFromIcon(Bitmap bitmap, int size, PixelPoint hotSpot)
    // public static Cursor CreateFromIcon(string path, int size, PixelPoint hotSpot)
    // public static Cursor CreateFromIcon(string path, int size, PixelPoint hotSpot)
    {
        // var icon = new MaterialIcon
        // {
        //     Kind = kind,
        //     Width = size,
        //     Height = size,
        //     Foreground = Brushes.Black,
        //     Background = Brushes.White,
        // };

        // icon.Measure(new Size(size, size));
        // icon.Arrange(new Rect(0, 0, size, size));

        // var bitmap = new RenderTargetBitmap(new PixelSize(size, size), new Vector(96, 96));
        // bitmap.Render(icon);

        // var container = new Panel
        // {
        //     Width = size,
        //     Height = size,
        //     Children = { icon }
        // };

        // 3. Force Layout Pass
        // If you don't do this, the bitmap will be 0x0 (invisible)
        // container.Measure(new Size(size, size));
        // container.Arrange(new Rect(0, 0, size, size));
        // container.UpdateLayout();

        // 4. Render to Bitmap
        // var bitmap = new RenderTargetBitmap( new PixelSize(size, size), new Vector(96, 96));
        // bitmap.Render(container);

        // bitmap.Save("test_cursor.png");
        // var stream = AssetLoader.Open(new Uri(path));
        // var bitmap = new Bitmap(stream);

        return new Cursor(bitmap, hotSpot);
    }
}