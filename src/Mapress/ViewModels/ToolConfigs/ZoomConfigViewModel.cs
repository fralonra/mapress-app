using System;
using System.Reactive.Disposables.Fluent;
using System.Reactive.Linq;
using Mapress.Tools;
using ReactiveUI;
using ReactiveUI.SourceGenerators;

namespace Mapress.ViewModels.ToolConfigs;

public partial class ZoomConfigViewModel : ToolConfigViewModelBase<ZoomTool>
{
    [Reactive] private bool _zoomIn;

    public ZoomConfigViewModel() : base(ZoomTool.ToolKey)
    {
        if (_tool is null)
        {
            return;
        }

        this.WhenAnyValue(x => x.ZoomIn)
            .Skip(1)
            .Subscribe(value =>
            {
                if (value)
                {
                    _tool.Mode = ZoomMode.In;
                }
                else
                {
                    _tool.Mode = ZoomMode.Out;
                }
            });

        var modePipeline = _tool.WhenAnyValue(x => x.Mode)
            .Subscribe(value =>
            {
                switch (value)
                {
                    case ZoomMode.In:
                        ZoomIn = true;
                        break;
                    case ZoomMode.Out:
                        ZoomIn = false;
                        break;
                }
            });
        this.WhenActivated(d => modePipeline.DisposeWith(d));
    }
}