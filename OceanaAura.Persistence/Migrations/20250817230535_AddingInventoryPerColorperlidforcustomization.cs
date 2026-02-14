using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OceanaAura.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddingInventoryPerColorperlidforcustomization : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "CustomizeInventories",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SizeId = table.Column<int>(type: "int", nullable: false),
                    ColorId = table.Column<int>(type: "int", nullable: false),
                    LidId = table.Column<int>(type: "int", nullable: false),
                    BottleId = table.Column<int>(type: "int", nullable: false),
                    StockQty = table.Column<int>(type: "int", nullable: false),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifyOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifyBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CustomizeInventories", x => x.Id);
                });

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

            migrationBuilder.CreateIndex(
                name: "IX_CustomizeInventories_SizeId_ColorId_LidId",
                table: "CustomizeInventories",
                columns: new[] { "SizeId", "ColorId", "LidId" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CustomizeInventories");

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
        }
    }
}
