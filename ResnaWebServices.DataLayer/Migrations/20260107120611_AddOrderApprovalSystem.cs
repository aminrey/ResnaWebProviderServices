using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ResnaWebServices.RepositoryLayer.Migrations
{
    /// <inheritdoc />
    public partial class AddOrderApprovalSystem : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "RequiredApprovalSteps",
                table: "WebProductItems",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "WebOrderApprovals",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OrderId = table.Column<int>(type: "int", nullable: false),
                    Step = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    StepOrder = table.Column<int>(type: "int", nullable: false),
                    ActionByUserId = table.Column<int>(type: "int", nullable: true),
                    ActionDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Comments = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DueDateHours = table.Column<int>(type: "int", nullable: true),
                    DueDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ReminderSent = table.Column<bool>(type: "bit", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WebOrderApprovals", x => x.Id);
                    table.ForeignKey(
                        name: "FK_WebOrderApprovals_Users_ActionByUserId",
                        column: x => x.ActionByUserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_WebOrderApprovals_WebOrders_OrderId",
                        column: x => x.OrderId,
                        principalTable: "WebOrders",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_WebOrderApprovals_ActionByUserId",
                table: "WebOrderApprovals",
                column: "ActionByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_WebOrderApprovals_OrderId",
                table: "WebOrderApprovals",
                column: "OrderId");

            migrationBuilder.CreateIndex(
                name: "IX_WebOrderApprovals_OrderId_Step",
                table: "WebOrderApprovals",
                columns: new[] { "OrderId", "Step" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_WebOrderApprovals_Status",
                table: "WebOrderApprovals",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_WebOrderApprovals_Step",
                table: "WebOrderApprovals",
                column: "Step");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "WebOrderApprovals");

            migrationBuilder.DropColumn(
                name: "RequiredApprovalSteps",
                table: "WebProductItems");
        }
    }
}
