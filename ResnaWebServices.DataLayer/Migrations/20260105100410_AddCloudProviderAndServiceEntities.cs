using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ResnaWebServices.RepositoryLayer.Migrations
{
    /// <inheritdoc />
    public partial class AddCloudProviderAndServiceEntities : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "WebCloudProviderTypes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Key = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    NameEn = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IconClass = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ColorClass = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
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
                    table.PrimaryKey("PK_WebCloudProviderTypes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "WebServiceStatuses",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Key = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    NameEn = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ColorClass = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    IconClass = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    DisplayOrder = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WebServiceStatuses", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "WebCloudProviders",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TypeId = table.Column<int>(type: "int", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    DisplayName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Host = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    Port = table.Column<int>(type: "int", nullable: false),
                    UseSsl = table.Column<bool>(type: "bit", nullable: false),
                    ApiBaseUrl = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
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
                    table.PrimaryKey("PK_WebCloudProviders", x => x.Id);
                    table.ForeignKey(
                        name: "FK_WebCloudProviders_WebCloudProviderTypes_TypeId",
                        column: x => x.TypeId,
                        principalTable: "WebCloudProviderTypes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "WebCloudProviderCredentials",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CloudProviderId = table.Column<int>(type: "int", nullable: false),
                    EncryptedUsername = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    EncryptedPassword = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    EncryptedApiToken = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    EncryptedApiKey = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    EncryptedSecretKey = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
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
                    table.PrimaryKey("PK_WebCloudProviderCredentials", x => x.Id);
                    table.ForeignKey(
                        name: "FK_WebCloudProviderCredentials_Users_LastChangedByUserId",
                        column: x => x.LastChangedByUserId,
                        principalTable: "Users",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_WebCloudProviderCredentials_WebCloudProviders_CloudProviderId",
                        column: x => x.CloudProviderId,
                        principalTable: "WebCloudProviders",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "WebCloudProviderNodes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CloudProviderId = table.Column<int>(type: "int", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    DisplayName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ExternalNodeId = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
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
                    table.PrimaryKey("PK_WebCloudProviderNodes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_WebCloudProviderNodes_WebCloudProviders_CloudProviderId",
                        column: x => x.CloudProviderId,
                        principalTable: "WebCloudProviders",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "WebProductItemCloudProviders",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProductItemId = table.Column<int>(type: "int", nullable: false),
                    CloudProviderId = table.Column<int>(type: "int", nullable: false),
                    PackageName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    PlanId = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    TemplateId = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    TemplateName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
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
                    table.PrimaryKey("PK_WebProductItemCloudProviders", x => x.Id);
                    table.ForeignKey(
                        name: "FK_WebProductItemCloudProviders_WebCloudProviderNodes_DefaultNodeId",
                        column: x => x.DefaultNodeId,
                        principalTable: "WebCloudProviderNodes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_WebProductItemCloudProviders_WebCloudProviders_CloudProviderId",
                        column: x => x.CloudProviderId,
                        principalTable: "WebCloudProviders",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_WebProductItemCloudProviders_WebProductItems_ProductItemId",
                        column: x => x.ProductItemId,
                        principalTable: "WebProductItems",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "WebServices",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ServiceNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    OrderItemId = table.Column<int>(type: "int", nullable: false),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    ProductItemId = table.Column<int>(type: "int", nullable: false),
                    StatusId = table.Column<int>(type: "int", nullable: false),
                    CloudProviderId = table.Column<int>(type: "int", nullable: true),
                    CloudProviderNodeId = table.Column<int>(type: "int", nullable: true),
                    ExternalServiceId = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    ExternalUsername = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    ProvisioningMode = table.Column<int>(type: "int", nullable: false),
                    ProvisionAttempts = table.Column<int>(type: "int", nullable: false),
                    LastProvisionError = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Domain = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    IpAddress = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ServiceName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ServiceData = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    StartDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ExpiryDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ProvisionedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    SuspendedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    TerminatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastSyncDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    NextRenewalDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DurationMonths = table.Column<int>(type: "int", nullable: false),
                    PaidAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Currency = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    CustomerNotes = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AdminNotes = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WebServices", x => x.Id);
                    table.ForeignKey(
                        name: "FK_WebServices_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_WebServices_WebCloudProviderNodes_CloudProviderNodeId",
                        column: x => x.CloudProviderNodeId,
                        principalTable: "WebCloudProviderNodes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_WebServices_WebCloudProviders_CloudProviderId",
                        column: x => x.CloudProviderId,
                        principalTable: "WebCloudProviders",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_WebServices_WebOrderItems_OrderItemId",
                        column: x => x.OrderItemId,
                        principalTable: "WebOrderItems",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_WebServices_WebProductItems_ProductItemId",
                        column: x => x.ProductItemId,
                        principalTable: "WebProductItems",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_WebServices_WebServiceStatuses_StatusId",
                        column: x => x.StatusId,
                        principalTable: "WebServiceStatuses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "WebProvisioningJobs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ServiceId = table.Column<int>(type: "int", nullable: false),
                    JobType = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    Priority = table.Column<int>(type: "int", nullable: false),
                    ScheduledAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    StartedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CompletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    RetryCount = table.Column<int>(type: "int", nullable: false),
                    MaxRetries = table.Column<int>(type: "int", nullable: false),
                    ErrorMessage = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    ResultData = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    InputData = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    HangfireJobId = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    CreatedByUserId = table.Column<int>(type: "int", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WebProvisioningJobs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_WebProvisioningJobs_Users_CreatedByUserId",
                        column: x => x.CreatedByUserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_WebProvisioningJobs_WebServices_ServiceId",
                        column: x => x.ServiceId,
                        principalTable: "WebServices",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "WebServiceCredentials",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ServiceId = table.Column<int>(type: "int", nullable: false),
                    CredentialType = table.Column<int>(type: "int", nullable: false),
                    CustomKey = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Label = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    EncryptedValue = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsOneTimeView = table.Column<bool>(type: "bit", nullable: false),
                    IsViewed = table.Column<bool>(type: "bit", nullable: false),
                    ViewedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ViewedByUserId = table.Column<int>(type: "int", nullable: true),
                    DisplayOrder = table.Column<int>(type: "int", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WebServiceCredentials", x => x.Id);
                    table.ForeignKey(
                        name: "FK_WebServiceCredentials_Users_ViewedByUserId",
                        column: x => x.ViewedByUserId,
                        principalTable: "Users",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_WebServiceCredentials_WebServices_ServiceId",
                        column: x => x.ServiceId,
                        principalTable: "WebServices",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "WebServiceLogs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ServiceId = table.Column<int>(type: "int", nullable: false),
                    Action = table.Column<int>(type: "int", nullable: false),
                    Message = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    MessageEn = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    Details = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UserId = table.Column<int>(type: "int", nullable: true),
                    IpAddress = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    IsSuccess = table.Column<bool>(type: "bit", nullable: false),
                    ErrorMessage = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WebServiceLogs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_WebServiceLogs_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_WebServiceLogs_WebServices_ServiceId",
                        column: x => x.ServiceId,
                        principalTable: "WebServices",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_WebCloudProviderCredentials_CloudProviderId",
                table: "WebCloudProviderCredentials",
                column: "CloudProviderId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_WebCloudProviderCredentials_LastChangedByUserId",
                table: "WebCloudProviderCredentials",
                column: "LastChangedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_WebCloudProviderNodes_CloudProviderId",
                table: "WebCloudProviderNodes",
                column: "CloudProviderId");

            migrationBuilder.CreateIndex(
                name: "IX_WebCloudProviderNodes_IsActive",
                table: "WebCloudProviderNodes",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_WebCloudProviders_IsActive",
                table: "WebCloudProviders",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_WebCloudProviders_Name",
                table: "WebCloudProviders",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_WebCloudProviders_TypeId",
                table: "WebCloudProviders",
                column: "TypeId");

            migrationBuilder.CreateIndex(
                name: "IX_WebCloudProviderTypes_Key",
                table: "WebCloudProviderTypes",
                column: "Key",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_WebProductItemCloudProviders_CloudProviderId",
                table: "WebProductItemCloudProviders",
                column: "CloudProviderId");

            migrationBuilder.CreateIndex(
                name: "IX_WebProductItemCloudProviders_DefaultNodeId",
                table: "WebProductItemCloudProviders",
                column: "DefaultNodeId");

            migrationBuilder.CreateIndex(
                name: "IX_WebProductItemCloudProviders_ProductItemId_CloudProviderId",
                table: "WebProductItemCloudProviders",
                columns: new[] { "ProductItemId", "CloudProviderId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_WebProvisioningJobs_CreatedByUserId",
                table: "WebProvisioningJobs",
                column: "CreatedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_WebProvisioningJobs_JobType",
                table: "WebProvisioningJobs",
                column: "JobType");

            migrationBuilder.CreateIndex(
                name: "IX_WebProvisioningJobs_ScheduledAt",
                table: "WebProvisioningJobs",
                column: "ScheduledAt");

            migrationBuilder.CreateIndex(
                name: "IX_WebProvisioningJobs_ServiceId",
                table: "WebProvisioningJobs",
                column: "ServiceId");

            migrationBuilder.CreateIndex(
                name: "IX_WebProvisioningJobs_Status",
                table: "WebProvisioningJobs",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_WebServiceCredentials_ServiceId",
                table: "WebServiceCredentials",
                column: "ServiceId");

            migrationBuilder.CreateIndex(
                name: "IX_WebServiceCredentials_ViewedByUserId",
                table: "WebServiceCredentials",
                column: "ViewedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_WebServiceLogs_Action",
                table: "WebServiceLogs",
                column: "Action");

            migrationBuilder.CreateIndex(
                name: "IX_WebServiceLogs_CreatedDate",
                table: "WebServiceLogs",
                column: "CreatedDate");

            migrationBuilder.CreateIndex(
                name: "IX_WebServiceLogs_ServiceId",
                table: "WebServiceLogs",
                column: "ServiceId");

            migrationBuilder.CreateIndex(
                name: "IX_WebServiceLogs_UserId",
                table: "WebServiceLogs",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_WebServices_CloudProviderId",
                table: "WebServices",
                column: "CloudProviderId");

            migrationBuilder.CreateIndex(
                name: "IX_WebServices_CloudProviderNodeId",
                table: "WebServices",
                column: "CloudProviderNodeId");

            migrationBuilder.CreateIndex(
                name: "IX_WebServices_ExpiryDate",
                table: "WebServices",
                column: "ExpiryDate");

            migrationBuilder.CreateIndex(
                name: "IX_WebServices_OrderItemId",
                table: "WebServices",
                column: "OrderItemId");

            migrationBuilder.CreateIndex(
                name: "IX_WebServices_ProductItemId",
                table: "WebServices",
                column: "ProductItemId");

            migrationBuilder.CreateIndex(
                name: "IX_WebServices_ServiceNumber",
                table: "WebServices",
                column: "ServiceNumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_WebServices_StatusId",
                table: "WebServices",
                column: "StatusId");

            migrationBuilder.CreateIndex(
                name: "IX_WebServices_UserId",
                table: "WebServices",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_WebServiceStatuses_Key",
                table: "WebServiceStatuses",
                column: "Key",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "WebCloudProviderCredentials");

            migrationBuilder.DropTable(
                name: "WebProductItemCloudProviders");

            migrationBuilder.DropTable(
                name: "WebProvisioningJobs");

            migrationBuilder.DropTable(
                name: "WebServiceCredentials");

            migrationBuilder.DropTable(
                name: "WebServiceLogs");

            migrationBuilder.DropTable(
                name: "WebServices");

            migrationBuilder.DropTable(
                name: "WebCloudProviderNodes");

            migrationBuilder.DropTable(
                name: "WebServiceStatuses");

            migrationBuilder.DropTable(
                name: "WebCloudProviders");

            migrationBuilder.DropTable(
                name: "WebCloudProviderTypes");
        }
    }
}
