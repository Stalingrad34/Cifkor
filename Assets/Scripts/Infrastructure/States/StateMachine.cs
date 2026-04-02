using Cysharp.Threading.Tasks;
using Zenject;

namespace Infrastructure.States
{
    public class StateMachine
    {
        private IState _currentState;
        private DiContainer _container;

        public StateMachine(DiContainer container)
        {
            _container = container;
        }
        
        public void Enter<TState>() where TState: class, IEnterState
        {
            var state = ChangeState<TState>();
            state.Enter();
        }
        
        public void Enter<TState, TArgs>(TArgs args) where TState: class, IEnterStateArgs<TArgs>
        {
            var state = ChangeState<TState>();
            state.Enter(args);
        }
        
        public async UniTask EnterAsync<TState>() where TState: class, IEnterStateAsync
        {
            if (_currentState is IExitStateAsync exitStateAsync)
                await exitStateAsync.ExitAsync();
            
            if (_currentState is IExitState exitState)
                exitState.Exit();
            
            var state = ChangeStateAsync<TState>();
            await state.Enter();
            await UniTask.Yield();
        }
        
        public async UniTask EnterAsync<TState, TArgs>(TArgs args) where TState: class, IEnterStateArgsAsync<TArgs>
        {
            var state = ChangeState<TState>();
            await state.Enter(args);
        }

        private TState ChangeState<TState>() where TState : class, IState
        {
            if (_currentState is IExitState exitState)
                exitState.Exit();
            
            _currentState = _container.Resolve<TState>();
            return (TState)_currentState;
        }
        
        private TState ChangeStateAsync<TState>() where TState : class, IState
        {
            _currentState = _container.Resolve<TState>();;
            return (TState)_currentState;
        }
    }
}