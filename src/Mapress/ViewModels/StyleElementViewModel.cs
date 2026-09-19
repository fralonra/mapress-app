using System;
using Mapress.Backend;
using ReactiveUI;
using ReactiveUI.SourceGenerators;

namespace Mapress.ViewModels;

public partial class BlockElementViewModel(BlockElement data) : ViewModelBase
{
    private BlockElement _data = data;
}

public partial class LineElementViewModel(LineElement data) : ViewModelBase
{
    private LineElement _data = data;
}

public partial class PointElementViewModel : ViewModelBase
{
    private readonly PointElement _data;

    [Reactive] private PatternViewModel _patternViewModel;

    public PointElementViewModel(PointElement data)
    {
        _data = data;

        PatternViewModel = new PatternViewModel(data.GetPattern());

        this.WhenAnyValue(x => x.PatternViewModel)
            .Subscribe(value =>
            {
                value.WhenAnyValue(x => x.Data)
                    .Subscribe(value =>
                    {
                        _data.SetPattern(value);
                        PatternViewModel = new PatternViewModel(value);
                    });
            });
    }

    [ReactiveCommand]
    public void AddElement()
    {

    }
}