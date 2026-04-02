using Cysharp.Threading.Tasks;
using Infrastructure.States;
using Zenject;

namespace Infrastructure
{
    public class Bootstrapper : IInitializable
    {
        private readonly StateMachine _stateMachine;

        public Bootstrapper(StateMachine stateMachine)
        {
            _stateMachine = stateMachine;
        }

        public void Initialize()
        {
            _stateMachine.EnterAsync<LoadingState>().Forget();
        }
    }
}