using System;

namespace Mapress.ViewModels;

public class TabViewModel<I>(I id, string header, ViewModelBase vm) where I : IConvertible
{
    public I Id { get; } = id;
    public string Header { get; } = header;
    public ViewModelBase ViewModel { get; } = vm;
}