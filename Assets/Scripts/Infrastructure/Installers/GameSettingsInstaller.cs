using System;
using UnityEngine;
using Zenject;

namespace Infrastructure.Installers
{
  [CreateAssetMenu(menuName = "Data/GameSettings")]
  public class GameSettingsInstaller : ScriptableObjectInstaller<GameSettingsInstaller>
  {
    public ClickerConfig Clicker;
    public EnergyConfig Energy;
    public WeatherConfig Weather;
    public DogsConfig Dogs;
    
    public override void InstallBindings()
    {
      Container.BindInstance(Clicker).IfNotBound();
      Container.BindInstance(Energy).IfNotBound();
      Container.BindInstance(Weather).IfNotBound();
      Container.BindInstance(Dogs).IfNotBound();
    }
  }
  
  [Serializable]
  public class ClickerConfig
  {
    [Tooltip("Сколько дает ручной тап")] 
    public int TapReward;
      
    [Tooltip("Сколько даёт автосбор")] 
    public int AutoCollectReward;
      
    [Tooltip("Интервал на автонажатие")] 
    public float AutoCollectIntervalSeconds;
      
    [Tooltip("Цена ручного нажатия")] 
    public int TapEnergyCost;
      
    [Tooltip("Цена автосбора")] 
    public int AutoCollectEnergyCost;
  }
  
  [Serializable]
  public class EnergyConfig
  {
    [Tooltip("Максимум энергии")] 
    public int MaxEnergy;
      
    [Tooltip("Стартовая энергия")] 
    public int InitialEnergy;
      
    [Tooltip("Количество восстонавливаемой энергии")] 
    public int EnergyRestoreAmount;
      
    [Tooltip("Интервал на восстановление энергии")] 
    public float EnergyRestoreIntervalSeconds;
  }
  
  [Serializable]
  public class WeatherConfig
  {
    [Tooltip("Адрес запроса")] 
    public string Uri;
      
    [Tooltip("Интервал на отправку запроса")] 
    public int RequestIntervalSeconds;
  }
  
  [Serializable]
  public class DogsConfig
  {
    [Tooltip("Адрес запроса")] 
    public string Uri;

    [Tooltip("Запрашиваемое кол-во пород")]
    public string Size;
  }
}