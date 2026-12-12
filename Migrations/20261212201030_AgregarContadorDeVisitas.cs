using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ApiRestaurantes.Migrations
{
    /// <inheritdoc />
    public partial class AgregarContadorDeVisitas : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "VisitCount",
                table: "Users",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "VisitCount",
                table: "Users");
        }
    }
}
