using System;
using System.Threading;
using Cysharp.Threading.Tasks;

namespace Infrastructure.Web
{
  public interface IRequestQueue
  {
    bool Enqueue(string requestId, Func<CancellationToken, UniTask> request);
    bool Cancel(string requestId);
    bool RemovePending(string requestId);
  }
}