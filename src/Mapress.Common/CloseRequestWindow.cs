using System;
using System.Threading.Tasks;
using Avalonia.Controls;
using ReactiveUI.Avalonia;

namespace Mapress.Common;

public interface IPostClosed
{
    void OnPostClosed(Action<bool>? callback);
}

public abstract class CloseRequestWindow<T> : ReactiveWindow<T>, IPostClosed
    where T : class
{
    private Action<bool>? _onPostClosed;

    private bool _isClosingConfirmed;

    public void OnPostClosed(Action<bool>? callback)
    {
        _onPostClosed = callback;
    }

    protected override void OnClosed(EventArgs e)
    {
        base.OnClosed(e);

        _onPostClosed?.Invoke(true);
    }

    protected override void OnClosing(WindowClosingEventArgs e)
    {
        if (!_isClosingConfirmed)
        {
            _ = HandleCloseRequest();
            e.Cancel = true;
        }

        base.OnClosing(e);
    }

    protected abstract Task<bool> ShouldClose();

    private async Task HandleCloseRequest()
    {
        if (await ShouldClose())
        {
            _isClosingConfirmed = true;
            Close();
        }
        else
        {
            _onPostClosed?.Invoke(false);
        }
    }
}