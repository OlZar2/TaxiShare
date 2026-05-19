using RedLockNet;
using TS.App.Interfaces.Locks;
using TS.Redis.Adapters;

namespace TS.Redis.Locks;

public class RedisLockService(IDistributedLockFactory lockFactory) : ILockService
{
    public async Task<ILock> AcquireAsync(string lockId, TimeSpan ttl)
    {
        var red = await lockFactory.CreateLockAsync(lockId, ttl);
        return new RedLockAdapter(red);
    }
}