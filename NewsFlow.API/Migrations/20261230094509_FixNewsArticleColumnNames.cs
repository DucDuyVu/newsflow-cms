using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NewsFlow.API.Migrations
{
    /// <inheritdoc />
    public partial class FixNewsArticleColumnNames : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "UpdateAt",
                table: "NewsArticles",
                newName: "UpdatedAt");

            migrationBuilder.RenameColumn(
                name: "Sumary",
                table: "NewsArticles",
                newName: "Summary");

            migrationBuilder.RenameColumn(
                name: "LookTime",
                table: "NewsArticles",
                newName: "LockTime");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "UpdatedAt",
                table: "NewsArticles",
                newName: "UpdateAt");

            migrationBuilder.RenameColumn(
                name: "Summary",
                table: "NewsArticles",
                newName: "Sumary");

            migrationBuilder.RenameColumn(
                name: "LockTime",
                table: "NewsArticles",
                newName: "LookTime");
        }
    }
}
