using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SharedKernel.Utils.Constants;
using UsersService.Domain.Entities;
using UsersService.Domain.EntityConfigurationConstants;
using UsersService.Infrastructure.Utils.Database;

namespace UsersService.Infrastructure.Persistence.Configurations;

public class RefreshTokenConfiguration : IEntityTypeConfiguration<RefreshToken>
{
    public void Configure(EntityTypeBuilder<RefreshToken> builder)
    {
        builder.Property(t => t.Id)
            .HasValueGenerator<SequentialGuidGenerator>();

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

        builder.HasIndex(t => new { t.UserId, t.Value });

        builder.HasIndex(t => new { t.UserId, t.DeviceId }).IsUnique();
    }
}