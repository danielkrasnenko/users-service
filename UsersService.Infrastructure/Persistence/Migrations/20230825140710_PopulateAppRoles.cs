using Microsoft.EntityFrameworkCore.Migrations;
using SharedKernel.Types;
using SharedKernel.Utils.Extensions;

#nullable disable

namespace UsersService.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class PopulateAppRoles : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql($@"
            INSERT INTO asp_net_roles
                (id, name, normalized_name, concurrency_stamp) VALUES
                ('00000000-0000-0000-0000-000000000001', '{AppUserRoleName.SuperAdmin}', '{AppUserRoleName.SuperAdmin.Normalize(false)}', '{Guid.NewGuid()}'),
                ('00000000-0000-0000-0000-000000000002', '{AppUserRoleName.Admin}', '{AppUserRoleName.Admin.Normalize(false)}', '{Guid.NewGuid()}'),
                ('00000000-0000-0000-0000-000000000003', '{AppUserRoleName.User}', '{AppUserRoleName.User.Normalize(false)}', '{Guid.NewGuid()}'),
                ('00000000-0000-0000-0000-000000000004', '{AppUserRoleName.Influencer}', '{AppUserRoleName.Influencer.Normalize(false)}', '{Guid.NewGuid()}');
            ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"DELETE FROM asp_net_roles WHERE id IN
            ('00000000-0000-0000-0000-000000000001',
             '00000000-0000-0000-0000-000000000002',
             '00000000-0000-0000-0000-000000000003',
             '00000000-0000-0000-0000-000000000004');
            ");
        }
    }
}
