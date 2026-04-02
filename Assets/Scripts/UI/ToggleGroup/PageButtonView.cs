using Infrastructure.Custom;
using UI.GUI.Main;
using UniRx;
using UnityEngine;

namespace UI.ToggleGroup
{
  public class PageButtonView : ToggleButtonView<MainPageType>
  {
    [SerializeField] private string nameKey;
    [SerializeField] private GameObject activatedTab;
    [SerializeField] private GameObject deactivatedTab;
    [SerializeField] private CustomText activatedPageName;
    [SerializeField] private CustomText deactivatedPageName;
    
    protected override void SetModel(ToggleGroupModel<MainPageType> model)
    {
      activatedPageName.SetText(nameKey);
      deactivatedPageName.SetText(nameKey);
      model.CurrentPage.Subscribe(CurrentPageChanged).AddTo(gameObject);
    }

    private void CurrentPageChanged(MainPageType pageType)
    {
      activatedTab.gameObject.SetActive(pageType == toggleType);
      deactivatedTab.gameObject.SetActive(pageType != toggleType);
    }
  }

}