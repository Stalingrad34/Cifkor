using Infrastructure.Services.Database;
using Infrastructure.UI;
using UniRx;

namespace UI.GUI.Main.Economy
{
  public class EconomyModel : GUIModel
  {
    public readonly ReactiveProperty<int> CurrencyCount;
    public readonly ReactiveProperty<int> EnergyCount;

    public EconomyModel(DatabaseService databaseService)
    {
      CurrencyCount = databaseService.Currency;
      EnergyCount = databaseService.Energy;
    }
  }
}