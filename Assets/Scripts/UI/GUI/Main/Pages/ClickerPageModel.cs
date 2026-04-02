using Infrastructure.Custom;
using Infrastructure.Services.Database;
using Infrastructure.UI;
using UniRx;

namespace UI.GUI.Main.Pages
{
  public class ClickerPageModel : GUIModel
  {
    public readonly ReactiveProperty<TextData> ClickBtnText = new();
    public readonly ReactiveProperty<int> Energy;
    public readonly ReactiveProperty<int> Currency;
    public readonly ReactiveCommand PlayAddCurrencyVFX = new();

    public ClickerPageModel(DatabaseService database)
    {
      Energy = database.Energy;
      Currency = database.Currency;
      
      ClickBtnText.Value = "Click";
    }

    public bool TrySpendEnergy(int amount)
    {
      if (Energy.Value < amount)
        return false;

      Energy.Value -= amount;
      return true;
    }
    
    public void AddCurrency(int amount)
    {
      Currency.Value += amount;
      PlayAddCurrencyVFX.Execute();
    }
  }
}
