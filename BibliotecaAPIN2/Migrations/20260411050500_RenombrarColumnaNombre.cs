using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BibliotecaAPIN2.Migrations
{
    /// <inheritdoc />
    public partial class RenombrarColumnaNombre : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
        migrationBuilder.RenameColumn(
        name: "Nombres",
        table: "Autores",
        newName: "Nombres");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}
