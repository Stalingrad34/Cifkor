using System;
using Infrastructure.Installers;
using Infrastructure.Services.Database;
using UniRx;

namespace Infrastructure.Services
{
  public class ClickerService : IService, IDisposable
  {
    private readonly ClickerConfig _clickerConfig;
    private readonly DatabaseService _databaseService;
    private readonly CompositeDisposable _disposables = new();

    public ClickerService(ClickerConfig clickerConfig, DatabaseService databaseService )
    {
      _databaseService = databaseService;
      _clickerConfig = clickerConfig;
    }
    
    public void StartTimer()
    {
      Observable.Interval(TimeSpan.FromSeconds(_clickerConfig.AutoCollectIntervalSeconds))
        .Subscribe(_ => OnAutoCollect())
        .AddTo(_disposables);
    }

    private void OnAutoCollect()
    {
      if (_databaseService.Energy.Value < _clickerConfig.AutoCollectEnergyCost)
        return;

      _databaseService.Energy.Value -= _clickerConfig.AutoCollectEnergyCost;
      _databaseService.Currency.Value +=  _clickerConfig.AutoCollectReward;
    }

    public void Dispose()
    {
      _disposables.Dispose();
    }
  }
}