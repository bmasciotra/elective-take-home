using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace api.Migrations
{
    /// <inheritdoc />
    public partial class _1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "Cohorts");

            migrationBuilder.DropColumn(
                name: "IsCompleted",
                table: "Cohorts");

            migrationBuilder.DropColumn(
                name: "Name",
                table: "Cohorts");

            migrationBuilder.RenameColumn(
                name: "Creators",
                table: "Cohorts",
                newName: "Order");

            migrationBuilder.RenameColumn(
                name: "CreatedAt",
                table: "Cohorts",
                newName: "EnqueuedAt");

            migrationBuilder.RenameColumn(
                name: "Capacity",
                table: "Cohorts",
                newName: "NumberOfCreators");

            migrationBuilder.AddColumn<DateTime>(
                name: "DequeuedAt",
                table: "Cohorts",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "WaitlistId",
                table: "Cohorts",
                type: "uuid",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "Waitlist",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    Capacity = table.Column<int>(type: "integer", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Waitlist", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Cohorts_WaitlistId",
                table: "Cohorts",
                column: "WaitlistId");

            migrationBuilder.AddForeignKey(
                name: "FK_Cohorts_Waitlist_WaitlistId",
                table: "Cohorts",
                column: "WaitlistId",
                principalTable: "Waitlist",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Cohorts_Waitlist_WaitlistId",
                table: "Cohorts");

            migrationBuilder.DropTable(
                name: "Waitlist");

            migrationBuilder.DropIndex(
                name: "IX_Cohorts_WaitlistId",
                table: "Cohorts");

            migrationBuilder.DropColumn(
                name: "DequeuedAt",
                table: "Cohorts");

            migrationBuilder.DropColumn(
                name: "WaitlistId",
                table: "Cohorts");

            migrationBuilder.RenameColumn(
                name: "Order",
                table: "Cohorts",
                newName: "Creators");

            migrationBuilder.RenameColumn(
                name: "NumberOfCreators",
                table: "Cohorts",
                newName: "Capacity");

            migrationBuilder.RenameColumn(
                name: "EnqueuedAt",
                table: "Cohorts",
                newName: "CreatedAt");

            migrationBuilder.AddColumn<bool>(
                name: "IsActive",
                table: "Cohorts",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsCompleted",
                table: "Cohorts",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "Name",
                table: "Cohorts",
                type: "character varying(25)",
                maxLength: 25,
                nullable: false,
                defaultValue: "");
        }
    }
}
