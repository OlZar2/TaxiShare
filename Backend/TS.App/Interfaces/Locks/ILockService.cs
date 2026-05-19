namespace TS.App.Interfaces.Locks;

public interface ILockService
{
    Task<ILock> AcquireAsync(string lockId, TimeSpan ttl);
}