using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OceanaAura.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class updateingoption : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_OptionInventories_ColorId_SizeId",
                table: "OptionInventories");

            migrationBuilder.AddColumn<int>(
                name: "RegionId",
                table: "OptionInventories",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.UpdateData(
                table: "lookUpCategories",
                keyColumn: "CategoryId",
                keyValue: 1,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 20, 2, 37, 38, 110, DateTimeKind.Local).AddTicks(4205));

            migrationBuilder.UpdateData(
                table: "lookUpCategories",
                keyColumn: "CategoryId",
                keyValue: 2,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 20, 2, 37, 38, 110, DateTimeKind.Local).AddTicks(4208));

            migrationBuilder.UpdateData(
                table: "lookUpCategories",
                keyColumn: "CategoryId",
                keyValue: 3,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 20, 2, 37, 38, 110, DateTimeKind.Local).AddTicks(4213));

            migrationBuilder.UpdateData(
                table: "lookUpCategories",
                keyColumn: "CategoryId",
                keyValue: 4,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 20, 2, 37, 38, 110, DateTimeKind.Local).AddTicks(4210));

            migrationBuilder.UpdateData(
                table: "lookUpCategories",
                keyColumn: "CategoryId",
                keyValue: 5,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 20, 2, 37, 38, 110, DateTimeKind.Local).AddTicks(4215));

            migrationBuilder.UpdateData(
                table: "lookUpCategories",
                keyColumn: "CategoryId",
                keyValue: 6,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 20, 2, 37, 38, 110, DateTimeKind.Local).AddTicks(4217));

            migrationBuilder.UpdateData(
                table: "lookUpCategories",
                keyColumn: "CategoryId",
                keyValue: 7,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 20, 2, 37, 38, 110, DateTimeKind.Local).AddTicks(4219));

            migrationBuilder.UpdateData(
                table: "lookUpCategories",
                keyColumn: "CategoryId",
                keyValue: 8,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 20, 2, 37, 38, 110, DateTimeKind.Local).AddTicks(4221));

            migrationBuilder.UpdateData(
                table: "lookUpCategories",
                keyColumn: "CategoryId",
                keyValue: 9,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 20, 2, 37, 38, 110, DateTimeKind.Local).AddTicks(4224));

            migrationBuilder.UpdateData(
                table: "lookUpCategories",
                keyColumn: "CategoryId",
                keyValue: 10,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 20, 2, 37, 38, 110, DateTimeKind.Local).AddTicks(4156));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 100,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 20, 2, 37, 38, 110, DateTimeKind.Local).AddTicks(4351));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 101,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 20, 2, 37, 38, 110, DateTimeKind.Local).AddTicks(4354));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 200,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 20, 2, 37, 38, 110, DateTimeKind.Local).AddTicks(4357));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 300,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 20, 2, 37, 38, 110, DateTimeKind.Local).AddTicks(4366));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 301,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 20, 2, 37, 38, 110, DateTimeKind.Local).AddTicks(4368));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 400,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 20, 2, 37, 38, 110, DateTimeKind.Local).AddTicks(4360));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 401,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 20, 2, 37, 38, 110, DateTimeKind.Local).AddTicks(4362));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 402,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 20, 2, 37, 38, 110, DateTimeKind.Local).AddTicks(4364));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 500,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 20, 2, 37, 38, 110, DateTimeKind.Local).AddTicks(4371));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 501,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 20, 2, 37, 38, 110, DateTimeKind.Local).AddTicks(4373));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 502,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 20, 2, 37, 38, 110, DateTimeKind.Local).AddTicks(4375));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 503,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 20, 2, 37, 38, 110, DateTimeKind.Local).AddTicks(4377));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 504,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 20, 2, 37, 38, 110, DateTimeKind.Local).AddTicks(4379));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 505,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 20, 2, 37, 38, 110, DateTimeKind.Local).AddTicks(4382));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 506,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 20, 2, 37, 38, 110, DateTimeKind.Local).AddTicks(4384));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 507,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 20, 2, 37, 38, 110, DateTimeKind.Local).AddTicks(4386));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 508,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 20, 2, 37, 38, 110, DateTimeKind.Local).AddTicks(4389));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 509,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 20, 2, 37, 38, 110, DateTimeKind.Local).AddTicks(4391));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 510,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 20, 2, 37, 38, 110, DateTimeKind.Local).AddTicks(4393));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 511,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 20, 2, 37, 38, 110, DateTimeKind.Local).AddTicks(4395));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 512,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 20, 2, 37, 38, 110, DateTimeKind.Local).AddTicks(4397));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 513,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 20, 2, 37, 38, 110, DateTimeKind.Local).AddTicks(4399));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 514,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 20, 2, 37, 38, 110, DateTimeKind.Local).AddTicks(4401));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 515,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 20, 2, 37, 38, 110, DateTimeKind.Local).AddTicks(4403));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 516,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 20, 2, 37, 38, 110, DateTimeKind.Local).AddTicks(4405));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 701,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 20, 2, 37, 38, 110, DateTimeKind.Local).AddTicks(4407));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 702,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 20, 2, 37, 38, 110, DateTimeKind.Local).AddTicks(4409));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 800,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 20, 2, 37, 38, 110, DateTimeKind.Local).AddTicks(4412));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 801,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 20, 2, 37, 38, 110, DateTimeKind.Local).AddTicks(4414));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 802,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 20, 2, 37, 38, 110, DateTimeKind.Local).AddTicks(4416));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 803,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 20, 2, 37, 38, 110, DateTimeKind.Local).AddTicks(4418));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 900,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 20, 2, 37, 38, 110, DateTimeKind.Local).AddTicks(4420));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 901,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 20, 2, 37, 38, 110, DateTimeKind.Local).AddTicks(4422));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 902,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 20, 2, 37, 38, 110, DateTimeKind.Local).AddTicks(4424));

            migrationBuilder.CreateIndex(
                name: "IX_OptionInventories_ColorId_SizeId_RegionId",
                table: "OptionInventories",
                columns: new[] { "ColorId", "SizeId", "RegionId" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_OptionInventories_ColorId_SizeId_RegionId",
                table: "OptionInventories");

            migrationBuilder.DropColumn(
                name: "RegionId",
                table: "OptionInventories");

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
                name: "IX_OptionInventories_ColorId_SizeId",
                table: "OptionInventories",
                columns: new[] { "ColorId", "SizeId" },
                unique: true);
        }
    }
}
