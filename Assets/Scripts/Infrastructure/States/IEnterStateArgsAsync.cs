using Cysharp.Threading.Tasks;

namespace Infrastructure.States
{
  public interface IEnterStateArgsAsync<in T> : IState
  {
    UniTask Enter(T args);
  }
}