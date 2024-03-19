using System.Reflection;
using MassTransit;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using SharedKernel.Enums;
using UsersService.Domain.Entities;
using UsersService.Domain.Enums;

namespace UsersService.Infrastructure.Persistence;

public class AppDbContext : IdentityDbContext<User, AppRole, Guid, IdentityUserClaim<Guid>, UserAppRole, UserLogin, IdentityRoleClaim<Guid>, IdentityUserToken<Guid>>
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<RefreshToken> RefreshTokens { get; set; } = null!;

    public DbSet<PhoneNumberConfirmation> PhoneNumberConfirmations { get; set; } = null!;

    public DbSet<EmailConfirmation> EmailConfirmations { get; set; } = null!;

    public DbSet<UserBlock> UserBlocks { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<IdentityUserToken<Guid>>().ToTable("asp_net_user_tokens");
        builder.Entity<UserLogin>().ToTable("asp_net_user_logins");
        builder.Entity<IdentityUserClaim<Guid>>().ToTable("asp_net_user_claims");
        builder.Entity<IdentityRoleClaim<Guid>>().ToTable("asp_net_role_claims");

        builder.AddInboxStateEntity();
        builder.AddOutboxMessageEntity();
        builder.AddOutboxStateEntity();

        builder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());

        builder.HasPostgresEnum<UserStatus>();
        builder.HasPostgresEnum<AppLanguage>();
        builder.HasPostgresEnum<ExternalAuthService>();
    }
}