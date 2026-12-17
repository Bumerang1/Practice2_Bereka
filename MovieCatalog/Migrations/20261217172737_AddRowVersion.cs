using Microsoft.EntityFrameworkCore.Migrations;
namespace MovieCatalog.Migrations;
public partial class AddRowVersion : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<byte[]>(name: "RowVersion", table: "Movies", type: "rowversion", rowVersion: true, nullable: true);
    }
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(name: "RowVersion", table: "Movies");
    }
}
