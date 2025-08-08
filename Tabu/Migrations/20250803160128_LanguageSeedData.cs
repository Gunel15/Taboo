using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Tabu.Migrations
{
    /// <inheritdoc />
    public partial class LanguageSeedData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "Icon",
                table: "Languages",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(128)",
                oldMaxLength: 128);

            migrationBuilder.InsertData(
                table: "Languages",
                columns: new[] { "Code", "Icon", "Name" },
                values: new object[,]
                {
                    { "az", "https://www.google.com/url?sa=i&url=https%3A%2F%2Fts.wikipedia.org%2Fwiki%2FFile%3AFlag_of_Azerbaijan.svg&psig=AOvVaw3nmOcMLTZUEIhyn_JoJget&ust=1754322649646000&source=images&cd=vfe&opi=89978449&ved=0CBEQjRxqFwoTCNC_n6L_7o4DFQAAAAAdAAAAABAe", "Azərbaycan" },
                    { "en", "https://www.google.com/url?sa=i&url=https%3A%2F%2Fcommons.wikimedia.org%2Fwiki%2FFile%3AUnited-kingdom_flag_icon_round.svg&psig=AOvVaw0uNOhaEMOc0S_C5dv2GNqS&ust=1754319277072000&source=images&cd=vfe&opi=89978449&ved=0CBEQjRxqFwoTCLiF_9ry7o4DFQAAAAAdAAAAABAE", "English" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Languages",
                keyColumn: "Code",
                keyValue: "az");

            migrationBuilder.DeleteData(
                table: "Languages",
                keyColumn: "Code",
                keyValue: "en");

            migrationBuilder.AlterColumn<string>(
                name: "Icon",
                table: "Languages",
                type: "nvarchar(128)",
                maxLength: 128,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(500)",
                oldMaxLength: 500);
        }
    }
}
