using Cysharp.Threading.Tasks;

namespace Infrastructure.States
{
  public interface IEnterStateAsync : IState
  {
    UniTask Enter();
  }
}