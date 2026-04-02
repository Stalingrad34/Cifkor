using Game.Scripts.UI;
using Infrastructure.Services;
using UniRx;

namespace UI.Popups.BreedInfo
{
  public class BreedInfoPopupModel : PopupModel
  {
    public readonly ReactiveProperty<string> Title = new();
    public readonly ReactiveProperty<string> Description = new();

    public BreedInfoPopupModel(BreedDetails breed)
    {
      Title.Value = breed.Name;
      Description.Value = breed.Description;
    }
  }
}