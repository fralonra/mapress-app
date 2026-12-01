using System;
using System.Collections.ObjectModel;
using System.Reactive.Linq;
using Mapress.Controls;
using Mapress.Services;
using Mapress.Tools;
using ReactiveUI;
using ReactiveUI.SourceGenerators;

namespace Mapress.ViewModels;

public partial class BlockConfigViewModel :
    SymbolConfigViewModelBase<BlockSymbolSelect, BlockTool, BlockSymbolViewModel>
{
    protected override Collection<BlockSymbolViewModel> ValidSymbols => BlockSymbolSelect.Symbols;

    [Reactive] private bool _canEditInteriors;
    [Reactive] private bool _isInteriorMode;

    public BlockConfigViewModel() : base(BlockTool.ToolKey)
    {
        if (_tool is null)
        {
            return;
        }

        var service = SymbolSetService.Current;
        this.WhenAnyValue(x => x.IsInteriorMode)
            .Subscribe(value => _tool.IsInteriorMode = value);
        this.WhenAnyValue(x => x.ShouldAddLabel)
            .Subscribe(value => BlockTool.AddLabelToNewMark = value);

        var markPipeline = _tool.WhenAnyValue(x => x.MarkId)
            .Subscribe(value => CanEditInteriors = value is not null);
        var modePipeline = _tool.WhenAnyValue(x => x.IsInteriorMode)
            .Subscribe(value => IsInteriorMode = value);

        Disposables.Add(markPipeline);
        Disposables.Add(modePipeline);
    }
}