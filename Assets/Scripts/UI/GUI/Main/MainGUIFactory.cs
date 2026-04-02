using Infrastructure.UI;
using Zenject;

namespace UI.GUI.Main
{
  public class MainGUIFactory
  {
    private readonly DiContainer _container;
    private readonly UIManager _uiManager;

    public MainGUIFactory(DiContainer container, UIManager uiManager)
    {
      _container = container;
      _uiManager = uiManager;
    }

    public GUIInstance<MainGUIPresenter, MainGUIView> Create()
    {
      var model = new MainGUIModel();
      var view = _uiManager.ShowGUI<MainGUIView>();
      var presenter = _container.Instantiate<MainGUIPresenter>();

      _container.InjectGameObject(view.gameObject);
      presenter.Init(model, view);
      
      return new  GUIInstance<MainGUIPresenter, MainGUIView>(presenter, view);
    }
  }
}