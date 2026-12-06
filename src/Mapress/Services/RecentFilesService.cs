using System;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using Mapress.Common;
using Mapress.ViewModels;

namespace Mapress.Services;

public sealed class RecentFilesService : NotifyPropChanged
{
    private const int MaxRecentFileCount = 10;

    public static readonly string RecentFile = Path.Join(SettingService.ConfigFolder, "recent_files");

    private bool _hasChanged;

    private readonly ObservableCollection<LocalFileViewModel> _list = [];
    public readonly ReadOnlyObservableCollection<LocalFileViewModel> List;

    public static RecentFilesService Current { get; } = new();

    private RecentFilesService()
    {
        List = new(_list);

        try
        {
            if (File.Exists(RecentFile))
            {
                foreach (string line in File.ReadLines(RecentFile).Reverse())
                {
                    if (File.Exists(line))
                    {
                        Open(new Uri(line));
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Serilog.Log.Error($"Failed to load recent files: {ex}");
        }
    }

    public void Open(Uri uri)
    {
        for (var i = 0; i < _list.Count; i++)
        {
            if (_list[i].Path == uri.LocalPath)
            {
                if (i > 0)
                {
                    _list.Move(i, 0);
                    _hasChanged = true;
                }
                return;
            }
        }

        var file = new LocalFileViewModel(uri);
        _list.Insert(0, file);

        while (_list.Count > MaxRecentFileCount)
        {
            _list.RemoveAt(_list.Count);
        }

        _hasChanged = true;
    }

    public void Remove(Uri uri)
    {
        for (var i = 0; i < _list.Count; i++)
        {
            var item = _list[i];
            if (item.Path == uri.LocalPath)
            {
                _list.Remove(item);

                _hasChanged = true;
                return;
            }
        }
    }

    public void SaveToDisk()
    {
        if (!_hasChanged)
        {
            return;
        }

        var lines = _list.Select(x => x.Path);

        try
        {
            using var streamWriter = new StreamWriter(RecentFile);
            foreach (var line in lines)
            {
                streamWriter.WriteLine(line);
            }

            _hasChanged = false;
        }
        catch (Exception ex)
        {
            Serilog.Log.Error($"Failed to save recent files: {ex}");
        }
    }
}