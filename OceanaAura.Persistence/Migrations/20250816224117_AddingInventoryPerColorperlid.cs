using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OceanaAura.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddingInventoryPerColorperlid : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_ProductVariantInventories_BottleId_ColorId_SizeId",
                table: "ProductVariantInventories");

            migrationBuilder.AddColumn<int>(
                name: "LidId",
                table: "ProductVariantInventories",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.UpdateData(
                table: "lookUpCategories",
                keyColumn: "CategoryId",
                keyValue: 1,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 17, 1, 41, 16, 822, DateTimeKind.Local).AddTicks(9732));

            migrationBuilder.UpdateData(
                table: "lookUpCategories",
                keyColumn: "CategoryId",
                keyValue: 2,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 17, 1, 41, 16, 822, DateTimeKind.Local).AddTicks(9735));

            migrationBuilder.UpdateData(
                table: "lookUpCategories",
                keyColumn: "CategoryId",
                keyValue: 3,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 17, 1, 41, 16, 822, DateTimeKind.Local).AddTicks(9740));

            migrationBuilder.UpdateData(
                table: "lookUpCategories",
                keyColumn: "CategoryId",
                keyValue: 4,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 17, 1, 41, 16, 822, DateTimeKind.Local).AddTicks(9738));

            migrationBuilder.UpdateData(
                table: "lookUpCategories",
                keyColumn: "CategoryId",
                keyValue: 5,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 17, 1, 41, 16, 822, DateTimeKind.Local).AddTicks(9742));

            migrationBuilder.UpdateData(
                table: "lookUpCategories",
                keyColumn: "CategoryId",
                keyValue: 6,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 17, 1, 41, 16, 822, DateTimeKind.Local).AddTicks(9745));

            migrationBuilder.UpdateData(
                table: "lookUpCategories",
                keyColumn: "CategoryId",
                keyValue: 7,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 17, 1, 41, 16, 822, DateTimeKind.Local).AddTicks(9747));

            migrationBuilder.UpdateData(
                table: "lookUpCategories",
                keyColumn: "CategoryId",
                keyValue: 8,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 17, 1, 41, 16, 822, DateTimeKind.Local).AddTicks(9749));

            migrationBuilder.UpdateData(
                table: "lookUpCategories",
                keyColumn: "CategoryId",
                keyValue: 9,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 17, 1, 41, 16, 822, DateTimeKind.Local).AddTicks(9751));

            migrationBuilder.UpdateData(
                table: "lookUpCategories",
                keyColumn: "CategoryId",
                keyValue: 10,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 17, 1, 41, 16, 822, DateTimeKind.Local).AddTicks(9681));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 100,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 17, 1, 41, 16, 822, DateTimeKind.Local).AddTicks(9899));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 101,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 17, 1, 41, 16, 822, DateTimeKind.Local).AddTicks(9902));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 200,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 17, 1, 41, 16, 822, DateTimeKind.Local).AddTicks(9906));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 300,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 17, 1, 41, 16, 822, DateTimeKind.Local).AddTicks(9915));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 301,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 17, 1, 41, 16, 822, DateTimeKind.Local).AddTicks(9917));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 400,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 17, 1, 41, 16, 822, DateTimeKind.Local).AddTicks(9908));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 401,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 17, 1, 41, 16, 822, DateTimeKind.Local).AddTicks(9911));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 402,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 17, 1, 41, 16, 822, DateTimeKind.Local).AddTicks(9913));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 500,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 17, 1, 41, 16, 822, DateTimeKind.Local).AddTicks(9920));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 501,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 17, 1, 41, 16, 822, DateTimeKind.Local).AddTicks(9922));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 502,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 17, 1, 41, 16, 822, DateTimeKind.Local).AddTicks(9924));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 503,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 17, 1, 41, 16, 822, DateTimeKind.Local).AddTicks(9926));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 504,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 17, 1, 41, 16, 822, DateTimeKind.Local).AddTicks(9929));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 505,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 17, 1, 41, 16, 822, DateTimeKind.Local).AddTicks(9931));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 506,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 17, 1, 41, 16, 822, DateTimeKind.Local).AddTicks(9934));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 507,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 17, 1, 41, 16, 822, DateTimeKind.Local).AddTicks(9936));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 508,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 17, 1, 41, 16, 822, DateTimeKind.Local).AddTicks(9938));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 509,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 17, 1, 41, 16, 822, DateTimeKind.Local).AddTicks(9941));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 510,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 17, 1, 41, 16, 822, DateTimeKind.Local).AddTicks(9943));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 511,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 17, 1, 41, 16, 822, DateTimeKind.Local).AddTicks(9945));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 512,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 17, 1, 41, 16, 822, DateTimeKind.Local).AddTicks(9947));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 513,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 17, 1, 41, 16, 822, DateTimeKind.Local).AddTicks(9949));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 514,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 17, 1, 41, 16, 822, DateTimeKind.Local).AddTicks(9951));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 515,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 17, 1, 41, 16, 822, DateTimeKind.Local).AddTicks(9953));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 516,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 17, 1, 41, 16, 822, DateTimeKind.Local).AddTicks(9955));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 701,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 17, 1, 41, 16, 822, DateTimeKind.Local).AddTicks(9957));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 702,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 17, 1, 41, 16, 822, DateTimeKind.Local).AddTicks(9960));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 800,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 17, 1, 41, 16, 822, DateTimeKind.Local).AddTicks(9962));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 801,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 17, 1, 41, 16, 822, DateTimeKind.Local).AddTicks(9964));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 802,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 17, 1, 41, 16, 822, DateTimeKind.Local).AddTicks(9966));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 803,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 17, 1, 41, 16, 822, DateTimeKind.Local).AddTicks(9968));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 900,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 17, 1, 41, 16, 822, DateTimeKind.Local).AddTicks(9970));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 901,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 17, 1, 41, 16, 822, DateTimeKind.Local).AddTicks(9973));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 902,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 17, 1, 41, 16, 822, DateTimeKind.Local).AddTicks(9975));

            migrationBuilder.CreateIndex(
                name: "IX_ProductVariantInventories_BottleId_ColorId_SizeId_LidId",
                table: "ProductVariantInventories",
                columns: new[] { "BottleId", "ColorId", "SizeId", "LidId" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_ProductVariantInventories_BottleId_ColorId_SizeId_LidId",
                table: "ProductVariantInventories");

            migrationBuilder.DropColumn(
                name: "LidId",
                table: "ProductVariantInventories");

            migrationBuilder.UpdateData(
                table: "lookUpCategories",
                keyColumn: "CategoryId",
                keyValue: 1,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 15, 2, 34, 59, 337, DateTimeKind.Local).AddTicks(3514));

            migrationBuilder.UpdateData(
                table: "lookUpCategories",
                keyColumn: "CategoryId",
                keyValue: 2,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 15, 2, 34, 59, 337, DateTimeKind.Local).AddTicks(3517));

            migrationBuilder.UpdateData(
                table: "lookUpCategories",
                keyColumn: "CategoryId",
                keyValue: 3,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 15, 2, 34, 59, 337, DateTimeKind.Local).AddTicks(3522));

            migrationBuilder.UpdateData(
                table: "lookUpCategories",
                keyColumn: "CategoryId",
                keyValue: 4,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 15, 2, 34, 59, 337, DateTimeKind.Local).AddTicks(3519));

            migrationBuilder.UpdateData(
                table: "lookUpCategories",
                keyColumn: "CategoryId",
                keyValue: 5,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 15, 2, 34, 59, 337, DateTimeKind.Local).AddTicks(3524));

            migrationBuilder.UpdateData(
                table: "lookUpCategories",
                keyColumn: "CategoryId",
                keyValue: 6,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 15, 2, 34, 59, 337, DateTimeKind.Local).AddTicks(3527));

            migrationBuilder.UpdateData(
                table: "lookUpCategories",
                keyColumn: "CategoryId",
                keyValue: 7,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 15, 2, 34, 59, 337, DateTimeKind.Local).AddTicks(3529));

            migrationBuilder.UpdateData(
                table: "lookUpCategories",
                keyColumn: "CategoryId",
                keyValue: 8,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 15, 2, 34, 59, 337, DateTimeKind.Local).AddTicks(3532));

            migrationBuilder.UpdateData(
                table: "lookUpCategories",
                keyColumn: "CategoryId",
                keyValue: 9,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 15, 2, 34, 59, 337, DateTimeKind.Local).AddTicks(3534));

            migrationBuilder.UpdateData(
                table: "lookUpCategories",
                keyColumn: "CategoryId",
                keyValue: 10,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 15, 2, 34, 59, 337, DateTimeKind.Local).AddTicks(3467));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 100,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 15, 2, 34, 59, 337, DateTimeKind.Local).AddTicks(3708));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 101,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 15, 2, 34, 59, 337, DateTimeKind.Local).AddTicks(3711));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 200,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 15, 2, 34, 59, 337, DateTimeKind.Local).AddTicks(3714));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 300,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 15, 2, 34, 59, 337, DateTimeKind.Local).AddTicks(3724));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 301,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 15, 2, 34, 59, 337, DateTimeKind.Local).AddTicks(3726));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 400,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 15, 2, 34, 59, 337, DateTimeKind.Local).AddTicks(3716));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 401,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 15, 2, 34, 59, 337, DateTimeKind.Local).AddTicks(3719));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 402,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 15, 2, 34, 59, 337, DateTimeKind.Local).AddTicks(3721));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 500,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 15, 2, 34, 59, 337, DateTimeKind.Local).AddTicks(3729));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 501,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 15, 2, 34, 59, 337, DateTimeKind.Local).AddTicks(3731));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 502,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 15, 2, 34, 59, 337, DateTimeKind.Local).AddTicks(3733));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 503,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 15, 2, 34, 59, 337, DateTimeKind.Local).AddTicks(3735));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 504,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 15, 2, 34, 59, 337, DateTimeKind.Local).AddTicks(3738));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 505,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 15, 2, 34, 59, 337, DateTimeKind.Local).AddTicks(3740));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 506,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 15, 2, 34, 59, 337, DateTimeKind.Local).AddTicks(3742));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 507,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 15, 2, 34, 59, 337, DateTimeKind.Local).AddTicks(3744));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 508,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 15, 2, 34, 59, 337, DateTimeKind.Local).AddTicks(3746));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 509,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 15, 2, 34, 59, 337, DateTimeKind.Local).AddTicks(3748));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 510,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 15, 2, 34, 59, 337, DateTimeKind.Local).AddTicks(3751));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 511,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 15, 2, 34, 59, 337, DateTimeKind.Local).AddTicks(3753));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 512,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 15, 2, 34, 59, 337, DateTimeKind.Local).AddTicks(3755));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 513,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 15, 2, 34, 59, 337, DateTimeKind.Local).AddTicks(3758));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 514,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 15, 2, 34, 59, 337, DateTimeKind.Local).AddTicks(3761));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 515,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 15, 2, 34, 59, 337, DateTimeKind.Local).AddTicks(3763));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 516,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 15, 2, 34, 59, 337, DateTimeKind.Local).AddTicks(3765));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 701,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 15, 2, 34, 59, 337, DateTimeKind.Local).AddTicks(3767));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 702,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 15, 2, 34, 59, 337, DateTimeKind.Local).AddTicks(3769));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 800,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 15, 2, 34, 59, 337, DateTimeKind.Local).AddTicks(3772));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 801,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 15, 2, 34, 59, 337, DateTimeKind.Local).AddTicks(3774));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 802,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 15, 2, 34, 59, 337, DateTimeKind.Local).AddTicks(3776));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 803,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 15, 2, 34, 59, 337, DateTimeKind.Local).AddTicks(3778));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 900,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 15, 2, 34, 59, 337, DateTimeKind.Local).AddTicks(3780));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 901,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 15, 2, 34, 59, 337, DateTimeKind.Local).AddTicks(3782));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 902,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 15, 2, 34, 59, 337, DateTimeKind.Local).AddTicks(3785));

            migrationBuilder.CreateIndex(
                name: "IX_ProductVariantInventories_BottleId_ColorId_SizeId",
                table: "ProductVariantInventories",
                columns: new[] { "BottleId", "ColorId", "SizeId" },
                unique: true);
        }
    }
}
