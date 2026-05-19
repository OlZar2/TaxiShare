using TS.Notification.Models;

namespace TS.Notification.Interfaces;

public interface IModerationQueue
{
    void Enqueue(ModerationJob job);
    bool TryDequeue(out ModerationJob? job);
}