using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WelcomeMat.Modules.Profiles.Persistence.Migrations;

/// <inheritdoc />
public partial class _20261214164103_AddProfiles : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.EnsureSchema(
            name: "profiles");

        migrationBuilder.CreateTable(
            name: "Profiles",
            schema: "profiles",
            columns: table => new
            {
                UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                DisplayName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                Theme = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Profiles", x => x.UserId);
            });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "Profiles",
            schema: "profiles");
    }
}
