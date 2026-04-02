using System;
using Infrastructure.Installers;
using Infrastructure.Services.Database;
using UniRx;
using UnityEngine;

namespace Infrastructure.Services
{
  public class EnergyService : IService, IDisposable
  {
    private readonly EnergyConfig _energyConfig;
    private readonly DatabaseService _databaseService;
    private readonly CompositeDisposable _disposables = new();

    public EnergyService(EnergyConfig energyConfig, DatabaseService databaseService)
    {
      _energyConfig = energyConfig;
      _databaseService = databaseService;
    }
    
    public void StartTimer()
    {
      Observable.Interval(TimeSpan.FromSeconds(_energyConfig.EnergyRestoreIntervalSeconds))
        .Subscribe(_ => RestoreEnergy())
        .AddTo(_disposables);
    }
    
    private void RestoreEnergy()
    {
      _databaseService.Energy.Value = Mathf.Min(_databaseService.Energy.Value + _energyConfig.EnergyRestoreAmount, _energyConfig.MaxEnergy);
    }

    public void Dispose()
    {
      _disposables.Dispose();
    }
  }
}