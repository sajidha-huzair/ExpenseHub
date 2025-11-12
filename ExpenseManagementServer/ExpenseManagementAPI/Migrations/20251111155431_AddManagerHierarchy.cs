using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ExpenseManagementAPI.Migrations
{
    /// <inheritdoc />
    public partial class AddManagerHierarchy : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ManagerId",
                table: "Users",
                type: "int",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ManagerId",
                table: "Users");
        }
    }
}
