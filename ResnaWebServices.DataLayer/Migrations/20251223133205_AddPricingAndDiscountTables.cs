using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace ResnaWebServices.RepositoryLayer.Migrations
{
    /// <inheritdoc />
    public partial class AddPricingAndDiscountTables : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "CategoryId",
                table: "WebProducts",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "BasePrice",
                table: "WebProductItems",
                type: "decimal(18,2)",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "TierDiscountAmount",
                table: "WebProductItems",
                type: "decimal(18,2)",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "TierDiscountPercent",
                table: "WebProductItems",
                type: "decimal(5,2)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "NumericValue",
                table: "WebProductAttributeOptions",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "WebDiscountScopeTypes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    NameEn = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Key = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WebDiscountScopeTypes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "WebDiscountTypes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    NameEn = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Key = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WebDiscountTypes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "WebPricingTierTypes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    NameEn = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Key = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WebPricingTierTypes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "WebProductCategories",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    NameEn = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Slug = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    ParentId = table.Column<int>(type: "int", nullable: true),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DescriptionEn = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ImagePath = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    DisplayOrder = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WebProductCategories", x => x.Id);
                    table.ForeignKey(
                        name: "FK_WebProductCategories_WebProductCategories_ParentId",
                        column: x => x.ParentId,
                        principalTable: "WebProductCategories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "WebDiscounts",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    NameEn = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Code = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    DiscountTypeId = table.Column<int>(type: "int", nullable: false),
                    DiscountValue = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    MinPurchaseAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    MaxDiscountAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    StartDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    EndDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    MaxUsageCount = table.Column<int>(type: "int", nullable: true),
                    UsageCount = table.Column<int>(type: "int", nullable: false),
                    MaxUsagePerUser = table.Column<int>(type: "int", nullable: true),
                    IsFirstPurchaseOnly = table.Column<bool>(type: "bit", nullable: false),
                    Priority = table.Column<int>(type: "int", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WebDiscounts", x => x.Id);
                    table.ForeignKey(
                        name: "FK_WebDiscounts_WebDiscountTypes_DiscountTypeId",
                        column: x => x.DiscountTypeId,
                        principalTable: "WebDiscountTypes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "WebPricingTiers",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    NameEn = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    WebProductId = table.Column<int>(type: "int", nullable: true),
                    CategoryId = table.Column<int>(type: "int", nullable: true),
                    TierTypeId = table.Column<int>(type: "int", nullable: false),
                    DiscountTypeId = table.Column<int>(type: "int", nullable: false),
                    MinValue = table.Column<int>(type: "int", nullable: false),
                    MaxValue = table.Column<int>(type: "int", nullable: true),
                    DiscountValue = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Priority = table.Column<int>(type: "int", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WebPricingTiers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_WebPricingTiers_WebDiscountTypes_DiscountTypeId",
                        column: x => x.DiscountTypeId,
                        principalTable: "WebDiscountTypes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_WebPricingTiers_WebPricingTierTypes_TierTypeId",
                        column: x => x.TierTypeId,
                        principalTable: "WebPricingTierTypes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_WebPricingTiers_WebProductCategories_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "WebProductCategories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_WebPricingTiers_WebProducts_WebProductId",
                        column: x => x.WebProductId,
                        principalTable: "WebProducts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "WebDiscountScopes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DiscountId = table.Column<int>(type: "int", nullable: false),
                    ScopeTypeId = table.Column<int>(type: "int", nullable: false),
                    EntityId = table.Column<int>(type: "int", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WebDiscountScopes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_WebDiscountScopes_WebDiscountScopeTypes_ScopeTypeId",
                        column: x => x.ScopeTypeId,
                        principalTable: "WebDiscountScopeTypes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_WebDiscountScopes_WebDiscounts_DiscountId",
                        column: x => x.DiscountId,
                        principalTable: "WebDiscounts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "WebDiscountScopeTypes",
                columns: new[] { "Id", "CreatedDate", "DeletedDate", "Description", "IsActive", "IsDeleted", "Key", "ModifiedDate", "Name", "NameEn" },
                values: new object[,]
                {
                    { 1, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "تخفیف برای تمام محصولات اعمال می‌شود", true, false, "AllProducts", null, "همه محصولات", "All Products" },
                    { 2, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "تخفیف برای محصولات یک دسته‌بندی خاص", true, false, "Category", null, "دسته‌بندی", "Category" },
                    { 3, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "تخفیف برای یک محصول پایه خاص", true, false, "Product", null, "محصول پایه", "Product" },
                    { 4, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "تخفیف برای یک آیتم محصول خاص", true, false, "ProductItem", null, "آیتم محصول", "Product Item" }
                });

            migrationBuilder.InsertData(
                table: "WebDiscountTypes",
                columns: new[] { "Id", "CreatedDate", "DeletedDate", "Description", "IsActive", "IsDeleted", "Key", "ModifiedDate", "Name", "NameEn" },
                values: new object[,]
                {
                    { 1, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "تخفیف به صورت درصد از قیمت", true, false, "Percentage", null, "درصدی", "Percentage" },
                    { 2, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "تخفیف به صورت مبلغ ثابت", true, false, "FixedAmount", null, "مبلغی", "Fixed Amount" }
                });

            migrationBuilder.InsertData(
                table: "WebPricingTierTypes",
                columns: new[] { "Id", "CreatedDate", "DeletedDate", "Description", "IsActive", "IsDeleted", "Key", "ModifiedDate", "Name", "NameEn" },
                values: new object[,]
                {
                    { 1, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "تخفیف بر اساس مدت زمان خرید (ماهانه)", true, false, "Duration", null, "مدت زمان", "Duration" },
                    { 2, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "تخفیف بر اساس تعداد خرید", true, false, "Quantity", null, "تعداد", "Quantity" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_WebProducts_CategoryId",
                table: "WebProducts",
                column: "CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_WebDiscounts_Code",
                table: "WebDiscounts",
                column: "Code",
                unique: true,
                filter: "[Code] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_WebDiscounts_DiscountTypeId",
                table: "WebDiscounts",
                column: "DiscountTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_WebDiscounts_EndDate",
                table: "WebDiscounts",
                column: "EndDate");

            migrationBuilder.CreateIndex(
                name: "IX_WebDiscounts_IsActive",
                table: "WebDiscounts",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_WebDiscounts_Priority",
                table: "WebDiscounts",
                column: "Priority");

            migrationBuilder.CreateIndex(
                name: "IX_WebDiscounts_StartDate",
                table: "WebDiscounts",
                column: "StartDate");

            migrationBuilder.CreateIndex(
                name: "IX_WebDiscountScopes_DiscountId",
                table: "WebDiscountScopes",
                column: "DiscountId");

            migrationBuilder.CreateIndex(
                name: "IX_WebDiscountScopes_EntityId",
                table: "WebDiscountScopes",
                column: "EntityId");

            migrationBuilder.CreateIndex(
                name: "IX_WebDiscountScopes_ScopeTypeId",
                table: "WebDiscountScopes",
                column: "ScopeTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_WebDiscountScopeTypes_Key",
                table: "WebDiscountScopeTypes",
                column: "Key",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_WebDiscountTypes_Key",
                table: "WebDiscountTypes",
                column: "Key",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_WebPricingTiers_CategoryId",
                table: "WebPricingTiers",
                column: "CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_WebPricingTiers_DiscountTypeId",
                table: "WebPricingTiers",
                column: "DiscountTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_WebPricingTiers_IsActive",
                table: "WebPricingTiers",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_WebPricingTiers_Priority",
                table: "WebPricingTiers",
                column: "Priority");

            migrationBuilder.CreateIndex(
                name: "IX_WebPricingTiers_TierTypeId",
                table: "WebPricingTiers",
                column: "TierTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_WebPricingTiers_WebProductId",
                table: "WebPricingTiers",
                column: "WebProductId");

            migrationBuilder.CreateIndex(
                name: "IX_WebPricingTierTypes_Key",
                table: "WebPricingTierTypes",
                column: "Key",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_WebProductCategories_DisplayOrder",
                table: "WebProductCategories",
                column: "DisplayOrder");

            migrationBuilder.CreateIndex(
                name: "IX_WebProductCategories_IsActive",
                table: "WebProductCategories",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_WebProductCategories_ParentId",
                table: "WebProductCategories",
                column: "ParentId");

            migrationBuilder.CreateIndex(
                name: "IX_WebProductCategories_Slug",
                table: "WebProductCategories",
                column: "Slug",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_WebProducts_WebProductCategories_CategoryId",
                table: "WebProducts",
                column: "CategoryId",
                principalTable: "WebProductCategories",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_WebProducts_WebProductCategories_CategoryId",
                table: "WebProducts");

            migrationBuilder.DropTable(
                name: "WebDiscountScopes");

            migrationBuilder.DropTable(
                name: "WebPricingTiers");

            migrationBuilder.DropTable(
                name: "WebDiscountScopeTypes");

            migrationBuilder.DropTable(
                name: "WebDiscounts");

            migrationBuilder.DropTable(
                name: "WebPricingTierTypes");

            migrationBuilder.DropTable(
                name: "WebProductCategories");

            migrationBuilder.DropTable(
                name: "WebDiscountTypes");

            migrationBuilder.DropIndex(
                name: "IX_WebProducts_CategoryId",
                table: "WebProducts");

            migrationBuilder.DropColumn(
                name: "CategoryId",
                table: "WebProducts");

            migrationBuilder.DropColumn(
                name: "BasePrice",
                table: "WebProductItems");

            migrationBuilder.DropColumn(
                name: "TierDiscountAmount",
                table: "WebProductItems");

            migrationBuilder.DropColumn(
                name: "TierDiscountPercent",
                table: "WebProductItems");

            migrationBuilder.DropColumn(
                name: "NumericValue",
                table: "WebProductAttributeOptions");
        }
    }
}
