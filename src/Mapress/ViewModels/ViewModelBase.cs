using System;
using System.Collections.Generic;
using System.Reactive.Disposables;
using System.Reactive.Disposables.Fluent;
using ReactiveUI;

namespace Mapress.ViewModels;

public abstract class ViewModelBase : ReactiveObject, IActivatableViewModel
{
    protected List<IDisposable?> Disposables = [];

    public ViewModelActivator Activator { get; } = new();

    public ViewModelBase()
    {
        this.WhenActivated(d =>
        {
            Disposable
                .Create(() => Dispose())
                .DisposeWith(d);
        });
    }

    public virtual void Dispose()
    {
        foreach (var d in Disposables)
        {
            d?.Dispose();
        }
        Disposables.Clear();
    }
}