using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ResnaWebServices.RepositoryLayer.Migrations
{
    /// <inheritdoc />
    public partial class AddActivationModeToProductItem : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "DurationDays",
                table: "WebServices",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "ActivationMode",
                table: "WebProductItems",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "AutoActivationDelayMinutes",
                table: "WebProductItems",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "ServiceDurationDays",
                table: "WebProductItems",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<bool>(
                name: "IsAutoConfirmed",
                table: "WebOrders",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "ScheduledActivationDate",
                table: "WebOrders",
                type: "datetime2",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DurationDays",
                table: "WebServices");

            migrationBuilder.DropColumn(
                name: "ActivationMode",
                table: "WebProductItems");

            migrationBuilder.DropColumn(
                name: "AutoActivationDelayMinutes",
                table: "WebProductItems");

            migrationBuilder.DropColumn(
                name: "ServiceDurationDays",
                table: "WebProductItems");

            migrationBuilder.DropColumn(
                name: "IsAutoConfirmed",
                table: "WebOrders");

            migrationBuilder.DropColumn(
                name: "ScheduledActivationDate",
                table: "WebOrders");
        }
    }
}
