using System;
using System.Collections.Generic;
using Avalonia;
using Avalonia.Input;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Material.Icons;

namespace Mapress.Services;

public sealed class RasterCanvasService
{
    public static RasterCanvasService Current { get; } = new();

    public RasterCanvasService()
    {

    }
}