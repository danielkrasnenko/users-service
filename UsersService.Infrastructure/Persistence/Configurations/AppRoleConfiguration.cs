using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using UsersService.Domain.Entities;
using UsersService.Domain.EntityConfigurationConstants;

namespace UsersService.Infrastructure.Persistence.Configurations;

public class AppRoleConfiguration : IEntityTypeConfiguration<AppRole>
{
    public void Configure(EntityTypeBuilder<AppRole> builder)
    {
        builder.ToTable("asp_net_roles");

        builder.Property(r => r.Name)
            .HasMaxLength(AppRoleConfigurationConstants.NameMaxLength);

        builder.Property(r => r.NormalizedName)
            .HasMaxLength(AppRoleConfigurationConstants.NameMaxLength);
    }
}