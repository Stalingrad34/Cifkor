using Cysharp.Threading.Tasks;
using Infrastructure.Services;
using Infrastructure.UI;
using UI.GUI.Main;
using UnityEngine.SceneManagement;

namespace Infrastructure.States
{
  public class MainState : IEnterStateAsync, IExitState
  {
    private readonly MainGUIFactory _mainGuiFactory;
    private readonly ClickerService _clickerService;
    private readonly EnergyService _energyService;
    private GUIInstance<MainGUIPresenter, MainGUIView> _mainGUI;

    public MainState(MainGUIFactory mainGuiFactory, ClickerService clickerService, EnergyService energyService)
    {
      _mainGuiFactory = mainGuiFactory;
      _clickerService = clickerService;
      _energyService = energyService;
    }
    
    public async UniTask Enter()
    {
      await SceneManager.LoadSceneAsync("Scenes/Main");
      
      _mainGUI = _mainGuiFactory.Create();
      _clickerService.StartTimer();
      _energyService.StartTimer();
    }

    public void Exit()
    {
      _mainGUI.Release();
      _clickerService.Dispose();
      _energyService.Dispose();
    }
  }
}
