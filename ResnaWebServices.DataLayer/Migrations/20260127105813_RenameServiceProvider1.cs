using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ResnaWebServices.RepositoryLayer.Migrations
{
    /// <inheritdoc />
    public partial class RenameServiceProvider1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_WebServices_WebServicePanelNodes_ServicePanelNodeId",
                table: "WebServices");

            migrationBuilder.DropForeignKey(
                name: "FK_WebServices_WebServicePanels_ServicePanelId",
                table: "WebServices");

            migrationBuilder.AddForeignKey(
                name: "FK_WebServices_WebServicePanelNodes_ServicePanelNodeId",
                table: "WebServices",
                column: "ServicePanelNodeId",
                principalTable: "WebServicePanelNodes",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_WebServices_WebServicePanels_ServicePanelId",
                table: "WebServices",
                column: "ServicePanelId",
                principalTable: "WebServicePanels",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_WebServices_WebServicePanelNodes_ServicePanelNodeId",
                table: "WebServices");

            migrationBuilder.DropForeignKey(
                name: "FK_WebServices_WebServicePanels_ServicePanelId",
                table: "WebServices");

            migrationBuilder.AddForeignKey(
                name: "FK_WebServices_WebServicePanelNodes_ServicePanelNodeId",
                table: "WebServices",
                column: "ServicePanelNodeId",
                principalTable: "WebServicePanelNodes",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_WebServices_WebServicePanels_ServicePanelId",
                table: "WebServices",
                column: "ServicePanelId",
                principalTable: "WebServicePanels",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }
    }
}
