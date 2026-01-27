using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ResnaWebServices.RepositoryLayer.Migrations
{
    /// <inheritdoc />
    public partial class RenameServiceProvider : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_WebCloudProviderCredentials_Users_LastChangedByUserId",
                table: "WebCloudProviderCredentials");

            migrationBuilder.DropForeignKey(
                name: "FK_WebCloudProviderCredentials_WebCloudProviders_CloudProviderId",
                table: "WebCloudProviderCredentials");

            migrationBuilder.DropForeignKey(
                name: "FK_WebCloudProviderNodes_WebCloudProviders_CloudProviderId",
                table: "WebCloudProviderNodes");

            migrationBuilder.DropForeignKey(
                name: "FK_WebCloudProviders_WebCloudProviderTypes_TypeId",
                table: "WebCloudProviders");

            migrationBuilder.DropForeignKey(
                name: "FK_WebProductItemCloudProviders_WebCloudProviderNodes_DefaultNodeId",
                table: "WebProductItemCloudProviders");

            migrationBuilder.DropForeignKey(
                name: "FK_WebProductItemCloudProviders_WebCloudProviders_CloudProviderId",
                table: "WebProductItemCloudProviders");

            migrationBuilder.DropForeignKey(
                name: "FK_WebProductItemCloudProviders_WebProductItems_ProductItemId",
                table: "WebProductItemCloudProviders");

            migrationBuilder.DropForeignKey(
                name: "FK_WebServices_WebCloudProviderNodes_CloudProviderNodeId",
                table: "WebServices");

            migrationBuilder.DropForeignKey(
                name: "FK_WebServices_WebCloudProviders_CloudProviderId",
                table: "WebServices");

            migrationBuilder.DropPrimaryKey(
                name: "PK_WebProductItemCloudProviders",
                table: "WebProductItemCloudProviders");

            migrationBuilder.DropPrimaryKey(
                name: "PK_WebCloudProviderTypes",
                table: "WebCloudProviderTypes");

            migrationBuilder.DropPrimaryKey(
                name: "PK_WebCloudProviders",
                table: "WebCloudProviders");

            migrationBuilder.DropPrimaryKey(
                name: "PK_WebCloudProviderNodes",
                table: "WebCloudProviderNodes");

            migrationBuilder.DropPrimaryKey(
                name: "PK_WebCloudProviderCredentials",
                table: "WebCloudProviderCredentials");

            migrationBuilder.RenameTable(
                name: "WebProductItemCloudProviders",
                newName: "WebProductItemCloudProvider");

            migrationBuilder.RenameTable(
                name: "WebCloudProviderTypes",
                newName: "WebCloudProviderType");

            migrationBuilder.RenameTable(
                name: "WebCloudProviders",
                newName: "WebCloudProvider");

            migrationBuilder.RenameTable(
                name: "WebCloudProviderNodes",
                newName: "WebCloudProviderNode");

            migrationBuilder.RenameTable(
                name: "WebCloudProviderCredentials",
                newName: "WebCloudProviderCredential");

            migrationBuilder.RenameColumn(
                name: "CloudProviderNodeId",
                table: "WebServices",
                newName: "WebCloudProviderNodeId");

            migrationBuilder.RenameColumn(
                name: "CloudProviderId",
                table: "WebServices",
                newName: "WebCloudProviderId");

            migrationBuilder.RenameIndex(
                name: "IX_WebServices_CloudProviderNodeId",
                table: "WebServices",
                newName: "IX_WebServices_WebCloudProviderNodeId");

            migrationBuilder.RenameIndex(
                name: "IX_WebServices_CloudProviderId",
                table: "WebServices",
                newName: "IX_WebServices_WebCloudProviderId");

            migrationBuilder.RenameIndex(
                name: "IX_WebProductItemCloudProviders_ProductItemId_CloudProviderId",
                table: "WebProductItemCloudProvider",
                newName: "IX_WebProductItemCloudProvider_ProductItemId_CloudProviderId");

            migrationBuilder.RenameIndex(
                name: "IX_WebProductItemCloudProviders_DefaultNodeId",
                table: "WebProductItemCloudProvider",
                newName: "IX_WebProductItemCloudProvider_DefaultNodeId");

            migrationBuilder.RenameIndex(
                name: "IX_WebProductItemCloudProviders_CloudProviderId",
                table: "WebProductItemCloudProvider",
                newName: "IX_WebProductItemCloudProvider_CloudProviderId");

            migrationBuilder.RenameIndex(
                name: "IX_WebCloudProviderTypes_Key",
                table: "WebCloudProviderType",
                newName: "IX_WebCloudProviderType_Key");

            migrationBuilder.RenameIndex(
                name: "IX_WebCloudProviders_TypeId",
                table: "WebCloudProvider",
                newName: "IX_WebCloudProvider_TypeId");

            migrationBuilder.RenameIndex(
                name: "IX_WebCloudProviders_Name",
                table: "WebCloudProvider",
                newName: "IX_WebCloudProvider_Name");

            migrationBuilder.RenameIndex(
                name: "IX_WebCloudProviders_IsActive",
                table: "WebCloudProvider",
                newName: "IX_WebCloudProvider_IsActive");

            migrationBuilder.RenameIndex(
                name: "IX_WebCloudProviderNodes_IsActive",
                table: "WebCloudProviderNode",
                newName: "IX_WebCloudProviderNode_IsActive");

            migrationBuilder.RenameIndex(
                name: "IX_WebCloudProviderNodes_CloudProviderId",
                table: "WebCloudProviderNode",
                newName: "IX_WebCloudProviderNode_CloudProviderId");

            migrationBuilder.RenameIndex(
                name: "IX_WebCloudProviderCredentials_LastChangedByUserId",
                table: "WebCloudProviderCredential",
                newName: "IX_WebCloudProviderCredential_LastChangedByUserId");

            migrationBuilder.RenameIndex(
                name: "IX_WebCloudProviderCredentials_CloudProviderId",
                table: "WebCloudProviderCredential",
                newName: "IX_WebCloudProviderCredential_CloudProviderId");

            migrationBuilder.AddColumn<int>(
                name: "ServicePanelId",
                table: "WebServices",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ServicePanelNodeId",
                table: "WebServices",
                type: "int",
                nullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_WebProductItemCloudProvider",
                table: "WebProductItemCloudProvider",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_WebCloudProviderType",
                table: "WebCloudProviderType",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_WebCloudProvider",
                table: "WebCloudProvider",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_WebCloudProviderNode",
                table: "WebCloudProviderNode",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_WebCloudProviderCredential",
                table: "WebCloudProviderCredential",
                column: "Id");

            migrationBuilder.CreateTable(
                name: "WebServicePanelTypes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Key = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    NameEn = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IconClass = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ColorClass = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RequiresApi = table.Column<bool>(type: "bit", nullable: false),
                    SupportsCapacity = table.Column<bool>(type: "bit", nullable: false),
                    DisplayOrder = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WebServicePanelTypes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "WebServicePanels",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TypeId = table.Column<int>(type: "int", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DisplayName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Host = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Port = table.Column<int>(type: "int", nullable: false),
                    UseSsl = table.Column<bool>(type: "bit", nullable: false),
                    ApiBaseUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CustomerDirectLoginUrlTemplate = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EnableDirectLogin = table.Column<bool>(type: "bit", nullable: false),
                    CustomerPanelUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MaxCapacity = table.Column<int>(type: "int", nullable: false),
                    UsedCapacity = table.Column<int>(type: "int", nullable: false),
                    ReservedCapacity = table.Column<int>(type: "int", nullable: false),
                    CapacityWarningThreshold = table.Column<int>(type: "int", nullable: false),
                    Priority = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    AllowAutoAssign = table.Column<bool>(type: "bit", nullable: false),
                    IsDefault = table.Column<bool>(type: "bit", nullable: false),
                    LastHealthCheck = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsHealthy = table.Column<bool>(type: "bit", nullable: false),
                    LastError = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ConsecutiveFailures = table.Column<int>(type: "int", nullable: false),
                    Metadata = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AdminNotes = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WebServicePanels", x => x.Id);
                    table.ForeignKey(
                        name: "FK_WebServicePanels_WebServicePanelTypes_TypeId",
                        column: x => x.TypeId,
                        principalTable: "WebServicePanelTypes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "WebServicePanelCredentials",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ServicePanelId = table.Column<int>(type: "int", nullable: false),
                    EncryptedUsername = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EncryptedPassword = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EncryptedApiToken = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EncryptedApiKey = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EncryptedSecretKey = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EncryptedExtraData = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LastChangedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastChangedByUserId = table.Column<int>(type: "int", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WebServicePanelCredentials", x => x.Id);
                    table.ForeignKey(
                        name: "FK_WebServicePanelCredentials_Users_LastChangedByUserId",
                        column: x => x.LastChangedByUserId,
                        principalTable: "Users",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_WebServicePanelCredentials_WebServicePanels_ServicePanelId",
                        column: x => x.ServicePanelId,
                        principalTable: "WebServicePanels",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "WebServicePanelNodes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ServicePanelId = table.Column<int>(type: "int", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DisplayName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ExternalNodeId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TotalRamMB = table.Column<int>(type: "int", nullable: false),
                    UsedRamMB = table.Column<int>(type: "int", nullable: false),
                    TotalCpuCores = table.Column<int>(type: "int", nullable: false),
                    UsedCpuCores = table.Column<int>(type: "int", nullable: false),
                    TotalStorageGB = table.Column<int>(type: "int", nullable: false),
                    UsedStorageGB = table.Column<int>(type: "int", nullable: false),
                    MaxCapacity = table.Column<int>(type: "int", nullable: false),
                    UsedCapacity = table.Column<int>(type: "int", nullable: false),
                    Priority = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    AllowAutoAssign = table.Column<bool>(type: "bit", nullable: false),
                    LastSyncDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsOnline = table.Column<bool>(type: "bit", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WebServicePanelNodes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_WebServicePanelNodes_WebServicePanels_ServicePanelId",
                        column: x => x.ServicePanelId,
                        principalTable: "WebServicePanels",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "WebProductItemServicePanels",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProductItemId = table.Column<int>(type: "int", nullable: false),
                    ServicePanelId = table.Column<int>(type: "int", nullable: false),
                    PackageName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PlanId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TemplateId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TemplateName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DefaultNodeId = table.Column<int>(type: "int", nullable: true),
                    RamMB = table.Column<int>(type: "int", nullable: true),
                    CpuCores = table.Column<int>(type: "int", nullable: true),
                    DiskGB = table.Column<int>(type: "int", nullable: true),
                    BandwidthGB = table.Column<int>(type: "int", nullable: true),
                    Priority = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    ExtraData = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WebProductItemServicePanels", x => x.Id);
                    table.ForeignKey(
                        name: "FK_WebProductItemServicePanels_WebProductItems_ProductItemId",
                        column: x => x.ProductItemId,
                        principalTable: "WebProductItems",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_WebProductItemServicePanels_WebServicePanelNodes_DefaultNodeId",
                        column: x => x.DefaultNodeId,
                        principalTable: "WebServicePanelNodes",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_WebProductItemServicePanels_WebServicePanels_ServicePanelId",
                        column: x => x.ServicePanelId,
                        principalTable: "WebServicePanels",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_WebServices_ServicePanelId",
                table: "WebServices",
                column: "ServicePanelId");

            migrationBuilder.CreateIndex(
                name: "IX_WebServices_ServicePanelNodeId",
                table: "WebServices",
                column: "ServicePanelNodeId");

            migrationBuilder.CreateIndex(
                name: "IX_WebProductItemServicePanels_DefaultNodeId",
                table: "WebProductItemServicePanels",
                column: "DefaultNodeId");

            migrationBuilder.CreateIndex(
                name: "IX_WebProductItemServicePanels_ProductItemId",
                table: "WebProductItemServicePanels",
                column: "ProductItemId");

            migrationBuilder.CreateIndex(
                name: "IX_WebProductItemServicePanels_ServicePanelId",
                table: "WebProductItemServicePanels",
                column: "ServicePanelId");

            migrationBuilder.CreateIndex(
                name: "IX_WebServicePanelCredentials_LastChangedByUserId",
                table: "WebServicePanelCredentials",
                column: "LastChangedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_WebServicePanelCredentials_ServicePanelId",
                table: "WebServicePanelCredentials",
                column: "ServicePanelId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_WebServicePanelNodes_ServicePanelId",
                table: "WebServicePanelNodes",
                column: "ServicePanelId");

            migrationBuilder.CreateIndex(
                name: "IX_WebServicePanels_TypeId",
                table: "WebServicePanels",
                column: "TypeId");

            migrationBuilder.AddForeignKey(
                name: "FK_WebCloudProvider_WebCloudProviderType_TypeId",
                table: "WebCloudProvider",
                column: "TypeId",
                principalTable: "WebCloudProviderType",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_WebCloudProviderCredential_Users_LastChangedByUserId",
                table: "WebCloudProviderCredential",
                column: "LastChangedByUserId",
                principalTable: "Users",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_WebCloudProviderCredential_WebCloudProvider_CloudProviderId",
                table: "WebCloudProviderCredential",
                column: "CloudProviderId",
                principalTable: "WebCloudProvider",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_WebCloudProviderNode_WebCloudProvider_CloudProviderId",
                table: "WebCloudProviderNode",
                column: "CloudProviderId",
                principalTable: "WebCloudProvider",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_WebProductItemCloudProvider_WebCloudProviderNode_DefaultNodeId",
                table: "WebProductItemCloudProvider",
                column: "DefaultNodeId",
                principalTable: "WebCloudProviderNode",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_WebProductItemCloudProvider_WebCloudProvider_CloudProviderId",
                table: "WebProductItemCloudProvider",
                column: "CloudProviderId",
                principalTable: "WebCloudProvider",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_WebProductItemCloudProvider_WebProductItems_ProductItemId",
                table: "WebProductItemCloudProvider",
                column: "ProductItemId",
                principalTable: "WebProductItems",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_WebServices_WebCloudProviderNode_WebCloudProviderNodeId",
                table: "WebServices",
                column: "WebCloudProviderNodeId",
                principalTable: "WebCloudProviderNode",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_WebServices_WebCloudProvider_WebCloudProviderId",
                table: "WebServices",
                column: "WebCloudProviderId",
                principalTable: "WebCloudProvider",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_WebServices_WebServicePanelNodes_ServicePanelNodeId",
                table: "WebServices",
                column: "ServicePanelNodeId",
                principalTable: "WebServicePanelNodes",
                principalColumn: "Id",
                onDelete: ReferentialAction.NoAction);

            migrationBuilder.AddForeignKey(
                name: "FK_WebServices_WebServicePanels_ServicePanelId",
                table: "WebServices",
                column: "ServicePanelId",
                principalTable: "WebServicePanels",
                principalColumn: "Id",
                onDelete: ReferentialAction.NoAction);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_WebCloudProvider_WebCloudProviderType_TypeId",
                table: "WebCloudProvider");

            migrationBuilder.DropForeignKey(
                name: "FK_WebCloudProviderCredential_Users_LastChangedByUserId",
                table: "WebCloudProviderCredential");

            migrationBuilder.DropForeignKey(
                name: "FK_WebCloudProviderCredential_WebCloudProvider_CloudProviderId",
                table: "WebCloudProviderCredential");

            migrationBuilder.DropForeignKey(
                name: "FK_WebCloudProviderNode_WebCloudProvider_CloudProviderId",
                table: "WebCloudProviderNode");

            migrationBuilder.DropForeignKey(
                name: "FK_WebProductItemCloudProvider_WebCloudProviderNode_DefaultNodeId",
                table: "WebProductItemCloudProvider");

            migrationBuilder.DropForeignKey(
                name: "FK_WebProductItemCloudProvider_WebCloudProvider_CloudProviderId",
                table: "WebProductItemCloudProvider");

            migrationBuilder.DropForeignKey(
                name: "FK_WebProductItemCloudProvider_WebProductItems_ProductItemId",
                table: "WebProductItemCloudProvider");

            migrationBuilder.DropForeignKey(
                name: "FK_WebServices_WebCloudProviderNode_WebCloudProviderNodeId",
                table: "WebServices");

            migrationBuilder.DropForeignKey(
                name: "FK_WebServices_WebCloudProvider_WebCloudProviderId",
                table: "WebServices");

            migrationBuilder.DropForeignKey(
                name: "FK_WebServices_WebServicePanelNodes_ServicePanelNodeId",
                table: "WebServices");

            migrationBuilder.DropForeignKey(
                name: "FK_WebServices_WebServicePanels_ServicePanelId",
                table: "WebServices");

            migrationBuilder.DropTable(
                name: "WebProductItemServicePanels");

            migrationBuilder.DropTable(
                name: "WebServicePanelCredentials");

            migrationBuilder.DropTable(
                name: "WebServicePanelNodes");

            migrationBuilder.DropTable(
                name: "WebServicePanels");

            migrationBuilder.DropTable(
                name: "WebServicePanelTypes");

            migrationBuilder.DropIndex(
                name: "IX_WebServices_ServicePanelId",
                table: "WebServices");

            migrationBuilder.DropIndex(
                name: "IX_WebServices_ServicePanelNodeId",
                table: "WebServices");

            migrationBuilder.DropPrimaryKey(
                name: "PK_WebProductItemCloudProvider",
                table: "WebProductItemCloudProvider");

            migrationBuilder.DropPrimaryKey(
                name: "PK_WebCloudProviderType",
                table: "WebCloudProviderType");

            migrationBuilder.DropPrimaryKey(
                name: "PK_WebCloudProviderNode",
                table: "WebCloudProviderNode");

            migrationBuilder.DropPrimaryKey(
                name: "PK_WebCloudProviderCredential",
                table: "WebCloudProviderCredential");

            migrationBuilder.DropPrimaryKey(
                name: "PK_WebCloudProvider",
                table: "WebCloudProvider");

            migrationBuilder.DropColumn(
                name: "ServicePanelId",
                table: "WebServices");

            migrationBuilder.DropColumn(
                name: "ServicePanelNodeId",
                table: "WebServices");

            migrationBuilder.RenameTable(
                name: "WebProductItemCloudProvider",
                newName: "WebProductItemCloudProviders");

            migrationBuilder.RenameTable(
                name: "WebCloudProviderType",
                newName: "WebCloudProviderTypes");

            migrationBuilder.RenameTable(
                name: "WebCloudProviderNode",
                newName: "WebCloudProviderNodes");

            migrationBuilder.RenameTable(
                name: "WebCloudProviderCredential",
                newName: "WebCloudProviderCredentials");

            migrationBuilder.RenameTable(
                name: "WebCloudProvider",
                newName: "WebCloudProviders");

            migrationBuilder.RenameColumn(
                name: "WebCloudProviderNodeId",
                table: "WebServices",
                newName: "CloudProviderNodeId");

            migrationBuilder.RenameColumn(
                name: "WebCloudProviderId",
                table: "WebServices",
                newName: "CloudProviderId");

            migrationBuilder.RenameIndex(
                name: "IX_WebServices_WebCloudProviderNodeId",
                table: "WebServices",
                newName: "IX_WebServices_CloudProviderNodeId");

            migrationBuilder.RenameIndex(
                name: "IX_WebServices_WebCloudProviderId",
                table: "WebServices",
                newName: "IX_WebServices_CloudProviderId");

            migrationBuilder.RenameIndex(
                name: "IX_WebProductItemCloudProvider_ProductItemId_CloudProviderId",
                table: "WebProductItemCloudProviders",
                newName: "IX_WebProductItemCloudProviders_ProductItemId_CloudProviderId");

            migrationBuilder.RenameIndex(
                name: "IX_WebProductItemCloudProvider_DefaultNodeId",
                table: "WebProductItemCloudProviders",
                newName: "IX_WebProductItemCloudProviders_DefaultNodeId");

            migrationBuilder.RenameIndex(
                name: "IX_WebProductItemCloudProvider_CloudProviderId",
                table: "WebProductItemCloudProviders",
                newName: "IX_WebProductItemCloudProviders_CloudProviderId");

            migrationBuilder.RenameIndex(
                name: "IX_WebCloudProviderType_Key",
                table: "WebCloudProviderTypes",
                newName: "IX_WebCloudProviderTypes_Key");

            migrationBuilder.RenameIndex(
                name: "IX_WebCloudProviderNode_IsActive",
                table: "WebCloudProviderNodes",
                newName: "IX_WebCloudProviderNodes_IsActive");

            migrationBuilder.RenameIndex(
                name: "IX_WebCloudProviderNode_CloudProviderId",
                table: "WebCloudProviderNodes",
                newName: "IX_WebCloudProviderNodes_CloudProviderId");

            migrationBuilder.RenameIndex(
                name: "IX_WebCloudProviderCredential_LastChangedByUserId",
                table: "WebCloudProviderCredentials",
                newName: "IX_WebCloudProviderCredentials_LastChangedByUserId");

            migrationBuilder.RenameIndex(
                name: "IX_WebCloudProviderCredential_CloudProviderId",
                table: "WebCloudProviderCredentials",
                newName: "IX_WebCloudProviderCredentials_CloudProviderId");

            migrationBuilder.RenameIndex(
                name: "IX_WebCloudProvider_TypeId",
                table: "WebCloudProviders",
                newName: "IX_WebCloudProviders_TypeId");

            migrationBuilder.RenameIndex(
                name: "IX_WebCloudProvider_Name",
                table: "WebCloudProviders",
                newName: "IX_WebCloudProviders_Name");

            migrationBuilder.RenameIndex(
                name: "IX_WebCloudProvider_IsActive",
                table: "WebCloudProviders",
                newName: "IX_WebCloudProviders_IsActive");

            migrationBuilder.AddPrimaryKey(
                name: "PK_WebProductItemCloudProviders",
                table: "WebProductItemCloudProviders",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_WebCloudProviderTypes",
                table: "WebCloudProviderTypes",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_WebCloudProviderNodes",
                table: "WebCloudProviderNodes",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_WebCloudProviderCredentials",
                table: "WebCloudProviderCredentials",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_WebCloudProviders",
                table: "WebCloudProviders",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_WebCloudProviderCredentials_Users_LastChangedByUserId",
                table: "WebCloudProviderCredentials",
                column: "LastChangedByUserId",
                principalTable: "Users",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_WebCloudProviderCredentials_WebCloudProviders_CloudProviderId",
                table: "WebCloudProviderCredentials",
                column: "CloudProviderId",
                principalTable: "WebCloudProviders",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_WebCloudProviderNodes_WebCloudProviders_CloudProviderId",
                table: "WebCloudProviderNodes",
                column: "CloudProviderId",
                principalTable: "WebCloudProviders",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_WebCloudProviders_WebCloudProviderTypes_TypeId",
                table: "WebCloudProviders",
                column: "TypeId",
                principalTable: "WebCloudProviderTypes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_WebProductItemCloudProviders_WebCloudProviderNodes_DefaultNodeId",
                table: "WebProductItemCloudProviders",
                column: "DefaultNodeId",
                principalTable: "WebCloudProviderNodes",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_WebProductItemCloudProviders_WebCloudProviders_CloudProviderId",
                table: "WebProductItemCloudProviders",
                column: "CloudProviderId",
                principalTable: "WebCloudProviders",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_WebProductItemCloudProviders_WebProductItems_ProductItemId",
                table: "WebProductItemCloudProviders",
                column: "ProductItemId",
                principalTable: "WebProductItems",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_WebServices_WebCloudProviderNodes_CloudProviderNodeId",
                table: "WebServices",
                column: "CloudProviderNodeId",
                principalTable: "WebCloudProviderNodes",
                principalColumn: "Id",
                onDelete: ReferentialAction.NoAction);

            migrationBuilder.AddForeignKey(
                name: "FK_WebServices_WebCloudProviders_CloudProviderId",
                table: "WebServices",
                column: "CloudProviderId",
                principalTable: "WebCloudProviders",
                principalColumn: "Id",
                onDelete: ReferentialAction.NoAction);
        }
    }
}
