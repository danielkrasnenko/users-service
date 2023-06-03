using Microsoft.EntityFrameworkCore.Storage;
using UsersService.Core.Repositories;

namespace UsersService.Infrastructure.Persistence.Repositories;

public class RepositoryBase : IRepository
{
    protected readonly AppDbContext Context;

    protected IDbContextTransaction? Transaction;

    public RepositoryBase(AppDbContext context)
    {
        Context = context;
    }

    public async ValueTask DisposeAsync()
    {
        if (Transaction is not null)
        {
            await Transaction.DisposeAsync();
        }

        await Context.DisposeAsync();
        GC.SuppressFinalize(this);
    }

    public virtual async Task BeginTransactionAsync()
    {
        Transaction = await Context.Database.BeginTransactionAsync();
    }

    public virtual async ValueTask CommitTransactionAsync()
    {
        if (Transaction is not null)
        {
            await Transaction.CommitAsync();
        }
    }

    public virtual async ValueTask RollBackTransactionAsync()
    {
        if (Transaction is not null)
        {
            await Transaction.RollbackAsync();
        }
    }
}