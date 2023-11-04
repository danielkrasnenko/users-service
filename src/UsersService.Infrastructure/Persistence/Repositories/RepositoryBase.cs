using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore.ChangeTracking;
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

    protected EntityEntry<TEntity> MoveEntityForUpdateAndResetState<TEntity>(TEntity entity,
        Func<EntityEntry<TEntity>, bool> predicate) where TEntity : class  
    {
        Context.Update(entity);

        var modifiedEntry = Context.ChangeTracker
            .Entries<TEntity>()
            .First(predicate);

        foreach (var modifiedEntryProperty in modifiedEntry.Properties)
        {
            modifiedEntryProperty.IsModified = false;
        }

        foreach (var modifiedEntryNavigation in modifiedEntry.Navigations)
        {
            modifiedEntryNavigation.IsModified = false;
        }

        return modifiedEntry;
    }

    protected void MarkEntityPropertyAsModified<TEntity, TProperty>(EntityEntry<TEntity> modifiedEntry,
        Expression<Func<TEntity, TProperty>> propertyExpression) where TEntity : class
    {
        modifiedEntry.Property(propertyExpression).IsModified = true;
    }

    protected void MarkEntityNavigationAsModified<TEntity>(EntityEntry<TEntity> modifiedEntry,
        string navigationName) where TEntity : class
    {
        modifiedEntry.Navigation(navigationName).IsModified = true;
    }
}