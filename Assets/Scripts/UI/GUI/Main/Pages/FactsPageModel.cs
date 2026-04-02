using Infrastructure.Services;
using Infrastructure.UI;
using UniRx;

namespace UI.GUI.Main.Pages
{
  public class FactsPageModel : GUIModel
  {
    public readonly ReactiveProperty<bool> IsBreedsLoading = new();
    public readonly ReactiveCollection<BreedListItem> Breeds = new();
    public readonly ReactiveCommand<string> ShowError = new();
  }
}
