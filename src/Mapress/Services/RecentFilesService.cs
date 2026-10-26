using System;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using Mapress.Common;
using Mapress.Settings;
using Mapress.ViewModels;

namespace Mapress.Services;

public sealed class RecentFilesService : NotifyPropChanged
{
    private const string FileName = "recent_files";
    private const int MaxRecentFileCount = 10;

    private bool _hasChanged;

    private readonly ObservableCollection<LocalFileViewModel> _list = [];
    public readonly ReadOnlyObservableCollection<LocalFileViewModel> List;

    public static RecentFilesService Current { get; } = new();

    private RecentFilesService()
    {
        List = new(_list);

        var recentFilePath = FilePath();
        if (File.Exists(recentFilePath))
        {
            foreach (string line in File.ReadLines(recentFilePath))
            {
                if (File.Exists(line))
                {
                    Add(new Uri(line));
                }
            }
        }
    }

    public void Add(Uri uri)
    {
        if (_list.Any(x => x.Path == uri.LocalPath))
        {
            return;
        }

        var file = new LocalFileViewModel(uri);
        _list.Add(file);

        while (_list.Count > MaxRecentFileCount)
        {
            _list.RemoveAt(_list.Count);
        }

        _hasChanged = true;
    }

    public void SaveToDisk()
    {
        if (!_hasChanged)
        {
            return;
        }

        var lines = _list.Select(x => x.Path);

        var recentFilePath = FilePath();
        using var streamWriter = new StreamWriter(recentFilePath);
        foreach (var line in lines)
        {
            streamWriter.WriteLine(line);
        }

        _hasChanged = false;
    }

    private static string FilePath()
    {
        return Path.Join(
            SystemSettings.ResourceFolder,
            FileName
        );
    }
}