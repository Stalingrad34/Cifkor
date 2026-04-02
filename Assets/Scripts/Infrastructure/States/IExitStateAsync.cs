using Cysharp.Threading.Tasks;

namespace Infrastructure.States
{
  public interface IExitStateAsync
  {
    UniTask ExitAsync();
  }
}