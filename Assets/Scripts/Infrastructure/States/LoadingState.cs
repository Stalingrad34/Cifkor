using System.Threading;
using Cysharp.Threading.Tasks;
using Infrastructure.Services.Database;

namespace Infrastructure.States
{
  public class LoadingState : IEnterStateAsync, IExitState
  {
    private readonly StateMachine _stateMachine;
    private readonly DatabaseService _databaseService;
    private CancellationTokenSource _cts;

    public LoadingState(StateMachine stateMachine, DatabaseService databaseService)
    {
      _stateMachine = stateMachine;
      _databaseService = databaseService;
    }
    
    public async UniTask Enter()
    {
      CancelToken();
      _cts = new CancellationTokenSource();
      var token = _cts.Token;
      
      await _databaseService.Init(token);
      if (token.IsCancellationRequested)
        return;
      
      _stateMachine.EnterAsync<MainState>().Forget();
    }

    public void Exit()
    {
      CancelToken();
      _cts = null;
    }

    private void CancelToken()
    {
      _cts?.Cancel();
      _cts?.Dispose();
    }
  }
}