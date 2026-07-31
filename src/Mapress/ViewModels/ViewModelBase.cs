using System;
using System.Collections.Generic;
using ReactiveUI;

namespace Mapress.ViewModels;

public abstract class ViewModelBase : ReactiveObject, IActivatableViewModel
{
    protected List<IDisposable> Disposables = [];

    public ViewModelActivator Activator { get; } = new();

    public void Dispose()
    {
        Activator.Deactivate();

        foreach (var d in Disposables)
        {
            d.Dispose();
        }
    }
}