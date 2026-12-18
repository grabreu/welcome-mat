using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WelcomeMat.Email.Data.Migrations;

/// <inheritdoc />
public partial class _20261218221057_AddSentEmails : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.EnsureSchema(
            name: "email");

        migrationBuilder.CreateTable(
            name: "SentEmails",
            schema: "email",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                Recipient = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                SentAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_SentEmails", x => x.Id);
            });

        migrationBuilder.CreateIndex(
            name: "IX_SentEmails_SentAt",
            schema: "email",
            table: "SentEmails",
            column: "SentAt");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "SentEmails",
            schema: "email");
    }
}
