using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SharedKernel.Utils.Constants;
using UsersService.Domain.Entities;
using UsersService.Domain.EntityConfigurationConstants;

namespace UsersService.Infrastructure.Persistence.Configurations;

public class RefreshTokenConfiguration : IEntityTypeConfiguration<RefreshToken>
{
    public void Configure(EntityTypeBuilder<RefreshToken> builder)
    {
        builder.Property(t => t.Id)
            .UseIdentityAlwaysColumn();

        builder.HasIndex(t => t.Value);

        builder.HasIndex(t => t.DeviceId);

        builder.Property(t => t.Value)
            .HasMaxLength(RefreshTokenConfigurationConstants.ValueMaxLength);

        builder.Property(t => t.DeviceName)
            .HasMaxLength(RefreshTokenConfigurationConstants.DeviceNameMaxLength);

        builder.Property(t => t.LocationName)
            .HasMaxLength(RefreshTokenConfigurationConstants.LocationNameMaxLength);

        builder.Property(t => t.CreatedAt)
            .HasDefaultValueSql(PostgresValues.Now);

        builder.Property(t => t.LastModifiedAt)
            .HasDefaultValueSql(PostgresValues.Now);
    }
}