using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LegalDocumentAnalyzer.Api.Migrations
{
    /// <inheritdoc />
    public partial class AddAiSummaryToDocuments : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "AiSummary",
                table: "documents",
                type: "text",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AiSummary",
                table: "documents");
        }
    }
}
