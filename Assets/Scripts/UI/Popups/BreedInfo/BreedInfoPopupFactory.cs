using Infrastructure.Services;
using Infrastructure.UI;
using Zenject;

namespace UI.Popups.BreedInfo
{
  public class BreedInfoPopupFactory
  {
    private readonly DiContainer _container;
    private readonly UIManager _uiManager;

    public BreedInfoPopupFactory(DiContainer container, UIManager uiManager)
    {
      _container = container;
      _uiManager = uiManager;
    }

    public UIInstance<BreedInfoPopupPresenter, BreedInfoPopupView> Create(BreedDetails breed)
    {
      var model = new BreedInfoPopupModel(breed);
      var view = _uiManager.ShowPopup<BreedInfoPopupView>();
      var presenter = _container.Instantiate<BreedInfoPopupPresenter>();

      _container.InjectGameObject(view.gameObject);
      presenter.Init(model, view);
      
      return new UIInstance<BreedInfoPopupPresenter, BreedInfoPopupView>(presenter, view);
    }
  }
}