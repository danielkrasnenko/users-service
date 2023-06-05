using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SharedKernel.EntityConfigurationConstants;
using SharedKernel.Utils.Constants;
using UsersService.Domain.Entities;
using UsersService.Domain.EntityConfigurationConstants;

namespace UsersService.Infrastructure.Persistence.Configurations;

public class PasswordResetConfirmationByPhoneNumberConfiguration : IEntityTypeConfiguration<PasswordResetByPhoneNumberConfirmation>
{
    public void Configure(EntityTypeBuilder<PasswordResetByPhoneNumberConfirmation> builder)
    {
        builder.HasKey(c => c.PhoneNumber);
        
        builder.Property(c => c.Code)
            .HasColumnType("char")
            .HasMaxLength(ConfirmationConfigurationConstants.CodeLength);

        builder.Property(c => c.PhoneNumber)
            .HasMaxLength(CommonConfigurationConstants.PhoneNumberMaxLength);
        
        builder.Property(c => c.CreatedAt)
            .HasDefaultValueSql(PostgresValues.Now);
    }
}