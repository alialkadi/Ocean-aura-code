using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OceanaAura.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class updateingcutom : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_CustomizeInventories_SizeId_ColorId_LidId",
                table: "CustomizeInventories");

            migrationBuilder.AddColumn<int>(
                name: "RegionId",
                table: "CustomizeInventories",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.UpdateData(
                table: "lookUpCategories",
                keyColumn: "CategoryId",
                keyValue: 1,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 20, 0, 1, 59, 111, DateTimeKind.Local).AddTicks(4150));

            migrationBuilder.UpdateData(
                table: "lookUpCategories",
                keyColumn: "CategoryId",
                keyValue: 2,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 20, 0, 1, 59, 111, DateTimeKind.Local).AddTicks(4153));

            migrationBuilder.UpdateData(
                table: "lookUpCategories",
                keyColumn: "CategoryId",
                keyValue: 3,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 20, 0, 1, 59, 111, DateTimeKind.Local).AddTicks(4157));

            migrationBuilder.UpdateData(
                table: "lookUpCategories",
                keyColumn: "CategoryId",
                keyValue: 4,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 20, 0, 1, 59, 111, DateTimeKind.Local).AddTicks(4155));

            migrationBuilder.UpdateData(
                table: "lookUpCategories",
                keyColumn: "CategoryId",
                keyValue: 5,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 20, 0, 1, 59, 111, DateTimeKind.Local).AddTicks(4159));

            migrationBuilder.UpdateData(
                table: "lookUpCategories",
                keyColumn: "CategoryId",
                keyValue: 6,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 20, 0, 1, 59, 111, DateTimeKind.Local).AddTicks(4161));

            migrationBuilder.UpdateData(
                table: "lookUpCategories",
                keyColumn: "CategoryId",
                keyValue: 7,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 20, 0, 1, 59, 111, DateTimeKind.Local).AddTicks(4163));

            migrationBuilder.UpdateData(
                table: "lookUpCategories",
                keyColumn: "CategoryId",
                keyValue: 8,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 20, 0, 1, 59, 111, DateTimeKind.Local).AddTicks(4165));

            migrationBuilder.UpdateData(
                table: "lookUpCategories",
                keyColumn: "CategoryId",
                keyValue: 9,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 20, 0, 1, 59, 111, DateTimeKind.Local).AddTicks(4167));

            migrationBuilder.UpdateData(
                table: "lookUpCategories",
                keyColumn: "CategoryId",
                keyValue: 10,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 20, 0, 1, 59, 111, DateTimeKind.Local).AddTicks(4107));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 100,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 20, 0, 1, 59, 111, DateTimeKind.Local).AddTicks(4282));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 101,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 20, 0, 1, 59, 111, DateTimeKind.Local).AddTicks(4286));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 200,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 20, 0, 1, 59, 111, DateTimeKind.Local).AddTicks(4288));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 300,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 20, 0, 1, 59, 111, DateTimeKind.Local).AddTicks(4297));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 301,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 20, 0, 1, 59, 111, DateTimeKind.Local).AddTicks(4299));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 400,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 20, 0, 1, 59, 111, DateTimeKind.Local).AddTicks(4291));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 401,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 20, 0, 1, 59, 111, DateTimeKind.Local).AddTicks(4293));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 402,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 20, 0, 1, 59, 111, DateTimeKind.Local).AddTicks(4295));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 500,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 20, 0, 1, 59, 111, DateTimeKind.Local).AddTicks(4301));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 501,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 20, 0, 1, 59, 111, DateTimeKind.Local).AddTicks(4303));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 502,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 20, 0, 1, 59, 111, DateTimeKind.Local).AddTicks(4305));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 503,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 20, 0, 1, 59, 111, DateTimeKind.Local).AddTicks(4307));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 504,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 20, 0, 1, 59, 111, DateTimeKind.Local).AddTicks(4309));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 505,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 20, 0, 1, 59, 111, DateTimeKind.Local).AddTicks(4312));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 506,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 20, 0, 1, 59, 111, DateTimeKind.Local).AddTicks(4314));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 507,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 20, 0, 1, 59, 111, DateTimeKind.Local).AddTicks(4316));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 508,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 20, 0, 1, 59, 111, DateTimeKind.Local).AddTicks(4318));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 509,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 20, 0, 1, 59, 111, DateTimeKind.Local).AddTicks(4320));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 510,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 20, 0, 1, 59, 111, DateTimeKind.Local).AddTicks(4322));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 511,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 20, 0, 1, 59, 111, DateTimeKind.Local).AddTicks(4323));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 512,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 20, 0, 1, 59, 111, DateTimeKind.Local).AddTicks(4325));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 513,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 20, 0, 1, 59, 111, DateTimeKind.Local).AddTicks(4327));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 514,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 20, 0, 1, 59, 111, DateTimeKind.Local).AddTicks(4329));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 515,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 20, 0, 1, 59, 111, DateTimeKind.Local).AddTicks(4381));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 516,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 20, 0, 1, 59, 111, DateTimeKind.Local).AddTicks(4383));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 701,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 20, 0, 1, 59, 111, DateTimeKind.Local).AddTicks(4385));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 702,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 20, 0, 1, 59, 111, DateTimeKind.Local).AddTicks(4387));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 800,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 20, 0, 1, 59, 111, DateTimeKind.Local).AddTicks(4389));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 801,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 20, 0, 1, 59, 111, DateTimeKind.Local).AddTicks(4391));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 802,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 20, 0, 1, 59, 111, DateTimeKind.Local).AddTicks(4393));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 803,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 20, 0, 1, 59, 111, DateTimeKind.Local).AddTicks(4395));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 900,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 20, 0, 1, 59, 111, DateTimeKind.Local).AddTicks(4397));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 901,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 20, 0, 1, 59, 111, DateTimeKind.Local).AddTicks(4399));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 902,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 20, 0, 1, 59, 111, DateTimeKind.Local).AddTicks(4401));

            migrationBuilder.CreateIndex(
                name: "IX_CustomizeInventories_SizeId_ColorId_LidId_RegionId",
                table: "CustomizeInventories",
                columns: new[] { "SizeId", "ColorId", "LidId", "RegionId" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_CustomizeInventories_SizeId_ColorId_LidId_RegionId",
                table: "CustomizeInventories");

            migrationBuilder.DropColumn(
                name: "RegionId",
                table: "CustomizeInventories");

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

            migrationBuilder.CreateIndex(
                name: "IX_CustomizeInventories_SizeId_ColorId_LidId",
                table: "CustomizeInventories",
                columns: new[] { "SizeId", "ColorId", "LidId" },
                unique: true);
        }
    }
}
