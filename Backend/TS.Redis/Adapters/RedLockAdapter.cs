using RedLockNet;
using TS.App.Interfaces.Locks;

namespace TS.Redis.Adapters;

internal sealed class RedLockAdapter(IRedLock inner) : ILock
{
    public bool IsAcquired => inner.IsAcquired;

    public ValueTask DisposeAsync()
    {
        return inner.DisposeAsync();
    }
}