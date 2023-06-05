using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SharedKernel.EntityConfigurationConstants;
using SharedKernel.Utils.Constants;
using UsersService.Domain.Entities;
using UsersService.Domain.EntityConfigurationConstants;

namespace UsersService.Infrastructure.Persistence.Configurations;

public class PasswordResetConfirmationByEmailConfiguration : IEntityTypeConfiguration<PasswordResetByEmailConfirmation>
{
    public void Configure(EntityTypeBuilder<PasswordResetByEmailConfirmation> builder)
    {
        builder.HasKey(c => c.Email);
        
        builder.Property(c => c.Code)
            .HasColumnType("char")
            .HasMaxLength(ConfirmationConfigurationConstants.CodeLength);

        builder.Property(c => c.Email)
            .HasMaxLength(CommonConfigurationConstants.EmailMaxLength);
        
        builder.Property(c => c.CreatedAt)
            .HasDefaultValueSql(PostgresValues.Now);
    }
}