using System.ComponentModel;
using Avalonia.Controls;
using Mapress.Backend;
using Mapress.Services;
using Mapress.ViewModels;

namespace Mapress.Views;

public partial class LayerPanel : UserControl
{
    public LayerPanel()
    {
        InitializeComponent();

        // DataContext = new LayerViewModel(null);

        // var project = ProjectService.Current;
        // project.PropertyChanged += ProjectPropChanged;
        // if (project.Document is null)
        // {
        // }
        // else
        // {
        //     var doc = ProjectService.Current.Document;
        //     doc?.PropertyChanged += DocumentPropChanged;
        //     DataContext = new LayerViewModel(doc?.Layer);
        // }
    }

    // private void DocumentPropChanged(object? sender, PropertyChangedEventArgs e)
    // {
    //     switch (e.PropertyName)
    //     {
    //         case nameof(DocumentService.Layer):
    //             DataContext = new LayerViewModel((sender as DocumentService)?.Layer);
    //             break;
    //     }
    // }

    // private void ProjectPropChanged(object? sender, PropertyChangedEventArgs e)
    // {
    //     switch (e.PropertyName)
    //     {
    //         case nameof(ProjectService.Document):
    //             var doc = ProjectService.Current.Document;
    //             doc?.PropertyChanged += DocumentPropChanged;
    //             DataContext = new LayerViewModel(doc?.Layer);
    //             break;
    //     }
    // }
}