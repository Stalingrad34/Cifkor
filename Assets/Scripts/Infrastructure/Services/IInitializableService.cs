using System.Threading;
using Cysharp.Threading.Tasks;

namespace Infrastructure.Services
{
  public interface IInitializableService : IService
  {
    UniTask Init(CancellationToken token);
  }
}