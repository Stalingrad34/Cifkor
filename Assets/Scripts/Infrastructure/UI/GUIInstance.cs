namespace Infrastructure.UI
{
  public class GUIInstance<TPresenter, TView> where TPresenter : GUIPresenter where TView : GUIViewBase
  {
    private readonly TPresenter _presenter;
    private readonly TView _view;

    public GUIInstance(TPresenter presenter, TView view)
    {
      _presenter = presenter;
      _view = view;
    }

    public void Release()
    {
      _presenter.Dispose();

      if (_view)
        UnityEngine.Object.Destroy(_view.gameObject);
    }
  }
}