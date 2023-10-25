using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using UsersService.Domain.Entities;

namespace UsersService.Infrastructure.Persistence.Configurations;

public class UserAppRoleConfiguration : IEntityTypeConfiguration<UserAppRole>
{
    public void Configure(EntityTypeBuilder<UserAppRole> builder)
    {
        builder.ToTable("asp_net_user_roles");

        builder.HasOne(r => r.User)
            .WithMany(u => u.UserRoles)
            .HasForeignKey(r => r.UserId);

        builder.HasOne(ur => ur.Role)
            .WithMany(r => r.UserRoles)
            .HasForeignKey(ur => ur.RoleId);
    }
}