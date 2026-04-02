using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using Infrastructure.Installers;
using UniRx;

namespace Infrastructure.Services.Database
{
  public class DatabaseService : IInitializableService, IDisposable
  {
    public readonly ReactiveProperty<int> Currency = new();
    public readonly ReactiveProperty<int> Energy = new();

    private readonly EnergyConfig _energyConfig;
    private IDatabaseProcessor _databaseProcessor;
    private bool _canSave;
    private CancellationTokenSource _saveTokenSource;

    public DatabaseService(EnergyConfig energyConfig)
    {
      _energyConfig = energyConfig;
    }

    public async UniTask Init(CancellationToken token)
    {
      _databaseProcessor = GetDatabaseProcessor();
      await _databaseProcessor.Load(this);
      
      InitSaveProcessor();
    }

    private IDatabaseProcessor GetDatabaseProcessor()
    {
      return new PrefsDatabaseProcessor(_energyConfig);
    }

    private void InitSaveProcessor()
    {
      Currency.Subscribe(_ => _canSave = true);
      Energy.Subscribe(_ => _canSave = true);
      
      StartSaveProcessor().Forget();
    }

    private async UniTaskVoid StartSaveProcessor()
    {
      _saveTokenSource = new CancellationTokenSource();
      var token = _saveTokenSource.Token;

      while (true)
      {
        if (_canSave)
        {
          await _databaseProcessor.Save(this);
          _canSave = false;
        }
        
        await UniTask.Yield(token).SuppressCancellationThrow();
        if (token.IsCancellationRequested)
        {
          return;
        }
      }
    }

    public void Dispose()
    {
      _saveTokenSource?.Cancel();
      _saveTokenSource?.Dispose();
      _saveTokenSource = null;
    }
  }
}