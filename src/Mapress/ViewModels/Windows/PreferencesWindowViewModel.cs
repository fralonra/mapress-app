using System;
using System.Reactive.Linq;
using Avalonia;
using Avalonia.Styling;
using Mapress.Services;
using Mapress.Settings;
using Mapress.Views;
using ReactiveUI;
using ReactiveUI.SourceGenerators;

namespace Mapress.ViewModels;

public partial class PreferencesWindowViewModel : ViewModelBase
{
    public static ColorSchemeVariant[] ColorSchemes { get; } = Enum.GetValues<ColorSchemeVariant>();

    [Reactive] private ColorSchemeVariant _colorScheme;

    public PreferencesWindowViewModel()
    {
        var settings = SettingService.Current.Settings;
        ColorScheme = settings.ColorSchemeVariant;

        this.WhenAnyValue(x => x.ColorScheme)
            .Skip(1)
            .Subscribe(value =>
            {
                settings.ColorSchemeVariant = value;

                LifetimeService.RequestThemeChange();
            });
    }

    public override void Dispose()
    {
        base.Dispose();

        SettingService.Current.Save();
    }
}