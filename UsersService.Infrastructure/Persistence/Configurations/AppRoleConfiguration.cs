using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SharedKernel.EntityConfigurationConstants;
using UsersService.Domain.Entities;

namespace UsersService.Infrastructure.Persistence.Configurations;

public class AppRoleConfiguration : IEntityTypeConfiguration<AppRole>
{
    public void Configure(EntityTypeBuilder<AppRole> builder)
    {
        builder.Property(r => r.Name)
            .HasMaxLength(CommonConfigurationConstants.NameMaxLength);

        builder.Property(r => r.NormalizedName)
            .HasMaxLength(CommonConfigurationConstants.NameMaxLength);

        builder.Ignore(r => r.ConcurrencyStamp);
    }
}