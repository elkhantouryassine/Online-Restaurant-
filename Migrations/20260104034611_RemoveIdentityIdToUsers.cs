using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RestautAppFinal.Migrations
{
    /// <inheritdoc />
    public partial class RemoveIdentityIdToUsers : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IdentityId",
                table: "User");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "IdentityId",
                table: "User",
                type: "nvarchar(max)",
                nullable: true);
        }
    }
}
