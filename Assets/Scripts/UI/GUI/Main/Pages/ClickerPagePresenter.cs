using System;
using Infrastructure.Extensions;
using Infrastructure.Installers;
using Infrastructure.UI;
using UniRx;

namespace UI.GUI.Main.Pages
{
  public class ClickerPagePresenter : GUIPresenter<ClickerPageModel, ClickerPageView>
  {
    private readonly ClickerConfig _config;

    public ClickerPagePresenter(ClickerConfig config)
    {
        _config = config;
    }

    protected override void Bind()
    {
      BindView();
    }

    private void BindView()
    {
      View.ActionBtn.OnClick(OnTap).AddTo(Disposables);
      Model.ClickBtnText.SubscribeToButtonText(View.ActionBtn).AddTo(Disposables);
      Model.PlayAddCurrencyVFX.SubscribeCommand(View.PlayClickVfx).AddTo(Disposables);
    }

    private void OnTap()
    {
      if (!Model.TrySpendEnergy(_config.TapEnergyCost))
        return;

      Model.AddCurrency(_config.TapReward);
    }
  }
}