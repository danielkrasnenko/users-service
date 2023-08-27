using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SharedKernel.EntityConfigurationConstants;
using SharedKernel.Utils.Extensions;
using UsersService.Domain.Entities;
using UsersService.Infrastructure.Utils.Database;

namespace UsersService.Infrastructure.Persistence.Configurations;

public class AppUserConfiguration : IEntityTypeConfiguration<AppUser>
{
    public void Configure(EntityTypeBuilder<AppUser> builder)
    {
        builder.ToTable("asp_net_users");

        builder.Property(u => u.Id)
            .HasValueGenerator<SequentialGuidGenerator>();

        builder.Property(u => u.Name)
            .HasMaxLength(CommonConfigurationConstants.NameMaxLength);

        builder.Property(u => u.Email)
            .HasMaxLength(CommonConfigurationConstants.EmailMaxLength);

        builder.Property(u => u.NormalizedEmail)
            .IsRequired()
            .HasMaxLength(CommonConfigurationConstants.EmailMaxLength);

        builder.Property(u => u.PhoneNumber)
            .HasMaxLength(CommonConfigurationConstants.PhoneNumberMaxLength);

        builder.Property(u => u.UserName)
            .IsRequired()
            .HasMaxLength(CommonConfigurationConstants.UsernameMaxLength);

        builder.Property(u => u.NormalizedUserName)
            .IsRequired()
            .HasMaxLength(CommonConfigurationConstants.UsernameMaxLength);

        builder.HasMany(u => u.InvitedUsers)
            .WithOne(u => u.Inviter)
            .HasForeignKey(u => u.InviterId);

        builder.HasMany(u => u.InitiatedUserBlocks)
            .WithOne(b => b.Initiator)
            .HasForeignKey(b => b.InitiatorId);

        builder.HasMany(u => u.ReceivedUserBlocks)
            .WithOne(b => b.BlockedUser)
            .HasForeignKey(b => b.BlockedUserId);

        builder.HasMany(u => u.InitiatedUserReports)
            .WithOne(b => b.Initiator)
            .HasForeignKey(b => b.InitiatorId);

        builder.HasMany(u => u.ReceivedUserReports)
            .WithOne(b => b.ReportedUser)
            .HasForeignKey(b => b.ReportedUserId);

        builder.HasMany(u => u.Logins)
            .WithOne(l => l.User)
            .HasForeignKey(l => l.UserId);

        builder.HasIndex(u => u.Email);

        builder.HasIndex(u => u.PhoneNumber).IsUnique();

        builder.HasIndex(u => u.Email, "unique confirmed email")
            .IsUnique()
            .HasFilter($"{nameof(AppUser.EmailConfirmed).ToSnakeCase()}");
    }
}