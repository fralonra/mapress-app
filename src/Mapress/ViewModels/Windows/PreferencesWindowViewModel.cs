using System;
using System.Reactive.Linq;
using Mapress.Services;
using Mapress.Settings;
using ReactiveUI;
using ReactiveUI.SourceGenerators;

namespace Mapress.ViewModels;

public class StepItem(string label, double value)
{
    public string Label => label;
    public double Value => value;
}

public partial class PreferencesWindowViewModel : ViewModelBase
{
    public static ColorSchemeVariant[] ColorSchemes { get; } = Enum.GetValues<ColorSchemeVariant>();
    public static StepItem[] TranslateStepItems { get; } = [
        new StepItem("Very Slow", 10),
        new StepItem("Slow", 50),
        new StepItem("Normal", 100),
        new StepItem("Fast", 250),
        new StepItem("Very Fast", 500)
    ];
    public static StepItem[] ZoomStepItems { get; } = [
    new StepItem("Very Slow", 0.01),
        new StepItem("Slow", 0.05),
        new StepItem("Normal", 0.1),
        new StepItem("Fast", 0.2),
        new StepItem("Very Fast", 0.5)
];

    [Reactive] private ColorSchemeVariant _colorScheme;

    [Reactive] private double _gridSpacing;
    [Reactive] private double _nodeHandleSize;

    [Reactive] private double _autoSimplifyEpsilon;
    [Reactive] private bool _autoSimplifyPaths;

    [Reactive] private StepItem _translateStep;
    [Reactive] private StepItem _zoomStep;

    public PreferencesWindowViewModel()
    {
        var settings = SettingService.Current.Settings;

        ColorScheme = settings.ColorSchemeVariant;

        GridSpacing = settings.GridSpacing;
        NodeHandleSize = settings.NodeHandleSize;

        AutoSimplifyPaths = settings.AutoSimplifyPaths;
        AutoSimplifyEpsilon = settings.AutoSimplifyEpsilon;

        for (var i = 0; i < TranslateStepItems.Length; i++)
        {
            var item = TranslateStepItems[i];
            if (item.Value == settings.TranslateStep)
            {
                TranslateStep = item;
                break;
            }
        }
        TranslateStep ??= TranslateStepItems[2];

        for (var i = 0; i < ZoomStepItems.Length; i++)
        {
            var item = ZoomStepItems[i];
            if (item.Value == settings.ZoomStep)
            {
                ZoomStep = item;
                break;
            }
        }
        ZoomStep ??= ZoomStepItems[2];

        this.WhenAnyValue(x => x.ColorScheme)
            .Skip(1)
            .Subscribe(value =>
            {
                settings.ColorSchemeVariant = value;

                LifetimeService.RequestThemeChange();
            });

        this.WhenAnyValue(x => x.GridSpacing)
            .Skip(1)
            .Subscribe(value =>
            {
                settings.GridSpacing = value;

                if (WorkspaceService.Current.CurrentDocumentId is not Guid documentId)
                {
                    return;
                }

                var viewModel = WorkspaceService.Current.GetDocumentViewModel(documentId);
                viewModel?.GridSpacing = value;
                if (viewModel?.GridVisible ?? false)
                {
                    ChoreographyService.RequestRedraw(documentId);
                }
            });
        this.WhenAnyValue(x => x.NodeHandleSize)
            .Skip(1)
            .Subscribe(value =>
            {
                settings.NodeHandleSize = value;

                if (WorkspaceService.Current.CurrentDocumentId is not Guid documentId)
                {
                    return;
                }

                var viewModel = WorkspaceService.Current.GetDocumentViewModel(documentId);
                viewModel?.NodeHandleSize = value;
                // No auto-render
            });

        this.WhenAnyValue(x => x.AutoSimplifyEpsilon)
            .Skip(1)
            .Subscribe(value =>
            {
                settings.AutoSimplifyEpsilon = value;
            });
        this.WhenAnyValue(x => x.AutoSimplifyPaths)
            .Skip(1)
            .Subscribe(value =>
            {
                settings.AutoSimplifyPaths = value;
            });

        this.WhenAnyValue(x => x.TranslateStep)
            .Skip(1)
            .Subscribe(value =>
            {
                settings.TranslateStep = value.Value;
            });
        this.WhenAnyValue(x => x.ZoomStep)
            .Skip(1)
            .Subscribe(value =>
            {
                settings.ZoomStep = value.Value;
            });
    }

    public override void Dispose()
    {
        base.Dispose();

        SettingService.Current.Save();
    }
}