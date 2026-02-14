using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OceanaAura.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddingInventoryPerColor : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "OptionInventories",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ColorId = table.Column<int>(type: "int", nullable: false),
                    SizeId = table.Column<int>(type: "int", nullable: false),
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
                    table.PrimaryKey("PK_OptionInventories", x => x.Id);
                });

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
                name: "IX_OptionInventories_ColorId_SizeId",
                table: "OptionInventories",
                columns: new[] { "ColorId", "SizeId" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "OptionInventories");

            migrationBuilder.UpdateData(
                table: "lookUpCategories",
                keyColumn: "CategoryId",
                keyValue: 1,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 13, 19, 21, 9, 206, DateTimeKind.Local).AddTicks(9774));

            migrationBuilder.UpdateData(
                table: "lookUpCategories",
                keyColumn: "CategoryId",
                keyValue: 2,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 13, 19, 21, 9, 206, DateTimeKind.Local).AddTicks(9777));

            migrationBuilder.UpdateData(
                table: "lookUpCategories",
                keyColumn: "CategoryId",
                keyValue: 3,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 13, 19, 21, 9, 206, DateTimeKind.Local).AddTicks(9781));

            migrationBuilder.UpdateData(
                table: "lookUpCategories",
                keyColumn: "CategoryId",
                keyValue: 4,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 13, 19, 21, 9, 206, DateTimeKind.Local).AddTicks(9779));

            migrationBuilder.UpdateData(
                table: "lookUpCategories",
                keyColumn: "CategoryId",
                keyValue: 5,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 13, 19, 21, 9, 206, DateTimeKind.Local).AddTicks(9783));

            migrationBuilder.UpdateData(
                table: "lookUpCategories",
                keyColumn: "CategoryId",
                keyValue: 6,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 13, 19, 21, 9, 206, DateTimeKind.Local).AddTicks(9785));

            migrationBuilder.UpdateData(
                table: "lookUpCategories",
                keyColumn: "CategoryId",
                keyValue: 7,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 13, 19, 21, 9, 206, DateTimeKind.Local).AddTicks(9787));

            migrationBuilder.UpdateData(
                table: "lookUpCategories",
                keyColumn: "CategoryId",
                keyValue: 8,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 13, 19, 21, 9, 206, DateTimeKind.Local).AddTicks(9789));

            migrationBuilder.UpdateData(
                table: "lookUpCategories",
                keyColumn: "CategoryId",
                keyValue: 9,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 13, 19, 21, 9, 206, DateTimeKind.Local).AddTicks(9791));

            migrationBuilder.UpdateData(
                table: "lookUpCategories",
                keyColumn: "CategoryId",
                keyValue: 10,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 13, 19, 21, 9, 206, DateTimeKind.Local).AddTicks(9733));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 100,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 13, 19, 21, 9, 206, DateTimeKind.Local).AddTicks(9882));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 101,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 13, 19, 21, 9, 206, DateTimeKind.Local).AddTicks(9885));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 200,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 13, 19, 21, 9, 206, DateTimeKind.Local).AddTicks(9887));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 300,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 13, 19, 21, 9, 206, DateTimeKind.Local).AddTicks(9895));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 301,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 13, 19, 21, 9, 206, DateTimeKind.Local).AddTicks(9897));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 400,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 13, 19, 21, 9, 206, DateTimeKind.Local).AddTicks(9889));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 401,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 13, 19, 21, 9, 206, DateTimeKind.Local).AddTicks(9891));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 402,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 13, 19, 21, 9, 206, DateTimeKind.Local).AddTicks(9893));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 500,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 13, 19, 21, 9, 206, DateTimeKind.Local).AddTicks(9899));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 501,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 13, 19, 21, 9, 206, DateTimeKind.Local).AddTicks(9901));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 502,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 13, 19, 21, 9, 206, DateTimeKind.Local).AddTicks(9903));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 503,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 13, 19, 21, 9, 206, DateTimeKind.Local).AddTicks(9905));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 504,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 13, 19, 21, 9, 206, DateTimeKind.Local).AddTicks(9907));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 505,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 13, 19, 21, 9, 206, DateTimeKind.Local).AddTicks(9909));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 506,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 13, 19, 21, 9, 206, DateTimeKind.Local).AddTicks(9912));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 507,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 13, 19, 21, 9, 206, DateTimeKind.Local).AddTicks(9914));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 508,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 13, 19, 21, 9, 206, DateTimeKind.Local).AddTicks(9916));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 509,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 13, 19, 21, 9, 206, DateTimeKind.Local).AddTicks(9917));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 510,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 13, 19, 21, 9, 206, DateTimeKind.Local).AddTicks(9919));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 511,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 13, 19, 21, 9, 206, DateTimeKind.Local).AddTicks(9921));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 512,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 13, 19, 21, 9, 206, DateTimeKind.Local).AddTicks(9923));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 513,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 13, 19, 21, 9, 206, DateTimeKind.Local).AddTicks(9925));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 514,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 13, 19, 21, 9, 206, DateTimeKind.Local).AddTicks(9927));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 515,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 13, 19, 21, 9, 206, DateTimeKind.Local).AddTicks(9929));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 516,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 13, 19, 21, 9, 206, DateTimeKind.Local).AddTicks(9931));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 701,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 13, 19, 21, 9, 206, DateTimeKind.Local).AddTicks(9933));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 702,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 13, 19, 21, 9, 206, DateTimeKind.Local).AddTicks(9935));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 800,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 13, 19, 21, 9, 206, DateTimeKind.Local).AddTicks(9937));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 801,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 13, 19, 21, 9, 206, DateTimeKind.Local).AddTicks(9939));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 802,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 13, 19, 21, 9, 206, DateTimeKind.Local).AddTicks(9941));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 803,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 13, 19, 21, 9, 206, DateTimeKind.Local).AddTicks(9943));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 900,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 13, 19, 21, 9, 206, DateTimeKind.Local).AddTicks(9945));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 901,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 13, 19, 21, 9, 206, DateTimeKind.Local).AddTicks(9947));

            migrationBuilder.UpdateData(
                table: "lookups",
                keyColumn: "LookUpId",
                keyValue: 902,
                column: "CreatedOn",
                value: new DateTime(2025, 8, 13, 19, 21, 9, 206, DateTimeKind.Local).AddTicks(9949));
        }
    }
}
