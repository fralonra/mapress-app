using System;
using System.Linq;

namespace Mapress.ViewModels;

public class LocalFileViewModel(Uri uri) : ViewModelBase
{
    public string FileName { get; } = uri.Segments.Last();
    public string Path { get; } = uri.LocalPath;
}