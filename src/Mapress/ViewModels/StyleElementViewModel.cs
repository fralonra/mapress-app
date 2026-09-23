using System;
using System.Reactive.Disposables.Fluent;
using System.Reactive.Linq;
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
    private IDisposable? _patternPipeline;

    private readonly PointElement _data;

    [Reactive] private PatternViewModel _patternViewModel;

    public PointElementViewModel(PointElement data)
    {
        _data = data;

        PatternViewModel = new PatternViewModel(data.GetPattern());

        this.WhenAnyValue(x => x.PatternViewModel)
            .Subscribe(value =>
            {
                _patternPipeline?.Dispose();

                _patternPipeline = value.WhenAnyValue(x => x.Data)
                    .Skip(1)
                    .Subscribe(value =>
                    {
                        _data.SetPattern(value);

                        PatternViewModel.Dispose();
                        PatternViewModel = new PatternViewModel(value);
                    });
            });
        this.WhenActivated(d => _patternPipeline?.DisposeWith(d));
    }

    [ReactiveCommand]
    public void AddElement()
    {

    }
}