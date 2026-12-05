using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GymMangment.DAL.Migrations
{
    /// <inheritdoc />
    public partial class FixEmailCheckConstraint : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "emailcheck1",
                table: "Trainers");

            migrationBuilder.DropCheckConstraint(
                name: "emailcheck",
                table: "Members");

            migrationBuilder.AddCheckConstraint(
                name: "emailcheck1",
                table: "Trainers",
                sql: "[Email] LIKE '%_@_%._%'");

            migrationBuilder.AddCheckConstraint(
                name: "emailcheck",
                table: "Members",
                sql: "[Email] LIKE '%_@_%._%'");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "emailcheck1",
                table: "Trainers");

            migrationBuilder.DropCheckConstraint(
                name: "emailcheck",
                table: "Members");

            migrationBuilder.AddCheckConstraint(
                name: "emailcheck1",
                table: "Trainers",
                sql: "email LIKE '-%@-%.-%'");

            migrationBuilder.AddCheckConstraint(
                name: "emailcheck",
                table: "Members",
                sql: "email LIKE '-%@-%.-%'");
        }
    }
}
