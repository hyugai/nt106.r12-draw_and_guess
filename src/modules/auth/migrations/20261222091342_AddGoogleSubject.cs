using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace auth.migrations
{
    /// <inheritdoc />
    public partial class AddGoogleSubject : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "google_subject",
                schema: "auth",
                table: "users",
                type: "character varying(255)",
                maxLength: 255,
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_users_google_subject",
                schema: "auth",
                table: "users",
                column: "google_subject",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_users_google_subject",
                schema: "auth",
                table: "users");

            migrationBuilder.DropColumn(
                name: "google_subject",
                schema: "auth",
                table: "users");
        }
    }
}
