using System;
using System.Reactive;
using System.Reactive.Disposables.Fluent;
using Mapress.Services;
using Mapress.ViewModels;
using ReactiveUI;
using ReactiveUI.Avalonia;

namespace Mapress.Views;

public partial class ProjectSettingsWindow : ReactiveWindow<ProjectSettingsWindowViewModel>
{
    public ProjectSettingsWindow()
    {
        InitializeComponent();

        if (WorkspaceService.Current.CurrentProjectId is not Guid projectId)
        {
            return;
        }

        ViewModel = new ProjectSettingsWindowViewModel(projectId);

        this.WhenActivated(d =>
            {
                ViewModel?
                    .CloseInteraction
                    .RegisterHandler(async interaction =>
                    {
                        Close(interaction.Input);
                        interaction.SetOutput(Unit.Default);
                    })
                    .DisposeWith(d);
            });
    }
}