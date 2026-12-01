using XYZEvents.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace XYZEvents.Infrastructure.Migrations
{
    [DbContext(typeof(EventHubDbContext))]
    [Migration("20261130230000_AddEventPublication")]
    public partial class AddEventPublication : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsPublished",
                table: "Events",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsPublished",
                table: "Events");
        }

        protected override void BuildTargetModel(ModelBuilder modelBuilder)
        {
            EventHubDbContextModelSnapshot.BuildCurrentModel(modelBuilder);
        }
    }
}
