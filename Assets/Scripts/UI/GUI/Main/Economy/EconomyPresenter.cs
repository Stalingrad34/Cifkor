using Infrastructure.Extensions;
using Infrastructure.UI;
using UniRx;

namespace UI.GUI.Main.Economy
{
  public class EconomyPresenter : GUIPresenter<EconomyModel, EconomyView>
  {
    protected override void Bind()
    {
      Model.CurrencyCount.SubscribeToTMP(View.CurrencyCount).AddTo(Disposables);
      Model.EnergyCount.SubscribeToTMP(View.EnergyCount).AddTo(Disposables);
    }
  }
}