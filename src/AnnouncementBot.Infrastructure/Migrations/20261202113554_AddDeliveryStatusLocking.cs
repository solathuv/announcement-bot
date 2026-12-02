using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AnnouncementBot.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddDeliveryStatusLocking : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "LockToken",
                table: "DeliveryStatuses",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "LockedUntil",
                table: "DeliveryStatuses",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_DeliveryStatuses_Status_RetryCount_LockedUntil",
                table: "DeliveryStatuses",
                columns: new[] { "Status", "RetryCount", "LockedUntil" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_DeliveryStatuses_Status_RetryCount_LockedUntil",
                table: "DeliveryStatuses");

            migrationBuilder.DropColumn(
                name: "LockToken",
                table: "DeliveryStatuses");

            migrationBuilder.DropColumn(
                name: "LockedUntil",
                table: "DeliveryStatuses");
        }
    }
}
