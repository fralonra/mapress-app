using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Mapress.Common;

public abstract class NotifyPropChanged : INotifyPropertyChanged
{
    public event PropertyChangedEventHandler? PropertyChanged;

    protected void OnPropChanged([CallerMemberName] string propertyName = "")
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}