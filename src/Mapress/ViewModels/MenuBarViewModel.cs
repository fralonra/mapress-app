using System.Collections.ObjectModel;
using System.Windows.Input;
using Avalonia.Input;
using Mapress.Common;
using Mapress.Services;
using Mapress.Views.Windows;
using ReactiveUI.SourceGenerators;

namespace Mapress.ViewModels;

public partial class MenuBarViewModel : ViewModelBase
{
    public GlobalCmdsViewModel Cmds { get; } = GlobalCmdsViewModel.Current;

    // public ObservableCollection<MenuItemViewModel> Menus { get; }

    // public MenuBarViewModel()
    // {
    //     var cmds = GlobalCmdsViewModel.Current;

    //     Menus =
    //     [
    //         new SubMenuViewModel("_File",
    //         [
    //             new MenuActionViewModel(cmds.SaveCB),
    //             new MenuSeparatorViewModel(),
    //             new MenuActionViewModel("_Project Settings", OpenProjectSettingsCommand),
    //             new MenuActionViewModel("Palette _Manager", OpenPaletteManagerCommand),
    //             new MenuSeparatorViewModel(),
    //             new MenuActionViewModel(cmds.CloseEditorCB),
    //             new MenuActionViewModel(cmds.ExitAppCB),
    //         ]),
    //         new SubMenuViewModel("_Edit",
    //         [
    //             new MenuActionViewModel(cmds.UndoCB),
    //             new MenuActionViewModel(cmds.RedoCB),
    //         ]),
    //     ];
    // }

    [ReactiveCommand]
    private void OpenPaletteManager()
    {
        var window = new PaletteManagerWindow();
        LifetimeService.Current.OpenSubWindow(window);
    }

    [ReactiveCommand]
    private void OpenProjectSettings()
    {
        var window = new ProjectSettingsWindow();
        LifetimeService.Current.OpenSubWindow(window);
    }
}

// public abstract class MenuItemViewModel { }

// public class MenuActionViewModel : MenuItemViewModel
// {
//     public ICommand Action { get; }
//     public string Header { get; }
//     public KeyGesture? Hotkey { get; }

//     public MenuActionViewModel(CommandBinding command)
//     {
//         Action = command.Action;
//         Header = command.Header;
//         Hotkey = command.Hotkey;
//     }

//     public MenuActionViewModel(string header, ICommand action)
//     {
//         Action = action;
//         Header = header;
//     }
// }

// public class MenuSeparatorViewModel : MenuItemViewModel { }

// public class SubMenuViewModel(
//     string header,
//     ObservableCollection<MenuItemViewModel> items
// ) : MenuItemViewModel
// {
//     public string Header { get; } = header;
//     public ObservableCollection<MenuItemViewModel> Items { get; } = items;
// }