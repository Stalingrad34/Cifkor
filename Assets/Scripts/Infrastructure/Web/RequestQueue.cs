using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using Cysharp.Threading.Tasks;

namespace Infrastructure.Web
{
    public class RequestQueue : IRequestQueue, IDisposable
    {
        private readonly Queue<RequestItem> _queue = new();
        private readonly HashSet<string> _queuedIds = new();

        private RequestItem _current;
        private CancellationTokenSource _currentCts;
        private bool _isProcessing;

        public bool Enqueue(string requestId, Func<CancellationToken, UniTask> request)
        {
            if (IsRunning(requestId) || IsQueued(requestId))
                return false;

            var item = new RequestItem(requestId, request);
            _queue.Enqueue(item);
            _queuedIds.Add(requestId);

            ProcessQueue().Forget();
            return true;
        }

        public bool Cancel(string requestId)
        {
            if (_current != null && _current.RequestId == requestId)
            {
                _currentCts?.Cancel();
                return true;
            }

            return false;
        }

        public bool RemovePending(string requestId)
        {
            if (_queue.Count == 0 || !_queuedIds.Contains(requestId))
                return false;

            var items = _queue.ToList();
            _queue.Clear();
            _queuedIds.Clear();

            var removed = false;

            foreach (var item in items)
            {
                if (item.RequestId == requestId)
                {
                    removed = true;
                    continue;
                }

                _queue.Enqueue(item);
                _queuedIds.Add(item.RequestId);
            }

            return removed;
        }

        public bool IsRunning(string requestId)
        {
            return _current != null && _current.RequestId == requestId;
        }

        public bool IsQueued(string requestId)
        {
            return _queuedIds.Contains(requestId);
        }

        private async UniTaskVoid ProcessQueue()
        {
            if (_isProcessing)
                return;

            _isProcessing = true;

            try
            {
                while (_queue.Count > 0)
                {
                    _current = _queue.Dequeue();
                    _queuedIds.Remove(_current.RequestId);

                    _currentCts?.Dispose();
                    _currentCts = new CancellationTokenSource();

                    try
                    {
                        await _current.Request(_currentCts.Token);
                    }
                    catch (OperationCanceledException)
                    {
                    }
                    catch (Exception e)
                    {
                        UnityEngine.Debug.LogException(e);
                    }
                    finally
                    {
                        _currentCts.Dispose();
                        _currentCts = null;
                        _current = null;
                    }
                }
            }
            finally
            {
                _isProcessing = false;
            }
        }

        public void Dispose()
        {
            _currentCts?.Cancel();
            _currentCts?.Dispose();
            _currentCts = null;

            _queue.Clear();
            _queuedIds.Clear();
            _current = null;
            _isProcessing = false;
        }

        private class RequestItem
        {
            public string RequestId { get; }
            public Func<CancellationToken, UniTask> Request { get; }

            public RequestItem(string requestId, Func<CancellationToken, UniTask> request)
            {
                RequestId = requestId;
                Request = request;
            }
        }
    }
}
