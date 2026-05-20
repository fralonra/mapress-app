using System.Reactive;
using System.Reactive.Linq;
using System.Threading.Tasks;
using ReactiveUI;
using ReactiveUI.SourceGenerators;

namespace Mapress.ViewModels.Dialogs;

public partial class NewLayerDialogViewModel : DialogViewModelBase
{
    public override string Title { get; } = "New Layer";
}