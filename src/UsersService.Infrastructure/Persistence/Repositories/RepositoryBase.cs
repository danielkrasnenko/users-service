using Microsoft.EntityFrameworkCore.Storage;
using UsersService.Core.Repositories;

namespace UsersService.Infrastructure.Persistence.Repositories;

public class RepositoryBase : IRepository
{
    protected readonly AppDbContext Context;

    private IDbContextTransaction? _transaction;

    public RepositoryBase(AppDbContext context)
    {
        Context = context;
    }

    public async ValueTask DisposeAsync()
    {
        if (_transaction is not null)
        {
            await _transaction.DisposeAsync();
        }

        await Context.DisposeAsync();
        GC.SuppressFinalize(this);
    }

    public async Task BeginTransactionAsync()
    {
        if (_transaction is not null)
        {
            await _transaction.DisposeAsync();
        }

        _transaction = await Context.Database.BeginTransactionAsync();
    }

    public async ValueTask CommitTransactionAsync()
    {
        if (_transaction is not null)
        {
            await _transaction.CommitAsync();
        }
    }

    public async ValueTask RollBackTransactionAsync()
    {
        if (_transaction is not null)
        {
            await _transaction.RollbackAsync();
        }
    }
}