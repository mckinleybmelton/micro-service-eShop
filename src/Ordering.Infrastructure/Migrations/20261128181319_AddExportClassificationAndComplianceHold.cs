using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Ordering.Infrastructure.Migrations;

/// <inheritdoc />
public partial class _20261128181319_AddExportClassificationAndComplianceHold : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<string>(
            name: "ExportClassification",
            schema: "ordering",
            table: "orderItems",
            type: "character varying(30)",
            maxLength: 30,
            nullable: false,
            defaultValue: "Unrestricted");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "ExportClassification",
            schema: "ordering",
            table: "orderItems");
    }
}
