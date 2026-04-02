using Infrastructure.Services;
using Infrastructure.Services.Database;
using Infrastructure.States;
using Infrastructure.UI;
using Infrastructure.Web;
using UI.GUI.Main;
using UI.Popups.BreedInfo;
using Zenject;

namespace Infrastructure.Installers
{
  public class GameInstaller : MonoInstaller
  {
    public override void InstallBindings()
    {
      Container.BindInterfacesAndSelfTo<Bootstrapper>().AsSingle();
      
      Container.Bind<IAssetProvider>().To<ResourcesAssetProvider>().AsSingle();
      Container.Bind<UIManager>().FromComponentInHierarchy().AsSingle();

      Container.Bind<MainGUIPresenter>().AsTransient();
      Container.Bind<MainGUIFactory>().AsSingle();
      
      Container.Bind<BreedInfoPopupPresenter>().AsSingle();
      Container.Bind<BreedInfoPopupFactory>().AsSingle();
      
      Container.Bind<StateMachine>().AsSingle();
      Container.Bind<LoadingState>().AsSingle();
      Container.Bind<MainState>().AsSingle();
      
      Container.Bind<IRequestQueue>().To<RequestQueue>().AsSingle();
      
      Container.Bind<DatabaseService>().AsSingle();
      Container.Bind<LocalizationService>().AsSingle();
      Container.Bind<ClickerService>().AsSingle();
      Container.Bind<EnergyService>().AsSingle();
      Container.Bind<WeatherService>().AsSingle();
      Container.Bind<DogsService>().AsSingle();
    }
  }
}