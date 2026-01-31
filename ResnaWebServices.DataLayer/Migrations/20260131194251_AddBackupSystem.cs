using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ResnaWebServices.RepositoryLayer.Migrations
{
    /// <inheritdoc />
    public partial class AddBackupSystem : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "WebBackupFolders",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    FolderPath = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    DisplayOrder = table.Column<int>(type: "int", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WebBackupFolders", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "WebBackupSchedules",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    BackupType = table.Column<int>(type: "int", nullable: false),
                    IntervalValue = table.Column<int>(type: "int", nullable: false),
                    IntervalUnit = table.Column<int>(type: "int", nullable: false),
                    CompressionLevel = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    LastRunTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    NextRunTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    EnableTransfer = table.Column<bool>(type: "bit", nullable: false),
                    TransferType = table.Column<int>(type: "int", nullable: false),
                    TransferHost = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    TransferPort = table.Column<int>(type: "int", nullable: true),
                    TransferUsername = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    TransferPassword = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    TransferRemotePath = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    DisplayOrder = table.Column<int>(type: "int", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WebBackupSchedules", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "WebBackupSettings",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BackupStoragePath = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    MaxBackupRetentionCount = table.Column<int>(type: "int", nullable: false),
                    MaxPartSizeMB = table.Column<int>(type: "int", nullable: false),
                    DefaultZipPassword = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    IsBackupLockEnabled = table.Column<bool>(type: "bit", nullable: false),
                    IsBackupRunning = table.Column<bool>(type: "bit", nullable: false),
                    CurrentRunningBackupId = table.Column<int>(type: "int", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WebBackupSettings", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "WebBackupHistories",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ScheduleId = table.Column<int>(type: "int", nullable: true),
                    BackupType = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    StartTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EndTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DurationSeconds = table.Column<long>(type: "bigint", nullable: true),
                    FileName = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    FilePath = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    FileSizeBytes = table.Column<long>(type: "bigint", nullable: true),
                    PartCount = table.Column<int>(type: "int", nullable: false),
                    UserDescription = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    ErrorMessage = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    ProgressPercent = table.Column<int>(type: "int", nullable: false),
                    CurrentStatusMessage = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    CreatedByUserId = table.Column<int>(type: "int", nullable: true),
                    IsTransferred = table.Column<bool>(type: "bit", nullable: false),
                    TransferTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    TransferErrorMessage = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    CompressionLevel = table.Column<int>(type: "int", nullable: false),
                    IsValidated = table.Column<bool>(type: "bit", nullable: false),
                    ValidationResult = table.Column<bool>(type: "bit", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WebBackupHistories", x => x.Id);
                    table.ForeignKey(
                        name: "FK_WebBackupHistories_Users_CreatedByUserId",
                        column: x => x.CreatedByUserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_WebBackupHistories_WebBackupSchedules_ScheduleId",
                        column: x => x.ScheduleId,
                        principalTable: "WebBackupSchedules",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateIndex(
                name: "IX_WebBackupFolders_DisplayOrder",
                table: "WebBackupFolders",
                column: "DisplayOrder");

            migrationBuilder.CreateIndex(
                name: "IX_WebBackupFolders_IsActive",
                table: "WebBackupFolders",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_WebBackupHistories_BackupType",
                table: "WebBackupHistories",
                column: "BackupType");

            migrationBuilder.CreateIndex(
                name: "IX_WebBackupHistories_CreatedByUserId",
                table: "WebBackupHistories",
                column: "CreatedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_WebBackupHistories_CreatedDate",
                table: "WebBackupHistories",
                column: "CreatedDate");

            migrationBuilder.CreateIndex(
                name: "IX_WebBackupHistories_ScheduleId",
                table: "WebBackupHistories",
                column: "ScheduleId");

            migrationBuilder.CreateIndex(
                name: "IX_WebBackupHistories_StartTime",
                table: "WebBackupHistories",
                column: "StartTime");

            migrationBuilder.CreateIndex(
                name: "IX_WebBackupHistories_Status",
                table: "WebBackupHistories",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_WebBackupSchedules_DisplayOrder",
                table: "WebBackupSchedules",
                column: "DisplayOrder");

            migrationBuilder.CreateIndex(
                name: "IX_WebBackupSchedules_IsActive",
                table: "WebBackupSchedules",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_WebBackupSchedules_NextRunTime",
                table: "WebBackupSchedules",
                column: "NextRunTime");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "WebBackupFolders");

            migrationBuilder.DropTable(
                name: "WebBackupHistories");

            migrationBuilder.DropTable(
                name: "WebBackupSettings");

            migrationBuilder.DropTable(
                name: "WebBackupSchedules");
        }
    }
}
