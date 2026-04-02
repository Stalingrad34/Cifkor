using Infrastructure.Installers;
using Infrastructure.Services;
using Infrastructure.Services.Database;
using Infrastructure.UI;
using Infrastructure.Web;
using UI.GUI.Main.Economy;
using UI.GUI.Main.Pages;
using UI.Popups.BreedInfo;
using UniRx;

namespace UI.GUI.Main
{
  public class MainGUIPresenter : GUIPresenter<MainGUIModel, MainGUIView>
  {
    private readonly ClickerPagePresenter _clickerPagePresenter;
    private readonly WeatherPagePresenter _weatherPagePresenter;
    private readonly FactsPagePresenter _factsPagePresenter;
    private readonly EconomyPresenter _economyPresenter;
    private readonly DatabaseService _databaseService;

    public MainGUIPresenter(ClickerConfig clickerConfig, WeatherConfig weatherConfig, 
      DatabaseService databaseService, WeatherService weatherService, DogsService dogsService, 
      IRequestQueue requestQueue, BreedInfoPopupFactory breedInfoFactory)
    {
      _databaseService = databaseService;
      _clickerPagePresenter = new ClickerPagePresenter(clickerConfig);
      _weatherPagePresenter = new WeatherPagePresenter(weatherService, requestQueue, weatherConfig);
      _factsPagePresenter = new FactsPagePresenter(dogsService, requestQueue, breedInfoFactory);
      _economyPresenter = new EconomyPresenter();
    }

    protected override void Bind()
    {
      InitPages();
      InitEconomy();
      BindUI();
    }

    private void InitPages()
    {
      _clickerPagePresenter.Init(new ClickerPageModel(_databaseService), View.ClickerPageView);
      _weatherPagePresenter.Init(new WeatherPageModel(), View.WeatherPageView);
      _factsPagePresenter.Init(new FactsPageModel(), View.FactsPageView);
    }

    private void InitEconomy()
    {
      _economyPresenter.Init(new EconomyModel(_databaseService), View.EconomyView);
    }

    private void BindUI()
    {
      Model.CurrentPage.Subscribe(OnPageChanged).AddTo(Disposables);
      Model.ToggleGroup.Subscribe(View.UpdateToggleGroup).AddTo(Disposables);
    }

    private void OnPageChanged(MainPageType pageType)
    {
      View.SetActivePage(pageType);

      if (pageType == MainPageType.Weather)
        _weatherPagePresenter.EnterTab();
      else
        _weatherPagePresenter.ExitTab();
      
      if (pageType == MainPageType.Facts)
        _factsPagePresenter.EnterTab();
      else
        _factsPagePresenter.ExitTab();
    }

    public override void Dispose()
    {
      base.Dispose();
      _clickerPagePresenter.Dispose();
      _weatherPagePresenter.Dispose();
      _factsPagePresenter.Dispose();
    }
  }
}