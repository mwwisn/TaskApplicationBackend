using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TaskAplication.Migrations
{
    /// <inheritdoc />
    public partial class AddUserFielToDoItem : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "User",
                table: "TodoItems",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "User",
                table: "TodoItems");
        }
    }
}
