using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EventReservation.Core.Migrations
{
    /// <inheritdoc />
    public partial class ChangeSeatStatus : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsReserved",
                table: "Seats");

            migrationBuilder.AddColumn<Guid>(
                name: "BasketId",
                table: "Seats",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "SeatStatus",
                table: "Seats",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "Baskets",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    SeatIds = table.Column<Guid[]>(type: "uuid[]", nullable: false),
                    BasketCreationDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Baskets", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Seats_BasketId",
                table: "Seats",
                column: "BasketId");

            migrationBuilder.AddForeignKey(
                name: "FK_Seats_Baskets_BasketId",
                table: "Seats",
                column: "BasketId",
                principalTable: "Baskets",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Seats_Baskets_BasketId",
                table: "Seats");

            migrationBuilder.DropTable(
                name: "Baskets");

            migrationBuilder.DropIndex(
                name: "IX_Seats_BasketId",
                table: "Seats");

            migrationBuilder.DropColumn(
                name: "BasketId",
                table: "Seats");

            migrationBuilder.DropColumn(
                name: "SeatStatus",
                table: "Seats");

            migrationBuilder.AddColumn<bool>(
                name: "IsReserved",
                table: "Seats",
                type: "boolean",
                nullable: false,
                defaultValue: false);
        }
    }
}
