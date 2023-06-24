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
            .IsRequired()
            .HasMaxLength(CommonConfigurationConstants.NameMaxLength);

        builder.Property(r => r.NormalizedName)
            .IsRequired()
            .HasMaxLength(CommonConfigurationConstants.NameMaxLength);
    }
}