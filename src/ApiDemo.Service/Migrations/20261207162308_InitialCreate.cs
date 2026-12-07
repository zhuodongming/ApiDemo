using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ApiDemo.Service.Migrations;

/// <inheritdoc />
public partial class _20261207162308_InitialCreate : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AlterDatabase()
            .Annotation("MySQL:Charset", "utf8mb4");

        migrationBuilder.CreateTable(
            name: "Customer",
            columns: table => new
            {
                CustomerCode = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false),
                CustomerName = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false),
                Extend_Address = table.Column<string>(type: "longtext", nullable: true),
                Extend_Telphone = table.Column<string>(type: "longtext", nullable: true),
                CreatedAt = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                CreatedBy = table.Column<string>(type: "longtext", nullable: true),
                UpdatedAt = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                UpdatedBy = table.Column<string>(type: "longtext", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Customer", x => x.CustomerCode);
            })
            .Annotation("MySQL:Charset", "utf8mb4");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "Customer");
    }
}
