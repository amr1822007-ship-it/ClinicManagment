using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ClincManagment.Migrations
{
    /// <inheritdoc />
    public partial class AddIsActiveToClinic : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "isActive",
                table: "clinics",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "isActive",
                table: "clinics");
        }
    }
}
