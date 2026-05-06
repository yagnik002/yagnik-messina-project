namespace Rishvi.Modules.Core.Data;

/// <summary>
/// Unit Of Work
/// </summary>
public interface IUnitOfWork : IDisposable
{
    SqlContext Context { get; }
    void Commit();
    Task CommitAsync();
}

/// <summary>
/// Unit Of Work
/// </summary>
public class UnitOfWork : Disposable, IUnitOfWork
{
    public SqlContext Context { get; }

    public UnitOfWork(SqlContext dataContext)
    {
        Context = dataContext;
    }

    /// <summary>
    /// Commit
    /// </summary>
    public void Commit()
    {
        Context.SaveChanges();
    }

    /// <summary>
    /// Dispose Core
    /// </summary>
    protected override void DisposeCore()
    {
        Context?.Dispose();
        base.DisposeCore();
    }

    /// <summary>
    /// Commit Async
    /// </summary>
    /// <returns></returns>
    public async Task CommitAsync()
    {
        await Context.SaveChangesAsync();
    }
}
