using Microsoft.EntityFrameworkCore;
using ResnaWebServices.CommonLayer;
using ResnaWebServices.CommonLayer.Enums;
using ResnaWebServices.DataLayer.Entities;
using ResnaWebServices.DataLayer.Context;
using ResnaWebServices.CommonLayer.PublicClasses;

namespace ResnaWebServices.WebSite.Data;

/// <summary>
/// کلاس مقداردهی اولیه دیتابیس
/// </summary>
public static class DbInitializer
{
    /// <summary>
    /// مقداردهی اولیه دیتابیس و ساخت کاربر Admin
    /// </summary>
    public static async Task InitializeAsync(IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        // اطمینان از اجرای Migration ها
        await context.Database.MigrateAsync();

        // بررسی وجود کاربر Admin
        var adminUser = await context.Users
            .FirstOrDefaultAsync(u => u.Username == "admin");

        if (adminUser == null)
        {
            // ساخت کاربر Admin پیش‌فرض
            var newAdmin = new User
            {
                Username = "admin",
                Email = "admin@resna.com",
                PasswordHash = "admin123".ToSHA256(), // SHA256 Hash
                FirstName = "Admin",
                LastName = "User",
                Status = UserStatus.Active,
                CreatedDate = DateTime.Now,
                IsDeleted = false
            };

            await context.Users.AddAsync(newAdmin);
            await context.SaveChangesAsync();

            // دریافت شناسه کاربر ساخته شده
            var userId = newAdmin.Id;

            // پیدا کردن نقش SuperAdmin
            var superAdminRole = await context.Roles
                .FirstOrDefaultAsync(r => r.Name == "SuperAdmin");

            if (superAdminRole != null)
            {
                // تخصیص نقش SuperAdmin به کاربر
                var userRole = new UserRole
                {
                    UserId = userId,
                    RoleId = superAdminRole.Id,
                    CreatedDate = DateTime.Now,
                    IsDeleted = false
                };

                await context.UserRoles.AddAsync(userRole);
                await context.SaveChangesAsync();

                Console.WriteLine("✅ کاربر Admin با موفقیت ساخته شد!");
                Console.WriteLine("👤 نام کاربری: admin");
                Console.WriteLine("🔑 رمز عبور: admin123");
            }
        }
        else
        {
            Console.WriteLine("ℹ️ کاربر Admin از قبل وجود دارد");
        }
    }
}
