namespace TS.App.Interfaces.Locks;

public interface ILock : IAsyncDisposable
{
    public bool IsAcquired { get; }
}