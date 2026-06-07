using System;
using System.Reactive.Disposables.Fluent;
using System.Reactive.Linq;
using Mapress.Tools;
using ReactiveUI;
using ReactiveUI.SourceGenerators;

namespace Mapress.ViewModels.ToolConfigs;

public partial class SculptConfigViewModel : ToolConfigViewModelBase<SculptTool>
{
    [Reactive] private bool _depress;

    public SculptConfigViewModel() : base(SculptTool.ToolKey)
    {
        if (_tool is null)
        {
            return;
        }

        this.WhenAnyValue(x => x.Depress)
            .Skip(1)
            .Subscribe(value =>
            {
                if (value)
                {
                    _tool.Mode = SculptMode.Depress;
                }
                else
                {
                    _tool.Mode = SculptMode.Elevate;
                }
            });

        _tool.WhenAnyValue(x => x.Mode)
            .Subscribe(value =>
            {
                switch (value)
                {
                    case SculptMode.Depress:
                        Depress = true;
                        break;
                    case SculptMode.Elevate:
                        Depress = false;
                        break;
                }
            });
    }
}