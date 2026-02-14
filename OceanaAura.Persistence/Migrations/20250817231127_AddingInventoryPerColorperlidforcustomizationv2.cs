using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OceanaAura.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddingInventoryPerColorperlidforcustomizationv2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<int>(
                name: "StockQty",
                table: "CustomizeInventories",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.UpdateData(
                table: "lookUpCategories",
                keyColumn: "CategoryId",
                keyValue: 1,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 18, 2, 11, 26, 879, DateTimeKind.Local).AddTicks(8689));

            migrationBuilder.UpdateData(
                table: "lookUpCategories",
                keyColumn: "CategoryId",
                keyValue: 2,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 18, 2, 11, 26, 879, DateTimeKind.Local).AddTicks(8692));

            migrationBuilder.UpdateData(
                table: "lookUpCategories",
                keyColumn: "CategoryId",
                keyValue: 3,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 18, 2, 11, 26, 879, DateTimeKind.Local).AddTicks(8696));

            migrationBuilder.UpdateData(
                table: "lookUpCategories",
                keyColumn: "CategoryId",
                keyValue: 4,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 18, 2, 11, 26, 879, DateTimeKind.Local).AddTicks(8694));

            migrationBuilder.UpdateData(
                table: "lookUpCategories",
                keyColumn: "CategoryId",
                keyValue: 5,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 18, 2, 11, 26, 879, DateTimeKind.Local).AddTicks(8698));

            migrationBuilder.UpdateData(
                table: "lookUpCategories",
                keyColumn: "CategoryId",
                keyValue: 6,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 18, 2, 11, 26, 879, DateTimeKind.Local).AddTicks(8700));

            migrationBuilder.UpdateData(
                table: "lookUpCategories",
                keyColumn: "CategoryId",
                keyValue: 7,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 18, 2, 11, 26, 879, DateTimeKind.Local).AddTicks(8702));

            migrationBuilder.UpdateData(
                table: "lookUpCategories",
                keyColumn: "CategoryId",
                keyValue: 8,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 18, 2, 11, 26, 879, DateTimeKind.Local).AddTicks(8704));

            migrationBuilder.UpdateData(
                table: "lookUpCategories",
                keyColumn: "CategoryId",
                keyValue: 9,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 18, 2, 11, 26, 879, DateTimeKind.Local).AddTicks(8707));

            migrationBuilder.UpdateData(
                table: "lookUpCategories",
                keyColumn: "CategoryId",
                keyValue: 10,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 18, 2, 11, 26, 879, DateTimeKind.Local).AddTicks(8647));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 100,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 18, 2, 11, 26, 879, DateTimeKind.Local).AddTicks(8809));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 101,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 18, 2, 11, 26, 879, DateTimeKind.Local).AddTicks(8812));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 200,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 18, 2, 11, 26, 879, DateTimeKind.Local).AddTicks(8814));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 300,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 18, 2, 11, 26, 879, DateTimeKind.Local).AddTicks(8822));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 301,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 18, 2, 11, 26, 879, DateTimeKind.Local).AddTicks(8824));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 400,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 18, 2, 11, 26, 879, DateTimeKind.Local).AddTicks(8816));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 401,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 18, 2, 11, 26, 879, DateTimeKind.Local).AddTicks(8818));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 402,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 18, 2, 11, 26, 879, DateTimeKind.Local).AddTicks(8820));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 500,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 18, 2, 11, 26, 879, DateTimeKind.Local).AddTicks(8826));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 501,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 18, 2, 11, 26, 879, DateTimeKind.Local).AddTicks(8828));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 502,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 18, 2, 11, 26, 879, DateTimeKind.Local).AddTicks(8830));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 503,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 18, 2, 11, 26, 879, DateTimeKind.Local).AddTicks(8833));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 504,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 18, 2, 11, 26, 879, DateTimeKind.Local).AddTicks(8835));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 505,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 18, 2, 11, 26, 879, DateTimeKind.Local).AddTicks(8837));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 506,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 18, 2, 11, 26, 879, DateTimeKind.Local).AddTicks(8839));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 507,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 18, 2, 11, 26, 879, DateTimeKind.Local).AddTicks(8841));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 508,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 18, 2, 11, 26, 879, DateTimeKind.Local).AddTicks(8843));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 509,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 18, 2, 11, 26, 879, DateTimeKind.Local).AddTicks(8844));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 510,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 18, 2, 11, 26, 879, DateTimeKind.Local).AddTicks(8862));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 511,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 18, 2, 11, 26, 879, DateTimeKind.Local).AddTicks(8864));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 512,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 18, 2, 11, 26, 879, DateTimeKind.Local).AddTicks(8866));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 513,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 18, 2, 11, 26, 879, DateTimeKind.Local).AddTicks(8868));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 514,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 18, 2, 11, 26, 879, DateTimeKind.Local).AddTicks(8870));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 515,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 18, 2, 11, 26, 879, DateTimeKind.Local).AddTicks(8872));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 516,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 18, 2, 11, 26, 879, DateTimeKind.Local).AddTicks(8874));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 701,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 18, 2, 11, 26, 879, DateTimeKind.Local).AddTicks(8876));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 702,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 18, 2, 11, 26, 879, DateTimeKind.Local).AddTicks(8878));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 800,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 18, 2, 11, 26, 879, DateTimeKind.Local).AddTicks(8880));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 801,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 18, 2, 11, 26, 879, DateTimeKind.Local).AddTicks(8882));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 802,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 18, 2, 11, 26, 879, DateTimeKind.Local).AddTicks(8884));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 803,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 18, 2, 11, 26, 879, DateTimeKind.Local).AddTicks(8885));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 900,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 18, 2, 11, 26, 879, DateTimeKind.Local).AddTicks(8887));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 901,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 18, 2, 11, 26, 879, DateTimeKind.Local).AddTicks(8889));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 902,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 18, 2, 11, 26, 879, DateTimeKind.Local).AddTicks(8891));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<int>(
                name: "StockQty",
                table: "CustomizeInventories",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.UpdateData(
                table: "lookUpCategories",
                keyColumn: "CategoryId",
                keyValue: 1,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 18, 2, 5, 34, 778, DateTimeKind.Local).AddTicks(4668));

            migrationBuilder.UpdateData(
                table: "lookUpCategories",
                keyColumn: "CategoryId",
                keyValue: 2,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 18, 2, 5, 34, 778, DateTimeKind.Local).AddTicks(4671));

            migrationBuilder.UpdateData(
                table: "lookUpCategories",
                keyColumn: "CategoryId",
                keyValue: 3,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 18, 2, 5, 34, 778, DateTimeKind.Local).AddTicks(4676));

            migrationBuilder.UpdateData(
                table: "lookUpCategories",
                keyColumn: "CategoryId",
                keyValue: 4,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 18, 2, 5, 34, 778, DateTimeKind.Local).AddTicks(4674));

            migrationBuilder.UpdateData(
                table: "lookUpCategories",
                keyColumn: "CategoryId",
                keyValue: 5,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 18, 2, 5, 34, 778, DateTimeKind.Local).AddTicks(4678));

            migrationBuilder.UpdateData(
                table: "lookUpCategories",
                keyColumn: "CategoryId",
                keyValue: 6,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 18, 2, 5, 34, 778, DateTimeKind.Local).AddTicks(4681));

            migrationBuilder.UpdateData(
                table: "lookUpCategories",
                keyColumn: "CategoryId",
                keyValue: 7,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 18, 2, 5, 34, 778, DateTimeKind.Local).AddTicks(4684));

            migrationBuilder.UpdateData(
                table: "lookUpCategories",
                keyColumn: "CategoryId",
                keyValue: 8,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 18, 2, 5, 34, 778, DateTimeKind.Local).AddTicks(4686));

            migrationBuilder.UpdateData(
                table: "lookUpCategories",
                keyColumn: "CategoryId",
                keyValue: 9,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 18, 2, 5, 34, 778, DateTimeKind.Local).AddTicks(4688));

            migrationBuilder.UpdateData(
                table: "lookUpCategories",
                keyColumn: "CategoryId",
                keyValue: 10,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 18, 2, 5, 34, 778, DateTimeKind.Local).AddTicks(4614));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 100,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 18, 2, 5, 34, 778, DateTimeKind.Local).AddTicks(4802));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 101,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 18, 2, 5, 34, 778, DateTimeKind.Local).AddTicks(4805));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 200,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 18, 2, 5, 34, 778, DateTimeKind.Local).AddTicks(4808));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 300,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 18, 2, 5, 34, 778, DateTimeKind.Local).AddTicks(4817));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 301,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 18, 2, 5, 34, 778, DateTimeKind.Local).AddTicks(4819));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 400,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 18, 2, 5, 34, 778, DateTimeKind.Local).AddTicks(4810));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 401,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 18, 2, 5, 34, 778, DateTimeKind.Local).AddTicks(4813));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 402,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 18, 2, 5, 34, 778, DateTimeKind.Local).AddTicks(4815));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 500,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 18, 2, 5, 34, 778, DateTimeKind.Local).AddTicks(4821));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 501,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 18, 2, 5, 34, 778, DateTimeKind.Local).AddTicks(4824));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 502,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 18, 2, 5, 34, 778, DateTimeKind.Local).AddTicks(4826));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 503,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 18, 2, 5, 34, 778, DateTimeKind.Local).AddTicks(4828));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 504,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 18, 2, 5, 34, 778, DateTimeKind.Local).AddTicks(4830));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 505,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 18, 2, 5, 34, 778, DateTimeKind.Local).AddTicks(4832));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 506,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 18, 2, 5, 34, 778, DateTimeKind.Local).AddTicks(4834));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 507,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 18, 2, 5, 34, 778, DateTimeKind.Local).AddTicks(4836));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 508,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 18, 2, 5, 34, 778, DateTimeKind.Local).AddTicks(4838));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 509,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 18, 2, 5, 34, 778, DateTimeKind.Local).AddTicks(4840));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 510,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 18, 2, 5, 34, 778, DateTimeKind.Local).AddTicks(4842));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 511,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 18, 2, 5, 34, 778, DateTimeKind.Local).AddTicks(4845));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 512,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 18, 2, 5, 34, 778, DateTimeKind.Local).AddTicks(4847));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 513,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 18, 2, 5, 34, 778, DateTimeKind.Local).AddTicks(4849));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 514,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 18, 2, 5, 34, 778, DateTimeKind.Local).AddTicks(4852));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 515,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 18, 2, 5, 34, 778, DateTimeKind.Local).AddTicks(4854));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 516,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 18, 2, 5, 34, 778, DateTimeKind.Local).AddTicks(4856));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 701,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 18, 2, 5, 34, 778, DateTimeKind.Local).AddTicks(4858));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 702,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 18, 2, 5, 34, 778, DateTimeKind.Local).AddTicks(4860));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 800,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 18, 2, 5, 34, 778, DateTimeKind.Local).AddTicks(4862));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 801,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 18, 2, 5, 34, 778, DateTimeKind.Local).AddTicks(4894));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 802,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 18, 2, 5, 34, 778, DateTimeKind.Local).AddTicks(4896));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 803,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 18, 2, 5, 34, 778, DateTimeKind.Local).AddTicks(4898));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 900,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 18, 2, 5, 34, 778, DateTimeKind.Local).AddTicks(4901));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 901,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 18, 2, 5, 34, 778, DateTimeKind.Local).AddTicks(4903));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 902,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 18, 2, 5, 34, 778, DateTimeKind.Local).AddTicks(4905));
        }
    }
}
