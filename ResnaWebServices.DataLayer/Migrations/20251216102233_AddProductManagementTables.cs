using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ResnaWebServices.RepositoryLayer.Migrations
{
    /// <inheritdoc />
    public partial class AddProductManagementTables : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "WebProductAttributes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    NameEn = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    AttributeType = table.Column<byte>(type: "tinyint", nullable: false),
                    IsRequired = table.Column<bool>(type: "bit", nullable: false),
                    DisplayOrder = table.Column<int>(type: "int", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WebProductAttributes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "WebProducts",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    TitleEn = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Slug = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DescriptionEn = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ImagePath = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    DisplayOrder = table.Column<int>(type: "int", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WebProducts", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "WebProductAttributeOptions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AttributeId = table.Column<int>(type: "int", nullable: false),
                    Value = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    ValueEn = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    DisplayOrder = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WebProductAttributeOptions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_WebProductAttributeOptions_WebProductAttributes_AttributeId",
                        column: x => x.AttributeId,
                        principalTable: "WebProductAttributes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "WebProductAttributeMaps",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    WebProductId = table.Column<int>(type: "int", nullable: false),
                    AttributeId = table.Column<int>(type: "int", nullable: false),
                    IsRequired = table.Column<bool>(type: "bit", nullable: false),
                    DisplayOrder = table.Column<int>(type: "int", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WebProductAttributeMaps", x => x.Id);
                    table.ForeignKey(
                        name: "FK_WebProductAttributeMaps_WebProductAttributes_AttributeId",
                        column: x => x.AttributeId,
                        principalTable: "WebProductAttributes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_WebProductAttributeMaps_WebProducts_WebProductId",
                        column: x => x.WebProductId,
                        principalTable: "WebProducts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "WebProductItems",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    WebProductId = table.Column<int>(type: "int", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    TitleEn = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    Slug = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DescriptionEn = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SKU = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Stock = table.Column<int>(type: "int", nullable: false),
                    Price = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    Currency = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    ImagePath = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    IsFeatured = table.Column<bool>(type: "bit", nullable: false),
                    DisplayOrder = table.Column<int>(type: "int", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WebProductItems", x => x.Id);
                    table.ForeignKey(
                        name: "FK_WebProductItems_WebProducts_WebProductId",
                        column: x => x.WebProductId,
                        principalTable: "WebProducts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "WebProductImages",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProductId = table.Column<int>(type: "int", nullable: true),
                    ProductItemId = table.Column<int>(type: "int", nullable: true),
                    ImagePath = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    ImageTitle = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    IsPrimary = table.Column<bool>(type: "bit", nullable: false),
                    DisplayOrder = table.Column<int>(type: "int", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WebProductImages", x => x.Id);
                    table.ForeignKey(
                        name: "FK_WebProductImages_WebProductItems_ProductItemId",
                        column: x => x.ProductItemId,
                        principalTable: "WebProductItems",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_WebProductImages_WebProducts_ProductId",
                        column: x => x.ProductId,
                        principalTable: "WebProducts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "WebProductItemAttributeValues",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProductItemId = table.Column<int>(type: "int", nullable: false),
                    AttributeId = table.Column<int>(type: "int", nullable: false),
                    OptionId = table.Column<int>(type: "int", nullable: true),
                    CustomValue = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WebProductItemAttributeValues", x => x.Id);
                    table.ForeignKey(
                        name: "FK_WebProductItemAttributeValues_WebProductAttributeOptions_OptionId",
                        column: x => x.OptionId,
                        principalTable: "WebProductAttributeOptions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_WebProductItemAttributeValues_WebProductAttributes_AttributeId",
                        column: x => x.AttributeId,
                        principalTable: "WebProductAttributes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_WebProductItemAttributeValues_WebProductItems_ProductItemId",
                        column: x => x.ProductItemId,
                        principalTable: "WebProductItems",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_WebProductAttributeMaps_AttributeId",
                table: "WebProductAttributeMaps",
                column: "AttributeId");

            migrationBuilder.CreateIndex(
                name: "IX_WebProductAttributeMaps_DisplayOrder",
                table: "WebProductAttributeMaps",
                column: "DisplayOrder");

            migrationBuilder.CreateIndex(
                name: "IX_WebProductAttributeMaps_WebProductId_AttributeId",
                table: "WebProductAttributeMaps",
                columns: new[] { "WebProductId", "AttributeId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_WebProductAttributeOptions_AttributeId",
                table: "WebProductAttributeOptions",
                column: "AttributeId");

            migrationBuilder.CreateIndex(
                name: "IX_WebProductAttributeOptions_DisplayOrder",
                table: "WebProductAttributeOptions",
                column: "DisplayOrder");

            migrationBuilder.CreateIndex(
                name: "IX_WebProductAttributeOptions_IsActive",
                table: "WebProductAttributeOptions",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_WebProductAttributes_DisplayOrder",
                table: "WebProductAttributes",
                column: "DisplayOrder");

            migrationBuilder.CreateIndex(
                name: "IX_WebProductImages_DisplayOrder",
                table: "WebProductImages",
                column: "DisplayOrder");

            migrationBuilder.CreateIndex(
                name: "IX_WebProductImages_IsPrimary",
                table: "WebProductImages",
                column: "IsPrimary");

            migrationBuilder.CreateIndex(
                name: "IX_WebProductImages_ProductId",
                table: "WebProductImages",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_WebProductImages_ProductItemId",
                table: "WebProductImages",
                column: "ProductItemId");

            migrationBuilder.CreateIndex(
                name: "IX_WebProductItemAttributeValues_AttributeId",
                table: "WebProductItemAttributeValues",
                column: "AttributeId");

            migrationBuilder.CreateIndex(
                name: "IX_WebProductItemAttributeValues_OptionId",
                table: "WebProductItemAttributeValues",
                column: "OptionId");

            migrationBuilder.CreateIndex(
                name: "IX_WebProductItemAttributeValues_ProductItemId",
                table: "WebProductItemAttributeValues",
                column: "ProductItemId");

            migrationBuilder.CreateIndex(
                name: "IX_WebProductItems_DisplayOrder",
                table: "WebProductItems",
                column: "DisplayOrder");

            migrationBuilder.CreateIndex(
                name: "IX_WebProductItems_IsActive",
                table: "WebProductItems",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_WebProductItems_IsFeatured",
                table: "WebProductItems",
                column: "IsFeatured");

            migrationBuilder.CreateIndex(
                name: "IX_WebProductItems_SKU",
                table: "WebProductItems",
                column: "SKU");

            migrationBuilder.CreateIndex(
                name: "IX_WebProductItems_Slug",
                table: "WebProductItems",
                column: "Slug",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_WebProductItems_WebProductId",
                table: "WebProductItems",
                column: "WebProductId");

            migrationBuilder.CreateIndex(
                name: "IX_WebProducts_DisplayOrder",
                table: "WebProducts",
                column: "DisplayOrder");

            migrationBuilder.CreateIndex(
                name: "IX_WebProducts_IsActive",
                table: "WebProducts",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_WebProducts_Slug",
                table: "WebProducts",
                column: "Slug",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "WebProductAttributeMaps");

            migrationBuilder.DropTable(
                name: "WebProductImages");

            migrationBuilder.DropTable(
                name: "WebProductItemAttributeValues");

            migrationBuilder.DropTable(
                name: "WebProductAttributeOptions");

            migrationBuilder.DropTable(
                name: "WebProductItems");

            migrationBuilder.DropTable(
                name: "WebProductAttributes");

            migrationBuilder.DropTable(
                name: "WebProducts");
        }
    }
}
