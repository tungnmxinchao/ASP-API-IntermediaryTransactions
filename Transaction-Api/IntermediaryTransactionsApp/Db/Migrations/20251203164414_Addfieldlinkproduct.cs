using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IntermediaryTransactionsApp.Db.Migrations
{
    /// <inheritdoc />
    public partial class Addfieldlinkproduct : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ProductLink",
                table: "Orders",
                type: "NVARCHAR(MAX)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ProductLink",
                table: "Orders");
        }
    }
}
