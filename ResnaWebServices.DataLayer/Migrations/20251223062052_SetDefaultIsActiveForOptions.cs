using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ResnaWebServices.RepositoryLayer.Migrations
{
    /// <inheritdoc />
    public partial class SetDefaultIsActiveForOptions : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // فعال کردن تمام گزینه‌های غیرفعال موجود
            migrationBuilder.Sql(@"
                UPDATE WebProductAttributeOptions 
                SET IsActive = 1 
                WHERE IsActive = 0 AND IsDeleted = 0
            ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // در صورت rollback هیچ کاری انجام نمی‌دهیم
            // چون نمی‌خواهیم گزینه‌ها دوباره غیرفعال شوند
        }
    }
}
