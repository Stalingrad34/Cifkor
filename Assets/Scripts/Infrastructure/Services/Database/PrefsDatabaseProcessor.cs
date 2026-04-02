using Cysharp.Threading.Tasks;
using Infrastructure.Installers;
using UnityEngine;

namespace Infrastructure.Services.Database
{
  public class PrefsDatabaseProcessor : IDatabaseProcessor
  {
    private const string CURRENCY_KEY = "currency";
    private const string ENERGY_KEY = "energy";
    
    private readonly EnergyConfig _energyConfig;

    public PrefsDatabaseProcessor(EnergyConfig energyConfig)
    {
      _energyConfig = energyConfig;
    }
    
    public async UniTask Load(DatabaseService database)
    {
      database.Currency.Value = PlayerPrefs.GetInt(CURRENCY_KEY, 0);
      database.Energy.Value = PlayerPrefs.GetInt(ENERGY_KEY, _energyConfig.InitialEnergy);
      
      await UniTask.Yield();
    }

    public async UniTask Save(DatabaseService database)
    {
      PlayerPrefs.SetInt(CURRENCY_KEY, database.Currency.Value);
      PlayerPrefs.SetInt(ENERGY_KEY, database.Energy.Value);
      
      await UniTask.Yield();
    }
  }
}