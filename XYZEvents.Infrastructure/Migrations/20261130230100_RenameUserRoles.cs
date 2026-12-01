using XYZEvents.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace XYZEvents.Infrastructure.Migrations
{
    [DbContext(typeof(EventHubDbContext))]
    [Migration("20261130230100_RenameUserRoles")]
    public partial class RenameUserRoles : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                UPDATE Users
                SET Role = CASE Role
                    WHEN N'Admin' THEN N'SuperAdmin'
                    WHEN N'Organizer' THEN N'EventOrganiser'
                    WHEN N'Attendee' THEN N'Participant'
                    ELSE Role
                END
                WHERE Role IN (N'Admin', N'Organizer', N'Attendee');
                """);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                UPDATE Users
                SET Role = CASE Role
                    WHEN N'SuperAdmin' THEN N'Admin'
                    WHEN N'EventOrganiser' THEN N'Organizer'
                    WHEN N'Participant' THEN N'Attendee'
                    ELSE Role
                END
                WHERE Role IN (N'SuperAdmin', N'EventOrganiser', N'Participant');
                """);
        }

        protected override void BuildTargetModel(ModelBuilder modelBuilder)
        {
            EventHubDbContextModelSnapshot.BuildCurrentModel(modelBuilder);
        }
    }
}
