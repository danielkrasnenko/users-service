using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SharedKernel.Utils.Constants;
using UsersService.Domain.Entities;

namespace UsersService.Infrastructure.Persistence.Configurations;

public class AppUserBlockConfiguration : IEntityTypeConfiguration<AppUserBlock>
{
    public void Configure(EntityTypeBuilder<AppUserBlock> builder)
    {
        builder.HasKey(b => new { b.InitiatorId, b.BlockedUserId });

        builder.Property(b => b.BlockedAt)
            .HasDefaultValueSql(PostgresValues.Now);
    }
}