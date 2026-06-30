using BearingManagementApp.Domain.Repositories;

namespace BearingManagementApp.Domain.UnitOfWork;

/// <summary>
/// Unit of Work pattern interface for managing transactions and repositories.
/// </summary>
public interface IUnitOfWork : IAsyncDisposable
{
    IBearingRepository BearingRepository { get; }
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    Task BeginTransactionAsync(CancellationToken cancellationToken = default);
    Task CommitTransactionAsync(CancellationToken cancellationToken = default);
    Task RollbackTransactionAsync(CancellationToken cancellationToken = default);
}
