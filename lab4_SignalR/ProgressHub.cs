using Microsoft.AspNetCore.SignalR;
using System.Collections.Concurrent;

namespace lab4_SignalR
{
    public class ProgressHub : Hub
    {
        public static readonly ConcurrentDictionary<string, CancellationTokenSource> CtsStorage = new();
        public override Task OnDisconnectedAsync(Exception? exception)
        {
            if (CtsStorage.TryRemove(Context.ConnectionId, out var cts))
            {
                cts.Cancel();
                cts.Dispose();
            }
            return base.OnDisconnectedAsync(exception);
        }
        public void CancelProcessing()
        {
            if (CtsStorage.TryRemove(Context.ConnectionId, out var cts))
            {
                cts.Cancel();
                cts.Dispose();
            }
        }
    }
}
