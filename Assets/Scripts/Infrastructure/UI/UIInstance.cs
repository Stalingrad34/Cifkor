using Game.Scripts.UI;
using Infrastructure.Extensions;
using UniRx;

namespace Infrastructure.UI
{
  public class UIInstance<TPresenter, TView> where TPresenter : PopupPresenter where TView : PopupViewBase
  {
    private readonly TPresenter _presenter;
    private readonly TView _view;
    private readonly CompositeDisposable _disposables = new();

    public UIInstance(TPresenter presenter, TView view)
    {
      _presenter = presenter;
      _view = view;

      presenter.Close.SubscribeCommand(Release).AddTo(_disposables);
    }

    public void Release()
    {
      _disposables.Dispose();
      _presenter.Dispose();

      if (_view)
        UnityEngine.Object.Destroy(_view.gameObject);
    }
  }
}