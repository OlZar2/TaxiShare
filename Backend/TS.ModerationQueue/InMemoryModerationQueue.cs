using System.Collections.Concurrent;
using TS.Notification.Interfaces;
using TS.Notification.Models;

namespace TS.ModerationQueue;

public class InMemoryModerationQueue : IModerationQueue
{
    private readonly ConcurrentQueue<ModerationJob> _queue = new();
    
    public void Enqueue(ModerationJob job) => _queue.Enqueue(job);
    public bool TryDequeue(out ModerationJob? job) => _queue.TryDequeue(out job);
}