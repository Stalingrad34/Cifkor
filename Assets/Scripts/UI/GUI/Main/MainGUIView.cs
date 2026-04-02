using System.Collections.Generic;
using Infrastructure.UI;
using UI.GUI.Main.Economy;
using UI.GUI.Main.Pages;
using UI.ToggleGroup;
using UnityEngine;

namespace UI.GUI.Main
{
  public class MainGUIView : GUIViewBase
  {
    [SerializeField] private ClickerPageView clickerPageView;
    [SerializeField] private WeatherPageView weatherPageView;
    [SerializeField] private FactsPageView factsPageView;
    [SerializeField] private EconomyView economyView;
    [SerializeField] private List<PageButtonView> pageButtons;
    
    public ClickerPageView ClickerPageView => clickerPageView;
    public WeatherPageView WeatherPageView => weatherPageView;
    public FactsPageView FactsPageView => factsPageView;
    public EconomyView EconomyView => economyView;
        
    public void SetActivePage(MainPageType pageType)
    {
      clickerPageView.gameObject.SetActive(pageType == MainPageType.Clicker);
      weatherPageView.gameObject.SetActive(pageType == MainPageType.Weather);
      factsPageView.gameObject.SetActive(pageType == MainPageType.Facts);
    }
        
    public void UpdateToggleGroup(ToggleGroupModel<MainPageType> toggleGroup)
    {
      foreach (var pageButton in pageButtons)
      {
        pageButton.Init(toggleGroup);
      }
    }
  }
}
