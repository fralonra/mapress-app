using System.Threading.Tasks;
using Avalonia.Input.Platform;
using Mapress.Common;
using Mapress.Services;
using ReactiveUI.SourceGenerators;

namespace Mapress.ViewModels;

public partial class AboutWindowViewModel : ViewModelBase
{
    public static string FullVersion => AppInfo.FullVersion;

    [ReactiveCommand]
    private async Task CopyVersionAsync()
    {
        var clipboard = LifetimeService.Current.GetClipboard();
        if (clipboard is null)
        {
            return;
        }

        await clipboard.SetTextAsync(FullVersion);

        // TODO: notification
    }
}
