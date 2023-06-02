using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using UsersService.Domain.Entities;
using UsersService.Domain.EntityConfigurationConstants;

namespace UsersService.Infrastructure.Persistence.Configurations;

// public class AppUserReportConfiguration : IEntityTypeConfiguration<AppUserReport>
// {
//     public void Configure(EntityTypeBuilder<AppUserReport> builder)
//     {
//         builder.HasKey(r => new { r.InitiatorId, r.ReportedUserId });
//
//         builder.Property(r => r.Reason)
//             .HasMaxLength(AppUserReportConfigurationConstants.ReasonMaxLength);
//         
//         builder.Property(r => r.CreatedAt)
//             .HasDefaultValueSql("now()");
//     }
// }