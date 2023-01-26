using System.Linq.Expressions;
using System.Reflection;
using Microsoft.EntityFrameworkCore;
using UsersService.Domain.Entities;

namespace UsersService.Infrastructure.Persistence;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<AppUser> Users { get; set; } = null!;

    public DbSet<RefreshToken> RefreshTokens { get; set; } = null!;
    
    public Task LoadRelatedEntityAsync<TEntity, TRelatedEntity>(TEntity entity, Expression<Func<TEntity, TRelatedEntity?>> expression,
        CancellationToken cancellationToken) where TEntity : class where TRelatedEntity : class
    {
        return Entry(entity).Reference(expression).LoadAsync(cancellationToken);
    }

    public Task LoadRelatedCollectionAsync<TEntity, TRelatedEntity>(TEntity entity, Expression<Func<TEntity, IEnumerable<TRelatedEntity>>> expression,
        CancellationToken cancellationToken, Expression<Func<TRelatedEntity, bool>>? condition = null) where TEntity : class where TRelatedEntity : class
    {
        var collection = Entry(entity).Collection(expression);

        return condition is null
            ? collection.LoadAsync(cancellationToken)
            : collection.Query().Where(condition).LoadAsync(cancellationToken);
    }
    
    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        builder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
    }
}