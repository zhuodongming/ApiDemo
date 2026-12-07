using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ApiDemo.Service.Migrations;

/// <inheritdoc />
public partial class _20261207173443_ConvertExtendToJson : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<string>(
            name: "Extend",
            table: "Customer",
            type: "json",
            nullable: true);

        migrationBuilder.Sql(
            "UPDATE `Customer` SET `Extend` = JSON_OBJECT('Address', `Extend_Address`, 'Telphone', `Extend_Telphone`) " +
            "WHERE `Extend_Address` IS NOT NULL OR `Extend_Telphone` IS NOT NULL;");

        migrationBuilder.Sql(
            "UPDATE `Customer` SET `Extend` = JSON_OBJECT('Address', NULL, 'Telphone', NULL) " +
            "WHERE `Extend` IS NULL;");

        migrationBuilder.AlterColumn<string>(
            name: "Extend",
            table: "Customer",
            type: "json",
            nullable: false);

        migrationBuilder.DropColumn(
            name: "Extend_Address",
            table: "Customer");

        migrationBuilder.DropColumn(
            name: "Extend_Telphone",
            table: "Customer");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<string>(
            name: "Extend_Address",
            table: "Customer",
            type: "longtext",
            nullable: true);

        migrationBuilder.AddColumn<string>(
            name: "Extend_Telphone",
            table: "Customer",
            type: "longtext",
            nullable: true);

        migrationBuilder.Sql(
            "UPDATE `Customer` SET `Extend_Address` = JSON_UNQUOTE(JSON_EXTRACT(`Extend`, '$.Address')), " +
            "`Extend_Telphone` = JSON_UNQUOTE(JSON_EXTRACT(`Extend`, '$.Telphone')); ");

        migrationBuilder.DropColumn(
            name: "Extend",
            table: "Customer");
    }
}
