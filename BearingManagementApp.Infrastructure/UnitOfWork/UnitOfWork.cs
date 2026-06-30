using BearingManagementApp.Domain.Repositories;
using BearingManagementApp.Domain.UnitOfWork;
using BearingManagementApp.Infrastructure.Data;
using BearingManagementApp.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore.Storage;

namespace BearingManagementApp.Infrastructure.UnitOfWork;

/// <summary>
/// Unit of Work implementation for managing transactions and repositories.
/// </summary>
public class UnitOfWork : IUnitOfWork
{
    private readonly BearingManagementDbContext _context;
    private IBearingRepository? _bearingRepository;
    private IDbContextTransaction? _transaction;

    public UnitOfWork(BearingManagementDbContext context)
    {
        _context = context;
    }

    public IBearingRepository BearingRepository =>
        _bearingRepository ??= new BearingRepository(_context);

    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task BeginTransactionAsync(CancellationToken cancellationToken = default)
    {
        _transaction = await _context.Database.BeginTransactionAsync(cancellationToken);
    }

    public async Task CommitTransactionAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            await SaveChangesAsync(cancellationToken);
            if (_transaction is not null)
            {
                await _transaction.CommitAsync(cancellationToken);
            }
        }
        catch
        {
            await RollbackTransactionAsync(cancellationToken);
            throw;
        }
        finally
        {
            if (_transaction is not null)
            {
                await _transaction.DisposeAsync();
                _transaction = null;
            }
        }
    }

    public async Task RollbackTransactionAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            if (_transaction is not null)
            {
                await _transaction.RollbackAsync(cancellationToken);
            }
        }
        finally
        {
            if (_transaction is not null)
            {
                await _transaction.DisposeAsync();
                _transaction = null;
            }
        }
    }

    public async ValueTask DisposeAsync()
    {
        if (_transaction is not null)
        {
            await _transaction.DisposeAsync();
        }

        await _context.DisposeAsync();
    }
}
