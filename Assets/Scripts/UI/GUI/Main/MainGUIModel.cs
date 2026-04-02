using Infrastructure.UI;
using UI.ToggleGroup;
using UniRx;

namespace UI.GUI.Main
{
  public class MainGUIModel : GUIModel, IToggleReceiver<MainPageType>
  {
    public readonly ReactiveProperty<MainPageType> CurrentPage = new();
    public readonly ReactiveProperty<ToggleGroupModel<MainPageType>> ToggleGroup = new();

    public MainGUIModel()
    {
      ToggleGroup.Value = new ToggleGroupModel<MainPageType>(MainPageType.Clicker, this);
    }

    public void ReceiveToggle(MainPageType pageType)
    {
      CurrentPage.Value = pageType;
    }
  }
}