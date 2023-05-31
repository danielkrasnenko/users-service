using System.Linq.Expressions;
using System.Reflection;
using Microsoft.EntityFrameworkCore;
using SharedKernel.Enums;
using UsersService.Domain.Entities;
using UsersService.Domain.Enums;

namespace UsersService.Infrastructure.Persistence;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<AppUser> Users { get; set; } = null!;

    public DbSet<AppUserLogin> UserLogins { get; set; } = null!;

    public DbSet<RefreshToken> RefreshTokens { get; set; } = null!;

    public DbSet<PhoneNumberConfirmation> PhoneNumberConfirmations { get; set; } = null!;

    public DbSet<EmailConfirmation> EmailConfirmations { get; set; } = null!;

    public DbSet<PasswordResetByEmailConfirmation> PasswordResetByEmailConfirmations { get; set; } = null!;

    public DbSet<PasswordResetByPhoneNumberConfirmation> PasswordResetByPhoneNumberConfirmations { get; set; } = null!;

    public DbSet<AppUserBlock> UserBlocks { get; set; } = null!;

    public DbSet<AppUserReport> UserReports { get; set; } = null!;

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
        builder.Ignore(typeof(AppUserReport));

        builder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());

        builder.HasPostgresEnum<AppUserStatus>();
        builder.HasPostgresEnum<Language>();
        builder.HasPostgresEnum<ExternalAuthService>();
    }
}