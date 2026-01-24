using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace ResnaWebServices.RepositoryLayer.Migrations
{
    /// <inheritdoc />
    public partial class AddTicketingSystem : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "WebTicketCategories",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    NameEn = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IconClass = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ColorClass = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    DisplayOrder = table.Column<int>(type: "int", nullable: false),
                    ParentId = table.Column<int>(type: "int", nullable: true),
                    DefaultDepartment = table.Column<int>(type: "int", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WebTicketCategories", x => x.Id);
                    table.ForeignKey(
                        name: "FK_WebTicketCategories_WebTicketCategories_ParentId",
                        column: x => x.ParentId,
                        principalTable: "WebTicketCategories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "WebTicketPriorities",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Key = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    DisplayName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    DisplayNameEn = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IconClass = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ColorClass = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    DisplayOrder = table.Column<int>(type: "int", nullable: false),
                    SortValue = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    FirstResponseDueHours = table.Column<int>(type: "int", nullable: true),
                    ResolutionDueHours = table.Column<int>(type: "int", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WebTicketPriorities", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "WebTicketSettings",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Key = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Value = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    DisplayName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ValueType = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Group = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    DisplayOrder = table.Column<int>(type: "int", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WebTicketSettings", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "WebTicketStatuses",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Key = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    DisplayName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    DisplayNameEn = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IconClass = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ColorClass = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    DisplayOrder = table.Column<int>(type: "int", nullable: false),
                    IsFinal = table.Column<bool>(type: "bit", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WebTicketStatuses", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "WebTickets",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TicketNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Subject = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    StatusId = table.Column<int>(type: "int", nullable: false),
                    PriorityId = table.Column<int>(type: "int", nullable: false),
                    CategoryId = table.Column<int>(type: "int", nullable: true),
                    OrderId = table.Column<int>(type: "int", nullable: true),
                    ServiceId = table.Column<int>(type: "int", nullable: true),
                    ProductItemId = table.Column<int>(type: "int", nullable: true),
                    CurrentDepartment = table.Column<int>(type: "int", nullable: false),
                    AssignedToUserId = table.Column<int>(type: "int", nullable: true),
                    LastAssignmentDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastReplyDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastCustomerReplyDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ClosedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ClosedByUserId = table.Column<int>(type: "int", nullable: true),
                    FirstResponseDueDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ResolutionDueDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsFirstResponseSlaBreached = table.Column<bool>(type: "bit", nullable: false),
                    IsResolutionSlaBreached = table.Column<bool>(type: "bit", nullable: false),
                    MessageCount = table.Column<int>(type: "int", nullable: false),
                    AttachmentCount = table.Column<int>(type: "int", nullable: false),
                    HasAttachment = table.Column<bool>(type: "bit", nullable: false),
                    CustomerIp = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    UserAgent = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WebTickets", x => x.Id);
                    table.ForeignKey(
                        name: "FK_WebTickets_Users_AssignedToUserId",
                        column: x => x.AssignedToUserId,
                        principalTable: "Users",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_WebTickets_Users_ClosedByUserId",
                        column: x => x.ClosedByUserId,
                        principalTable: "Users",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_WebTickets_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_WebTickets_WebOrders_OrderId",
                        column: x => x.OrderId,
                        principalTable: "WebOrders",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_WebTickets_WebProductItems_ProductItemId",
                        column: x => x.ProductItemId,
                        principalTable: "WebProductItems",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_WebTickets_WebServices_ServiceId",
                        column: x => x.ServiceId,
                        principalTable: "WebServices",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_WebTickets_WebTicketCategories_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "WebTicketCategories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_WebTickets_WebTicketPriorities_PriorityId",
                        column: x => x.PriorityId,
                        principalTable: "WebTicketPriorities",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_WebTickets_WebTicketStatuses_StatusId",
                        column: x => x.StatusId,
                        principalTable: "WebTicketStatuses",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "WebTicketAssignmentHistories",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TicketId = table.Column<int>(type: "int", nullable: false),
                    FromDepartment = table.Column<int>(type: "int", nullable: false),
                    ToDepartment = table.Column<int>(type: "int", nullable: false),
                    FromUserId = table.Column<int>(type: "int", nullable: true),
                    ToUserId = table.Column<int>(type: "int", nullable: true),
                    AssignedByUserId = table.Column<int>(type: "int", nullable: false),
                    Comments = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ActionType = table.Column<int>(type: "int", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WebTicketAssignmentHistories", x => x.Id);
                    table.ForeignKey(
                        name: "FK_WebTicketAssignmentHistories_Users_AssignedByUserId",
                        column: x => x.AssignedByUserId,
                        principalTable: "Users",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_WebTicketAssignmentHistories_Users_FromUserId",
                        column: x => x.FromUserId,
                        principalTable: "Users",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_WebTicketAssignmentHistories_Users_ToUserId",
                        column: x => x.ToUserId,
                        principalTable: "Users",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_WebTicketAssignmentHistories_WebTickets_TicketId",
                        column: x => x.TicketId,
                        principalTable: "WebTickets",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "WebTicketMessages",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TicketId = table.Column<int>(type: "int", nullable: false),
                    SenderId = table.Column<int>(type: "int", nullable: false),
                    Content = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ContentHtml = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MessageType = table.Column<int>(type: "int", nullable: false),
                    IsStaffReply = table.Column<bool>(type: "bit", nullable: false),
                    IsInternalNote = table.Column<bool>(type: "bit", nullable: false),
                    IsReadByCustomer = table.Column<bool>(type: "bit", nullable: false),
                    ReadByCustomerDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsReadByStaff = table.Column<bool>(type: "bit", nullable: false),
                    ReadByStaffDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    SenderIp = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WebTicketMessages", x => x.Id);
                    table.ForeignKey(
                        name: "FK_WebTicketMessages_Users_SenderId",
                        column: x => x.SenderId,
                        principalTable: "Users",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_WebTicketMessages_WebTickets_TicketId",
                        column: x => x.TicketId,
                        principalTable: "WebTickets",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "WebTicketAttachments",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MessageId = table.Column<int>(type: "int", nullable: false),
                    OriginalFileName = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    StoredFileName = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    FilePath = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    FileExtension = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    ContentType = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    FileSize = table.Column<long>(type: "bigint", nullable: false),
                    UploadedByUserId = table.Column<int>(type: "int", nullable: false),
                    DownloadCount = table.Column<int>(type: "int", nullable: false),
                    LastDownloadDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsImage = table.Column<bool>(type: "bit", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WebTicketAttachments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_WebTicketAttachments_Users_UploadedByUserId",
                        column: x => x.UploadedByUserId,
                        principalTable: "Users",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_WebTicketAttachments_WebTicketMessages_MessageId",
                        column: x => x.MessageId,
                        principalTable: "WebTicketMessages",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "WebTicketCategories",
                columns: new[] { "Id", "ColorClass", "CreatedDate", "DefaultDepartment", "DeletedDate", "Description", "DisplayOrder", "IconClass", "IsActive", "IsDeleted", "ModifiedDate", "Name", "NameEn", "ParentId" },
                values: new object[,]
                {
                    { 1, "primary", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, null, "مشکلات فنی و عملکردی سرویس‌ها", 1, "fa-cogs", true, false, null, "پشتیبانی فنی", "Technical Support", null },
                    { 2, "success", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, null, "سوالات مربوط به پرداخت، فاکتور و حساب کاربری", 2, "fa-credit-card", true, false, null, "مالی و حسابداری", "Billing & Finance", null },
                    { 3, "info", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "سوالات قبل از خرید و مشاوره", 3, "fa-shopping-cart", true, false, null, "فروش", "Sales", null },
                    { 4, "secondary", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "سایر سوالات و درخواست‌ها", 4, "fa-question-circle", true, false, null, "پشتیبانی عمومی", "General Support", null }
                });

            migrationBuilder.InsertData(
                table: "WebTicketPriorities",
                columns: new[] { "Id", "ColorClass", "CreatedDate", "DeletedDate", "Description", "DisplayName", "DisplayNameEn", "DisplayOrder", "FirstResponseDueHours", "IconClass", "IsActive", "IsDeleted", "Key", "ModifiedDate", "ResolutionDueHours", "SortValue" },
                values: new object[,]
                {
                    { 1, "secondary", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "اولویت پایین - زمان پاسخ‌گویی بالا", "پایین", "Low", 4, 48, "fa-arrow-down", true, false, "Low", null, 168, 1 },
                    { 2, "info", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "اولویت معمولی", "عادی", "Normal", 3, 24, "fa-minus", true, false, "Normal", null, 72, 2 },
                    { 3, "warning", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "اولویت بالا - نیاز به رسیدگی سریع", "بالا", "High", 2, 8, "fa-arrow-up", true, false, "High", null, 24, 3 },
                    { 4, "danger", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "اولویت بحرانی - فوری", "بحرانی", "Critical", 1, 2, "fa-exclamation-triangle", true, false, "Critical", null, 8, 4 }
                });

            migrationBuilder.InsertData(
                table: "WebTicketSettings",
                columns: new[] { "Id", "CreatedDate", "DeletedDate", "Description", "DisplayName", "DisplayOrder", "Group", "IsDeleted", "Key", "ModifiedDate", "Value", "ValueType" },
                values: new object[,]
                {
                    { 1, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "حداکثر حجم هر فایل ضمیمه به مگابایت", "حداکثر حجم فایل (مگابایت)", 1, "فایل", false, "Ticket.MaxFileSizeMB", null, "10", "Number" },
                    { 2, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "لیست پسوندهای مجاز برای فایل‌های ضمیمه (با کاما جدا شوند)", "پسوندهای مجاز فایل", 2, "فایل", false, "Ticket.AllowedFileExtensions", null, "jpg,jpeg,png,gif,pdf,doc,docx,xls,xlsx,zip,rar,txt", "Text" },
                    { 3, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "حداکثر تعداد فایل قابل ارسال در هر پیام", "حداکثر تعداد فایل در هر پیام", 3, "فایل", false, "Ticket.MaxFilesPerMessage", null, "5", "Number" },
                    { 4, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "حداکثر تعداد تیکت باز همزمان برای هر کاربر", "حداکثر تیکت باز برای هر کاربر", 4, "عمومی", false, "Ticket.MaxOpenTicketsPerUser", null, "10", "Number" },
                    { 5, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "مسیر نسبی برای ذخیره فایل‌های تیکت", "مسیر ذخیره فایل‌ها", 5, "فایل", false, "Ticket.UploadPath", null, "uploads/tickets", "Text" }
                });

            migrationBuilder.InsertData(
                table: "WebTicketStatuses",
                columns: new[] { "Id", "ColorClass", "CreatedDate", "DeletedDate", "Description", "DisplayName", "DisplayNameEn", "DisplayOrder", "IconClass", "IsActive", "IsDeleted", "IsFinal", "Key", "ModifiedDate" },
                values: new object[,]
                {
                    { 1, "primary", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "تیکت جدید ایجاد شده", "باز", "Open", 1, "fa-folder-open", true, false, false, "Open", null },
                    { 2, "info", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "تیکت در دست بررسی پشتیبانی است", "در حال بررسی", "In Progress", 2, "fa-spinner", true, false, false, "InProgress", null },
                    { 3, "warning", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "منتظر پاسخ یا اقدام از طرف مشتری", "منتظر پاسخ مشتری", "Waiting for Customer", 3, "fa-user-clock", true, false, false, "WaitingForCustomer", null },
                    { 4, "secondary", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "نیاز به هماهنگی یا بررسی داخلی", "منتظر بررسی داخلی", "Waiting for Internal", 4, "fa-users-cog", true, false, false, "WaitingForInternal", null },
                    { 5, "success", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "مشکل برطرف شده اما هنوز بسته نشده", "حل شده", "Resolved", 5, "fa-check", true, false, false, "Resolved", null },
                    { 6, "dark", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "تیکت بسته شده است", "بسته شده", "Closed", 6, "fa-check-circle", true, false, true, "Closed", null },
                    { 7, "warning", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "تیکت بسته مجدداً باز شده", "بازگشایی شده", "Reopened", 7, "fa-redo", true, false, false, "Reopened", null }
                });

            migrationBuilder.CreateIndex(
                name: "IX_WebTicketAssignmentHistories_AssignedByUserId",
                table: "WebTicketAssignmentHistories",
                column: "AssignedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_WebTicketAssignmentHistories_CreatedDate",
                table: "WebTicketAssignmentHistories",
                column: "CreatedDate");

            migrationBuilder.CreateIndex(
                name: "IX_WebTicketAssignmentHistories_FromUserId",
                table: "WebTicketAssignmentHistories",
                column: "FromUserId");

            migrationBuilder.CreateIndex(
                name: "IX_WebTicketAssignmentHistories_TicketId",
                table: "WebTicketAssignmentHistories",
                column: "TicketId");

            migrationBuilder.CreateIndex(
                name: "IX_WebTicketAssignmentHistories_ToUserId",
                table: "WebTicketAssignmentHistories",
                column: "ToUserId");

            migrationBuilder.CreateIndex(
                name: "IX_WebTicketAttachments_MessageId",
                table: "WebTicketAttachments",
                column: "MessageId");

            migrationBuilder.CreateIndex(
                name: "IX_WebTicketAttachments_UploadedByUserId",
                table: "WebTicketAttachments",
                column: "UploadedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_WebTicketCategories_DisplayOrder",
                table: "WebTicketCategories",
                column: "DisplayOrder");

            migrationBuilder.CreateIndex(
                name: "IX_WebTicketCategories_ParentId",
                table: "WebTicketCategories",
                column: "ParentId");

            migrationBuilder.CreateIndex(
                name: "IX_WebTicketMessages_CreatedDate",
                table: "WebTicketMessages",
                column: "CreatedDate");

            migrationBuilder.CreateIndex(
                name: "IX_WebTicketMessages_IsInternalNote",
                table: "WebTicketMessages",
                column: "IsInternalNote");

            migrationBuilder.CreateIndex(
                name: "IX_WebTicketMessages_MessageType",
                table: "WebTicketMessages",
                column: "MessageType");

            migrationBuilder.CreateIndex(
                name: "IX_WebTicketMessages_SenderId",
                table: "WebTicketMessages",
                column: "SenderId");

            migrationBuilder.CreateIndex(
                name: "IX_WebTicketMessages_TicketId",
                table: "WebTicketMessages",
                column: "TicketId");

            migrationBuilder.CreateIndex(
                name: "IX_WebTicketPriorities_DisplayOrder",
                table: "WebTicketPriorities",
                column: "DisplayOrder");

            migrationBuilder.CreateIndex(
                name: "IX_WebTicketPriorities_Key",
                table: "WebTicketPriorities",
                column: "Key",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_WebTicketPriorities_SortValue",
                table: "WebTicketPriorities",
                column: "SortValue");

            migrationBuilder.CreateIndex(
                name: "IX_WebTickets_AssignedToUserId",
                table: "WebTickets",
                column: "AssignedToUserId");

            migrationBuilder.CreateIndex(
                name: "IX_WebTickets_CategoryId",
                table: "WebTickets",
                column: "CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_WebTickets_ClosedByUserId",
                table: "WebTickets",
                column: "ClosedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_WebTickets_CreatedDate",
                table: "WebTickets",
                column: "CreatedDate");

            migrationBuilder.CreateIndex(
                name: "IX_WebTickets_CurrentDepartment",
                table: "WebTickets",
                column: "CurrentDepartment");

            migrationBuilder.CreateIndex(
                name: "IX_WebTickets_OrderId",
                table: "WebTickets",
                column: "OrderId");

            migrationBuilder.CreateIndex(
                name: "IX_WebTickets_PriorityId",
                table: "WebTickets",
                column: "PriorityId");

            migrationBuilder.CreateIndex(
                name: "IX_WebTickets_ProductItemId",
                table: "WebTickets",
                column: "ProductItemId");

            migrationBuilder.CreateIndex(
                name: "IX_WebTickets_ServiceId",
                table: "WebTickets",
                column: "ServiceId");

            migrationBuilder.CreateIndex(
                name: "IX_WebTickets_StatusId",
                table: "WebTickets",
                column: "StatusId");

            migrationBuilder.CreateIndex(
                name: "IX_WebTickets_TicketNumber",
                table: "WebTickets",
                column: "TicketNumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_WebTickets_UserId",
                table: "WebTickets",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_WebTicketSettings_Key",
                table: "WebTicketSettings",
                column: "Key",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_WebTicketStatuses_DisplayOrder",
                table: "WebTicketStatuses",
                column: "DisplayOrder");

            migrationBuilder.CreateIndex(
                name: "IX_WebTicketStatuses_Key",
                table: "WebTicketStatuses",
                column: "Key",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "WebTicketAssignmentHistories");

            migrationBuilder.DropTable(
                name: "WebTicketAttachments");

            migrationBuilder.DropTable(
                name: "WebTicketSettings");

            migrationBuilder.DropTable(
                name: "WebTicketMessages");

            migrationBuilder.DropTable(
                name: "WebTickets");

            migrationBuilder.DropTable(
                name: "WebTicketCategories");

            migrationBuilder.DropTable(
                name: "WebTicketPriorities");

            migrationBuilder.DropTable(
                name: "WebTicketStatuses");
        }
    }
}
