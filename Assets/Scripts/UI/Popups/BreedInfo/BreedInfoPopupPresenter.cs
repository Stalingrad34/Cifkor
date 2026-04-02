using Infrastructure.Extensions;
using Infrastructure.UI;
using UniRx;

namespace UI.Popups.BreedInfo
{
  public class BreedInfoPopupPresenter : PopupPresenter<BreedInfoPopupModel, BreedInfoPopupView>
  {
    protected override void Bind()
    {
      Model.Title.SubscribeToTMP(View.Title).AddTo(Disposables);
      Model.Description.SubscribeToTMP(View.Description).AddTo(Disposables);
      View.ActionBtn.OnClick(Close).AddTo(Disposables);
    }
  }
}