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

        // مقداردهی اولیه وضعیت‌های سفارش
        await SeedOrderStatusesAsync(context);

        // مقداردهی اولیه وضعیت‌های پرداخت
        await SeedPaymentStatusesAsync(context);

        // مقداردهی اولیه درگاه‌های پرداخت
        await SeedPaymentGatewaysAsync(context);

        // مقداردهی اولیه وضعیت‌های سرویس
        await SeedServiceStatusesAsync(context);

        // مقداردهی اولیه انواع Cloud Provider
        await SeedCloudProviderTypesAsync(context);

        // مقداردهی اولیه نقش‌های تأیید سفارش
        await SeedApprovalRolesAsync(context);
    }

    /// <summary>
    /// مقداردهی نقش‌های تأیید سفارش
    /// </summary>
    private static async Task SeedApprovalRolesAsync(ApplicationDbContext context)
    {
        var approvalRoles = new List<(string Name, string DisplayName, string Description)>
        {
            ("Accountant", "حسابدار", "دسترسی به تأیید حسابداری سفارشات"),
            ("DocumentReviewer", "بررسی‌کننده مدارک", "دسترسی به بررسی مدارک مشتریان"),
            ("TechnicalManager", "مدیر فنی", "دسترسی به تأیید فنی و تخصیص منابع"),
            ("DeliveryManager", "مدیر تحویل", "دسترسی به مدیریت تحویل سرویس به مشتری"),
            ("Supervisor", "ناظر", "دسترسی به تأیید نهایی سفارشات")
        };

        foreach (var (name, displayName, description) in approvalRoles)
        {
            var existingRole = await context.Roles.FirstOrDefaultAsync(r => r.Name == name);
            if (existingRole == null)
            {
                var role = new Role
                {
                    Name = name,
                    DisplayName = displayName,
                    Description = description,
                    IsSystemRole = false,
                    CreatedDate = DateTime.Now
                };
                await context.Roles.AddAsync(role);
                Console.WriteLine($"✅ نقش {displayName} ساخته شد");
            }
        }

        await context.SaveChangesAsync();
    }

    /// <summary>
    /// مقداردهی وضعیت‌های سفارش
    /// </summary>
    private static async Task SeedOrderStatusesAsync(ApplicationDbContext context)
    {
        if (await context.WebOrderStatuses.AnyAsync())
            return;

        var statuses = new List<WebOrderStatus>
        {
            new()
            {
                Name = "Pending",
                Key = "Pending",
                DisplayName = "در انتظار پرداخت",
                Description = "سفارش ثبت شده و در انتظار پرداخت است",
                ColorClass = "warning",
                IconClass = "fa-clock",
                DisplayOrder = 1,
                IsActive = true
            },
            new()
            {
                Name = "Paid",
                Key = "Paid",
                DisplayName = "پرداخت شده",
                Description = "پرداخت انجام شده و در انتظار تأیید",
                ColorClass = "info",
                IconClass = "fa-credit-card",
                DisplayOrder = 2,
                IsActive = true
            },
            new()
            {
                Name = "Confirmed",
                Key = "Confirmed",
                DisplayName = "تأیید شده",
                Description = "سفارش توسط مدیر تأیید شده",
                ColorClass = "primary",
                IconClass = "fa-check-circle",
                DisplayOrder = 3,
                IsActive = true
            },
            new()
            {
                Name = "Active",
                Key = "Active",
                DisplayName = "فعال",
                Description = "سرویس فعال شده",
                ColorClass = "success",
                IconClass = "fa-play-circle",
                DisplayOrder = 4,
                IsActive = true
            },
            new()
            {
                Name = "Expired",
                Key = "Expired",
                DisplayName = "منقضی شده",
                Description = "سرویس منقضی شده",
                ColorClass = "secondary",
                IconClass = "fa-hourglass-end",
                DisplayOrder = 5,
                IsActive = true
            },
            new()
            {
                Name = "Cancelled",
                Key = "Cancelled",
                DisplayName = "لغو شده",
                Description = "سفارش لغو شده",
                ColorClass = "danger",
                IconClass = "fa-times-circle",
                DisplayOrder = 6,
                IsActive = true
            },
            new()
            {
                Name = "Suspended",
                Key = "Suspended",
                DisplayName = "تعلیق شده",
                Description = "سفارش و سرویس‌ها توسط ادمین غیرفعال شده",
                ColorClass = "warning",
                IconClass = "fa-pause-circle",
                DisplayOrder = 7,
                IsActive = true
            }
        };

        await context.WebOrderStatuses.AddRangeAsync(statuses);
        await context.SaveChangesAsync();
        Console.WriteLine("✅ وضعیت‌های سفارش مقداردهی شد");
    }

    /// <summary>
    /// مقداردهی وضعیت‌های پرداخت
    /// </summary>
    private static async Task SeedPaymentStatusesAsync(ApplicationDbContext context)
    {
        if (await context.WebPaymentStatuses.AnyAsync())
            return;

        var statuses = new List<WebPaymentStatus>
        {
            new()
            {
                Name = "Pending",
                Key = "Pending",
                DisplayName = "در انتظار",
                Description = "در انتظار پرداخت توسط کاربر",
                ColorClass = "warning",
                IconClass = "fa-clock",
                DisplayOrder = 1,
                IsActive = true
            },
            new()
            {
                Name = "Success",
                Key = "Success",
                DisplayName = "موفق",
                Description = "پرداخت با موفقیت انجام شد",
                ColorClass = "success",
                IconClass = "fa-check-circle",
                DisplayOrder = 2,
                IsActive = true
            },
            new()
            {
                Name = "Failed",
                Key = "Failed",
                DisplayName = "ناموفق",
                Description = "پرداخت ناموفق بود",
                ColorClass = "danger",
                IconClass = "fa-times-circle",
                DisplayOrder = 3,
                IsActive = true
            },
            new()
            {
                Name = "Cancelled",
                Key = "Cancelled",
                DisplayName = "لغو شده",
                Description = "پرداخت توسط کاربر لغو شد",
                ColorClass = "secondary",
                IconClass = "fa-ban",
                DisplayOrder = 4,
                IsActive = true
            },
            new()
            {
                Name = "Refunded",
                Key = "Refunded",
                DisplayName = "مسترد شده",
                Description = "مبلغ به کاربر بازگردانده شد",
                ColorClass = "info",
                IconClass = "fa-undo",
                DisplayOrder = 5,
                IsActive = true
            }
        };

        await context.WebPaymentStatuses.AddRangeAsync(statuses);
        await context.SaveChangesAsync();
        Console.WriteLine("✅ وضعیت‌های پرداخت مقداردهی شد");
    }

    /// <summary>
    /// مقداردهی درگاه‌های پرداخت
    /// </summary>
    private static async Task SeedPaymentGatewaysAsync(ApplicationDbContext context)
    {
        if (await context.WebPaymentGateways.AnyAsync())
            return;

        var gateways = new List<WebPaymentGateway>
        {
            new()
            {
                Name = "ZarinPal",
                Key = "ZarinPal",
                DisplayName = "زرین‌پال",
                Description = "درگاه پرداخت زرین‌پال",
                ApiUrl = "https://api.zarinpal.com/pg/v4/payment/request.json",
                LogoPath = "/images/gateways/zarinpal.png",
                IsActive = true,
                IsDefault = true,
                IsTestMode = true,
                DisplayOrder = 1
            },
            new()
            {
                Name = "IdPay",
                Key = "IdPay",
                DisplayName = "آیدی‌پی",
                Description = "درگاه پرداخت آیدی‌پی",
                ApiUrl = "https://api.idpay.ir/v1.1/payment",
                LogoPath = "/images/gateways/idpay.png",
                IsActive = false,
                IsDefault = false,
                IsTestMode = true,
                DisplayOrder = 2
            },
            new()
            {
                Name = "Mellat",
                Key = "Mellat",
                DisplayName = "به‌پرداخت ملت",
                Description = "درگاه پرداخت بانک ملت",
                ApiUrl = "https://bpm.shaparak.ir/pgwchannel/services/pgw",
                LogoPath = "/images/gateways/mellat.png",
                IsActive = false,
                IsDefault = false,
                IsTestMode = true,
                DisplayOrder = 3
            },
            new()
            {
                Name = "Test",
                Key = "Test",
                DisplayName = "درگاه تست",
                Description = "درگاه تست برای توسعه (همیشه موفق)",
                IsActive = true,
                IsDefault = false,
                IsTestMode = true,
                DisplayOrder = 99
            }
        };

        await context.WebPaymentGateways.AddRangeAsync(gateways);
        await context.SaveChangesAsync();
        Console.WriteLine("✅ درگاه‌های پرداخت مقداردهی شد");
    }

    /// <summary>
    /// مقداردهی وضعیت‌های سرویس
    /// </summary>
    private static async Task SeedServiceStatusesAsync(ApplicationDbContext context)
    {
        if (await context.WebServiceStatuses.AnyAsync())
            return;

        var statuses = new List<WebServiceStatus>
        {
            new()
            {
                Name = "در انتظار انتخاب سرور",
                Key = ServiceStatusKeys.PendingProvider,
                Description = "سرویس پرداخت شده و منتظر انتخاب سرور توسط ادمین است",
                ColorClass = "info",
                IconClass = "fa-hourglass-half",
                DisplayOrder = 1,
                IsActive = true
            },
            new()
            {
                Name = "در صف",
                Key = ServiceStatusKeys.Queued,
                Description = "سرور انتخاب شده و سرویس در صف ساخت است",
                ColorClass = "secondary",
                IconClass = "fa-list",
                DisplayOrder = 2,
                IsActive = true
            },
            new()
            {
                Name = "در حال ساخت",
                Key = ServiceStatusKeys.Provisioning,
                Description = "سرویس در حال ساخت روی سرور است",
                ColorClass = "primary",
                IconClass = "fa-cog fa-spin",
                DisplayOrder = 3,
                IsActive = true
            },
            new()
            {
                Name = "فعال",
                Key = ServiceStatusKeys.Active,
                Description = "سرویس فعال و در حال استفاده است",
                ColorClass = "success",
                IconClass = "fa-check-circle",
                DisplayOrder = 4,
                IsActive = true
            },
            new()
            {
                Name = "تعلیق شده",
                Key = ServiceStatusKeys.Suspended,
                Description = "سرویس به دلیل عدم پرداخت یا تخلف تعلیق شده است",
                ColorClass = "warning",
                IconClass = "fa-pause-circle",
                DisplayOrder = 5,
                IsActive = true
            },
            new()
            {
                Name = "منقضی شده",
                Key = ServiceStatusKeys.Expired,
                Description = "سرویس منقضی شده و نیاز به تمدید دارد",
                ColorClass = "danger",
                IconClass = "fa-calendar-times",
                DisplayOrder = 6,
                IsActive = true
            },
            new()
            {
                Name = "حذف شده",
                Key = ServiceStatusKeys.Terminated,
                Description = "سرویس حذف شده و قابل بازیابی نیست",
                ColorClass = "dark",
                IconClass = "fa-trash",
                DisplayOrder = 7,
                IsActive = true
            },
            new()
            {
                Name = "خطا در ساخت",
                Key = ServiceStatusKeys.Failed,
                Description = "ساخت سرویس با خطا مواجه شده است",
                ColorClass = "danger",
                IconClass = "fa-exclamation-triangle",
                DisplayOrder = 8,
                IsActive = true
            },
            new()
            {
                Name = "بدون ظرفیت",
                Key = ServiceStatusKeys.NoCapacity,
                Description = "سرور مناسبی با ظرفیت خالی یافت نشد",
                ColorClass = "warning",
                IconClass = "fa-server",
                DisplayOrder = 9,
                IsActive = true
            }
        };

        await context.WebServiceStatuses.AddRangeAsync(statuses);
        await context.SaveChangesAsync();
        Console.WriteLine("✅ وضعیت‌های سرویس مقداردهی شد");
    }

    /// <summary>
    /// مقداردهی انواع Cloud Provider
    /// </summary>
    private static async Task SeedCloudProviderTypesAsync(ApplicationDbContext context)
    {
        if (await context.WebCloudProviderTypes.AnyAsync())
            return;

        var types = new List<WebCloudProviderType>
        {
            new()
            {
                Key = "DirectAdmin",
                Name = "دایرکت ادمین",
                NameEn = "DirectAdmin",
                Description = "سرور با کنترل پنل DirectAdmin",
                IconClass = "fa-server",
                IsActive = true,
                DisplayOrder = 1
            },
            new()
            {
                Key = "cPanel",
                Name = "سی‌پنل",
                NameEn = "cPanel/WHM",
                Description = "سرور با کنترل پنل cPanel/WHM",
                IconClass = "fa-server",
                IsActive = true,
                DisplayOrder = 2
            },
            new()
            {
                Key = "Plesk",
                Name = "پلسک",
                NameEn = "Plesk",
                Description = "سرور با کنترل پنل Plesk",
                IconClass = "fa-server",
                IsActive = true,
                DisplayOrder = 3
            },
            new()
            {
                Key = "VPS",
                Name = "سرور مجازی",
                NameEn = "VPS",
                Description = "سرور مجازی بدون کنترل پنل",
                IconClass = "fa-hdd",
                IsActive = true,
                DisplayOrder = 4
            },
            new()
            {
                Key = "Dedicated",
                Name = "سرور اختصاصی",
                NameEn = "Dedicated Server",
                Description = "سرور اختصاصی",
                IconClass = "fa-database",
                IsActive = true,
                DisplayOrder = 5
            },
            new()
            {
                Key = "Manual",
                Name = "دستی",
                NameEn = "Manual",
                Description = "ساخت دستی سرویس توسط اپراتور",
                IconClass = "fa-hand-paper",
                IsActive = true,
                DisplayOrder = 99
            }
        };

        await context.WebCloudProviderTypes.AddRangeAsync(types);
        await context.SaveChangesAsync();
        Console.WriteLine("✅ انواع Cloud Provider مقداردهی شد");
    }
}
