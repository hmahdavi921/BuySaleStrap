using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BuySaleStrap.Data.Migrations
{
    /// <inheritdoc />
    public partial class RenameProfilePodtalCodetoPostalCode : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "PodtalCode",
                table: "Profile",
                newName: "PostalCode");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "PostalCode",
                table: "Profile",
                newName: "PodtalCode");
        }
    }
}
