using Microsoft.EntityFrameworkCore;
using ResnaWebServices.CommonLayer.Enums;
using ResnaWebServices.DataLayer.Context;
using ResnaWebServices.DataLayer.Entities;

namespace ResnaWebServices.DataLayer.Services;

/// <summary>
/// سرویس ایجاد داده‌های پیش‌فرض برای محصولات
/// </summary>
public class DatabaseSeederService
{
    private readonly ApplicationDbContext _context;

    public DatabaseSeederService(ApplicationDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// بررسی وجود داده‌های پیش‌فرض
    /// </summary>
    public async Task<bool> HasDefaultDataAsync()
    {
        return await _context.WebProducts.AnyAsync(p => !p.IsDeleted);
    }

    /// <summary>
    /// ایجاد تمام داده‌های پیش‌فرض
    /// </summary>
    public async Task<SeedResult> SeedAllDefaultDataAsync()
    {
        var result = new SeedResult();

        try
        {
            // ابتدا ویژگی‌ها را ایجاد می‌کنیم
            var attributes = await SeedAttributesAsync();
            result.AttributesCreated = attributes.Count;

            // سپس محصولات پایه را ایجاد می‌کنیم
            var products = await SeedProductsAsync();
            result.ProductsCreated = products.Count;

            // نقشه ویژگی‌ها به محصولات
            await SeedAttributeMapsAsync(products, attributes);

            // آیتم‌های محصول
            var items = await SeedProductItemsAsync(products, attributes);
            result.ProductItemsCreated = items.Count;

            await _context.SaveChangesAsync();

            result.Success = true;
            result.Message = $"داده‌های پیش‌فرض با موفقیت ایجاد شد: {result.ProductsCreated} محصول، {result.ProductItemsCreated} آیتم، {result.AttributesCreated} ویژگی";
        }
        catch (Exception ex)
        {
            result.Success = false;
            result.Message = $"خطا در ایجاد داده‌های پیش‌فرض: {ex.Message}";
        }

        return result;
    }

    /// <summary>
    /// ایجاد ویژگی‌های پیش‌فرض
    /// </summary>
    private async Task<List<WebProductAttribute>> SeedAttributesAsync()
    {
        var attributes = new List<WebProductAttribute>
        {
            // ═══════════════════════════════════════════════════════════════════════
            // ویژگی‌های مشترک همه محصولات
            // ═══════════════════════════════════════════════════════════════════════
            
            // 1. مدت زمان سرویس
            new WebProductAttribute
            {
                Name = "مدت زمان",
                NameEn = "Duration",
                AttributeType = ProductAttributeType.Dropdown,
                IsRequired = true,
                DisplayOrder = 1,
                CreatedDate = DateTime.Now,
                Options = new List<WebProductAttributeOption>
                {
                    new() { Value = "۱ ماهه", ValueEn = "1 Month", NumericValue = 1, DisplayOrder = 1, CreatedDate = DateTime.Now },
                    new() { Value = "۳ ماهه", ValueEn = "3 Months", NumericValue = 3, DisplayOrder = 2, CreatedDate = DateTime.Now },
                    new() { Value = "۶ ماهه", ValueEn = "6 Months", NumericValue = 6, DisplayOrder = 3, CreatedDate = DateTime.Now },
                    new() { Value = "۱ ساله", ValueEn = "1 Year", NumericValue = 12, DisplayOrder = 4, CreatedDate = DateTime.Now },
                    new() { Value = "۲ ساله", ValueEn = "2 Years", NumericValue = 24, DisplayOrder = 5, CreatedDate = DateTime.Now },
                    new() { Value = "۳ ساله", ValueEn = "3 Years", NumericValue = 36, DisplayOrder = 6, CreatedDate = DateTime.Now },
                }
            },

            // ═══════════════════════════════════════════════════════════════════════
            // ویژگی‌های سخت‌افزاری (هاست، VPS، سرور اختصاصی)
            // ═══════════════════════════════════════════════════════════════════════

            // 2. فضای دیسک
            new WebProductAttribute
            {
                Name = "فضای دیسک",
                NameEn = "Disk Space",
                AttributeType = ProductAttributeType.Dropdown,
                IsRequired = true,
                DisplayOrder = 2,
                CreatedDate = DateTime.Now,
                Options = new List<WebProductAttributeOption>
                {
                    new() { Value = "۱ گیگابایت", ValueEn = "1 GB", NumericValue = 1, DisplayOrder = 1, CreatedDate = DateTime.Now },
                    new() { Value = "۵ گیگابایت", ValueEn = "5 GB", NumericValue = 5, DisplayOrder = 2, CreatedDate = DateTime.Now },
                    new() { Value = "۱۰ گیگابایت", ValueEn = "10 GB", NumericValue = 10, DisplayOrder = 3, CreatedDate = DateTime.Now },
                    new() { Value = "۲۰ گیگابایت", ValueEn = "20 GB", NumericValue = 20, DisplayOrder = 4, CreatedDate = DateTime.Now },
                    new() { Value = "۵۰ گیگابایت", ValueEn = "50 GB", NumericValue = 50, DisplayOrder = 5, CreatedDate = DateTime.Now },
                    new() { Value = "۱۰۰ گیگابایت", ValueEn = "100 GB", NumericValue = 100, DisplayOrder = 6, CreatedDate = DateTime.Now },
                    new() { Value = "۲۵۰ گیگابایت", ValueEn = "250 GB", NumericValue = 250, DisplayOrder = 7, CreatedDate = DateTime.Now },
                    new() { Value = "۵۰۰ گیگابایت", ValueEn = "500 GB", NumericValue = 500, DisplayOrder = 8, CreatedDate = DateTime.Now },
                    new() { Value = "۱ ترابایت", ValueEn = "1 TB", NumericValue = 1000, DisplayOrder = 9, CreatedDate = DateTime.Now },
                    new() { Value = "۲ ترابایت", ValueEn = "2 TB", NumericValue = 2000, DisplayOrder = 10, CreatedDate = DateTime.Now },
                    new() { Value = "نامحدود", ValueEn = "Unlimited", NumericValue = -1, DisplayOrder = 11, CreatedDate = DateTime.Now },
                }
            },

            // 3. نوع دیسک (جدید)
            new WebProductAttribute
            {
                Name = "نوع دیسک",
                NameEn = "Disk Type",
                AttributeType = ProductAttributeType.Dropdown,
                IsRequired = true,
                DisplayOrder = 3,
                CreatedDate = DateTime.Now,
                Options = new List<WebProductAttributeOption>
                {
                    new() { Value = "HDD (هارد معمولی)", ValueEn = "HDD", DisplayOrder = 1, CreatedDate = DateTime.Now },
                    new() { Value = "SSD (حافظه جامد)", ValueEn = "SSD", DisplayOrder = 2, CreatedDate = DateTime.Now },
                    new() { Value = "NVMe M.2 (پرسرعت)", ValueEn = "NVMe M.2", DisplayOrder = 3, CreatedDate = DateTime.Now },
                }
            },

            // 4. پهنای باند ماهانه
            new WebProductAttribute
            {
                Name = "پهنای باند ماهانه",
                NameEn = "Monthly Bandwidth",
                AttributeType = ProductAttributeType.Dropdown,
                IsRequired = true,
                DisplayOrder = 4,
                CreatedDate = DateTime.Now,
                Options = new List<WebProductAttributeOption>
                {
                    new() { Value = "۱۰ گیگابایت", ValueEn = "10 GB", NumericValue = 10, DisplayOrder = 1, CreatedDate = DateTime.Now },
                    new() { Value = "۵۰ گیگابایت", ValueEn = "50 GB", NumericValue = 50, DisplayOrder = 2, CreatedDate = DateTime.Now },
                    new() { Value = "۱۰۰ گیگابایت", ValueEn = "100 GB", NumericValue = 100, DisplayOrder = 3, CreatedDate = DateTime.Now },
                    new() { Value = "۵۰۰ گیگابایت", ValueEn = "500 GB", NumericValue = 500, DisplayOrder = 4, CreatedDate = DateTime.Now },
                    new() { Value = "۱ ترابایت", ValueEn = "1 TB", NumericValue = 1000, DisplayOrder = 5, CreatedDate = DateTime.Now },
                    new() { Value = "۵ ترابایت", ValueEn = "5 TB", NumericValue = 5000, DisplayOrder = 6, CreatedDate = DateTime.Now },
                    new() { Value = "۱۰ ترابایت", ValueEn = "10 TB", NumericValue = 10000, DisplayOrder = 7, CreatedDate = DateTime.Now },
                    new() { Value = "نامحدود", ValueEn = "Unlimited", NumericValue = -1, DisplayOrder = 8, CreatedDate = DateTime.Now },
                }
            },

            // 5. رم (RAM)
            new WebProductAttribute
            {
                Name = "حافظه رم",
                NameEn = "RAM",
                AttributeType = ProductAttributeType.Dropdown,
                IsRequired = true,
                DisplayOrder = 5,
                CreatedDate = DateTime.Now,
                Options = new List<WebProductAttributeOption>
                {
                    new() { Value = "۵۱۲ مگابایت", ValueEn = "512 MB", NumericValue = 512, DisplayOrder = 1, CreatedDate = DateTime.Now },
                    new() { Value = "۱ گیگابایت", ValueEn = "1 GB", NumericValue = 1024, DisplayOrder = 2, CreatedDate = DateTime.Now },
                    new() { Value = "۲ گیگابایت", ValueEn = "2 GB", NumericValue = 2048, DisplayOrder = 3, CreatedDate = DateTime.Now },
                    new() { Value = "۴ گیگابایت", ValueEn = "4 GB", NumericValue = 4096, DisplayOrder = 4, CreatedDate = DateTime.Now },
                    new() { Value = "۸ گیگابایت", ValueEn = "8 GB", NumericValue = 8192, DisplayOrder = 5, CreatedDate = DateTime.Now },
                    new() { Value = "۱۶ گیگابایت", ValueEn = "16 GB", NumericValue = 16384, DisplayOrder = 6, CreatedDate = DateTime.Now },
                    new() { Value = "۳۲ گیگابایت", ValueEn = "32 GB", NumericValue = 32768, DisplayOrder = 7, CreatedDate = DateTime.Now },
                    new() { Value = "۶۴ گیگابایت", ValueEn = "64 GB", NumericValue = 65536, DisplayOrder = 8, CreatedDate = DateTime.Now },
                    new() { Value = "۱۲۸ گیگابایت", ValueEn = "128 GB", NumericValue = 131072, DisplayOrder = 9, CreatedDate = DateTime.Now },
                }
            },

            // 6. تعداد هسته پردازنده (CPU Cores)
            new WebProductAttribute
            {
                Name = "تعداد هسته CPU",
                NameEn = "CPU Cores",
                AttributeType = ProductAttributeType.Dropdown,
                IsRequired = true,
                DisplayOrder = 6,
                CreatedDate = DateTime.Now,
                Options = new List<WebProductAttributeOption>
                {
                    new() { Value = "۱ هسته", ValueEn = "1 Core", NumericValue = 1, DisplayOrder = 1, CreatedDate = DateTime.Now },
                    new() { Value = "۲ هسته", ValueEn = "2 Cores", NumericValue = 2, DisplayOrder = 2, CreatedDate = DateTime.Now },
                    new() { Value = "۴ هسته", ValueEn = "4 Cores", NumericValue = 4, DisplayOrder = 3, CreatedDate = DateTime.Now },
                    new() { Value = "۶ هسته", ValueEn = "6 Cores", NumericValue = 6, DisplayOrder = 4, CreatedDate = DateTime.Now },
                    new() { Value = "۸ هسته", ValueEn = "8 Cores", NumericValue = 8, DisplayOrder = 5, CreatedDate = DateTime.Now },
                    new() { Value = "۱۲ هسته", ValueEn = "12 Cores", NumericValue = 12, DisplayOrder = 6, CreatedDate = DateTime.Now },
                    new() { Value = "۱۶ هسته", ValueEn = "16 Cores", NumericValue = 16, DisplayOrder = 7, CreatedDate = DateTime.Now },
                    new() { Value = "۲۴ هسته", ValueEn = "24 Cores", NumericValue = 24, DisplayOrder = 8, CreatedDate = DateTime.Now },
                    new() { Value = "۳۲ هسته", ValueEn = "32 Cores", NumericValue = 32, DisplayOrder = 9, CreatedDate = DateTime.Now },
                }
            },

            // 7. نوع پردازنده (سرور اختصاصی)
            new WebProductAttribute
            {
                Name = "نوع پردازنده",
                NameEn = "Processor Type",
                AttributeType = ProductAttributeType.Dropdown,
                IsRequired = true,
                DisplayOrder = 7,
                CreatedDate = DateTime.Now,
                Options = new List<WebProductAttributeOption>
                {
                    new() { Value = "Intel Xeon E3", ValueEn = "Intel Xeon E3", DisplayOrder = 1, CreatedDate = DateTime.Now },
                    new() { Value = "Intel Xeon E5", ValueEn = "Intel Xeon E5", DisplayOrder = 2, CreatedDate = DateTime.Now },
                    new() { Value = "Intel Xeon Gold", ValueEn = "Intel Xeon Gold", DisplayOrder = 3, CreatedDate = DateTime.Now },
                    new() { Value = "Intel Xeon Platinum", ValueEn = "Intel Xeon Platinum", DisplayOrder = 4, CreatedDate = DateTime.Now },
                    new() { Value = "AMD EPYC", ValueEn = "AMD EPYC", DisplayOrder = 5, CreatedDate = DateTime.Now },
                    new() { Value = "AMD Ryzen", ValueEn = "AMD Ryzen", DisplayOrder = 6, CreatedDate = DateTime.Now },
                    new() { Value = "Intel Core i5", ValueEn = "Intel Core i5", DisplayOrder = 7, CreatedDate = DateTime.Now },
                    new() { Value = "Intel Core i7", ValueEn = "Intel Core i7", DisplayOrder = 8, CreatedDate = DateTime.Now },
                    new() { Value = "Intel Core i9", ValueEn = "Intel Core i9", DisplayOrder = 9, CreatedDate = DateTime.Now },
                }
            },

            // 8. سیستم عامل
            new WebProductAttribute
            {
                Name = "سیستم عامل",
                NameEn = "Operating System",
                AttributeType = ProductAttributeType.Dropdown,
                IsRequired = true,
                DisplayOrder = 8,
                CreatedDate = DateTime.Now,
                Options = new List<WebProductAttributeOption>
                {
                    new() { Value = "لینوکس CentOS 7", ValueEn = "Linux CentOS 7", DisplayOrder = 1, CreatedDate = DateTime.Now },
                    new() { Value = "لینوکس CentOS 8", ValueEn = "Linux CentOS 8", DisplayOrder = 2, CreatedDate = DateTime.Now },
                    new() { Value = "لینوکس AlmaLinux 8", ValueEn = "Linux AlmaLinux 8", DisplayOrder = 3, CreatedDate = DateTime.Now },
                    new() { Value = "لینوکس AlmaLinux 9", ValueEn = "Linux AlmaLinux 9", DisplayOrder = 4, CreatedDate = DateTime.Now },
                    new() { Value = "لینوکس Ubuntu 20.04", ValueEn = "Linux Ubuntu 20.04 LTS", DisplayOrder = 5, CreatedDate = DateTime.Now },
                    new() { Value = "لینوکس Ubuntu 22.04", ValueEn = "Linux Ubuntu 22.04 LTS", DisplayOrder = 6, CreatedDate = DateTime.Now },
                    new() { Value = "لینوکس Debian 11", ValueEn = "Linux Debian 11", DisplayOrder = 7, CreatedDate = DateTime.Now },
                    new() { Value = "لینوکس Debian 12", ValueEn = "Linux Debian 12", DisplayOrder = 8, CreatedDate = DateTime.Now },
                    new() { Value = "ویندوز سرور 2016", ValueEn = "Windows Server 2016", DisplayOrder = 9, CreatedDate = DateTime.Now },
                    new() { Value = "ویندوز سرور 2019", ValueEn = "Windows Server 2019", DisplayOrder = 10, CreatedDate = DateTime.Now },
                    new() { Value = "ویندوز سرور 2022", ValueEn = "Windows Server 2022", DisplayOrder = 11, CreatedDate = DateTime.Now },
                    new() { Value = "CloudLinux", ValueEn = "CloudLinux", DisplayOrder = 12, CreatedDate = DateTime.Now },
                }
            },

            // 9. پنل مدیریت (هاست)
            new WebProductAttribute
            {
                Name = "پنل مدیریت",
                NameEn = "Control Panel",
                AttributeType = ProductAttributeType.Dropdown,
                IsRequired = true,
                DisplayOrder = 9,
                CreatedDate = DateTime.Now,
                Options = new List<WebProductAttributeOption>
                {
                    new() { Value = "cPanel/WHM", ValueEn = "cPanel/WHM", DisplayOrder = 1, CreatedDate = DateTime.Now },
                    new() { Value = "DirectAdmin", ValueEn = "DirectAdmin", DisplayOrder = 2, CreatedDate = DateTime.Now },
                    new() { Value = "Plesk", ValueEn = "Plesk", DisplayOrder = 3, CreatedDate = DateTime.Now },
                    new() { Value = "CyberPanel", ValueEn = "CyberPanel", DisplayOrder = 4, CreatedDate = DateTime.Now },
                    new() { Value = "Webmin", ValueEn = "Webmin", DisplayOrder = 5, CreatedDate = DateTime.Now },
                    new() { Value = "بدون پنل", ValueEn = "No Panel", DisplayOrder = 6, CreatedDate = DateTime.Now },
                }
            },

            // 10. تعداد وب‌سایت (هاست)
            new WebProductAttribute
            {
                Name = "تعداد وب‌سایت",
                NameEn = "Number of Websites",
                AttributeType = ProductAttributeType.Dropdown,
                IsRequired = false,
                DisplayOrder = 10,
                CreatedDate = DateTime.Now,
                Options = new List<WebProductAttributeOption>
                {
                    new() { Value = "۱ وب‌سایت", ValueEn = "1 Website", NumericValue = 1, DisplayOrder = 1, CreatedDate = DateTime.Now },
                    new() { Value = "۳ وب‌سایت", ValueEn = "3 Websites", NumericValue = 3, DisplayOrder = 2, CreatedDate = DateTime.Now },
                    new() { Value = "۵ وب‌سایت", ValueEn = "5 Websites", NumericValue = 5, DisplayOrder = 3, CreatedDate = DateTime.Now },
                    new() { Value = "۱۰ وب‌سایت", ValueEn = "10 Websites", NumericValue = 10, DisplayOrder = 4, CreatedDate = DateTime.Now },
                    new() { Value = "نامحدود", ValueEn = "Unlimited", NumericValue = -1, DisplayOrder = 5, CreatedDate = DateTime.Now },
                }
            },

            // 11. تعداد ایمیل (هاست)
            new WebProductAttribute
            {
                Name = "تعداد ایمیل",
                NameEn = "Email Accounts",
                AttributeType = ProductAttributeType.Dropdown,
                IsRequired = false,
                DisplayOrder = 11,
                CreatedDate = DateTime.Now,
                Options = new List<WebProductAttributeOption>
                {
                    new() { Value = "۵ ایمیل", ValueEn = "5 Emails", NumericValue = 5, DisplayOrder = 1, CreatedDate = DateTime.Now },
                    new() { Value = "۱۰ ایمیل", ValueEn = "10 Emails", NumericValue = 10, DisplayOrder = 2, CreatedDate = DateTime.Now },
                    new() { Value = "۲۵ ایمیل", ValueEn = "25 Emails", NumericValue = 25, DisplayOrder = 3, CreatedDate = DateTime.Now },
                    new() { Value = "۵۰ ایمیل", ValueEn = "50 Emails", NumericValue = 50, DisplayOrder = 4, CreatedDate = DateTime.Now },
                    new() { Value = "نامحدود", ValueEn = "Unlimited", NumericValue = -1, DisplayOrder = 5, CreatedDate = DateTime.Now },
                }
            },

            // 12. تعداد دیتابیس (هاست)
            new WebProductAttribute
            {
                Name = "تعداد دیتابیس",
                NameEn = "Databases",
                AttributeType = ProductAttributeType.Dropdown,
                IsRequired = false,
                DisplayOrder = 12,
                CreatedDate = DateTime.Now,
                Options = new List<WebProductAttributeOption>
                {
                    new() { Value = "۱ دیتابیس", ValueEn = "1 Database", NumericValue = 1, DisplayOrder = 1, CreatedDate = DateTime.Now },
                    new() { Value = "۳ دیتابیس", ValueEn = "3 Databases", NumericValue = 3, DisplayOrder = 2, CreatedDate = DateTime.Now },
                    new() { Value = "۵ دیتابیس", ValueEn = "5 Databases", NumericValue = 5, DisplayOrder = 3, CreatedDate = DateTime.Now },
                    new() { Value = "۱۰ دیتابیس", ValueEn = "10 Databases", NumericValue = 10, DisplayOrder = 4, CreatedDate = DateTime.Now },
                    new() { Value = "نامحدود", ValueEn = "Unlimited", NumericValue = -1, DisplayOrder = 5, CreatedDate = DateTime.Now },
                }
            },

            // 13. موقعیت دیتاسنتر
            new WebProductAttribute
            {
                Name = "موقعیت دیتاسنتر",
                NameEn = "Datacenter Location",
                AttributeType = ProductAttributeType.Dropdown,
                IsRequired = true,
                DisplayOrder = 13,
                CreatedDate = DateTime.Now,
                Options = new List<WebProductAttributeOption>
                {
                    new() { Value = "ایران - تهران", ValueEn = "Iran - Tehran", DisplayOrder = 1, CreatedDate = DateTime.Now },
                    new() { Value = "ایران - اصفهان", ValueEn = "Iran - Isfahan", DisplayOrder = 2, CreatedDate = DateTime.Now },
                    new() { Value = "آلمان - فرانکفورت", ValueEn = "Germany - Frankfurt", DisplayOrder = 3, CreatedDate = DateTime.Now },
                    new() { Value = "آلمان - نورنبرگ", ValueEn = "Germany - Nuremberg", DisplayOrder = 4, CreatedDate = DateTime.Now },
                    new() { Value = "هلند - آمستردام", ValueEn = "Netherlands - Amsterdam", DisplayOrder = 5, CreatedDate = DateTime.Now },
                    new() { Value = "فنلاند - هلسینکی", ValueEn = "Finland - Helsinki", DisplayOrder = 6, CreatedDate = DateTime.Now },
                    new() { Value = "آمریکا - نیویورک", ValueEn = "USA - New York", DisplayOrder = 7, CreatedDate = DateTime.Now },
                    new() { Value = "آمریکا - لس‌آنجلس", ValueEn = "USA - Los Angeles", DisplayOrder = 8, CreatedDate = DateTime.Now },
                    new() { Value = "انگلستان - لندن", ValueEn = "UK - London", DisplayOrder = 9, CreatedDate = DateTime.Now },
                    new() { Value = "فرانسه - پاریس", ValueEn = "France - Paris", DisplayOrder = 10, CreatedDate = DateTime.Now },
                }
            },

            // 14. تعداد IP اختصاصی
            new WebProductAttribute
            {
                Name = "تعداد IP اختصاصی",
                NameEn = "Dedicated IPs",
                AttributeType = ProductAttributeType.Dropdown,
                IsRequired = false,
                DisplayOrder = 14,
                CreatedDate = DateTime.Now,
                Options = new List<WebProductAttributeOption>
                {
                    new() { Value = "۱ آی‌پی", ValueEn = "1 IP", NumericValue = 1, DisplayOrder = 1, CreatedDate = DateTime.Now },
                    new() { Value = "۲ آی‌پی", ValueEn = "2 IPs", NumericValue = 2, DisplayOrder = 2, CreatedDate = DateTime.Now },
                    new() { Value = "۴ آی‌پی", ValueEn = "4 IPs", NumericValue = 4, DisplayOrder = 3, CreatedDate = DateTime.Now },
                    new() { Value = "۸ آی‌پی", ValueEn = "8 IPs", NumericValue = 8, DisplayOrder = 4, CreatedDate = DateTime.Now },
                    new() { Value = "۱۶ آی‌پی", ValueEn = "16 IPs", NumericValue = 16, DisplayOrder = 5, CreatedDate = DateTime.Now },
                }
            },

            // ═══════════════════════════════════════════════════════════════════════
            // ویژگی‌های دامین
            // ═══════════════════════════════════════════════════════════════════════

            // 15. پسوند دامین
            new WebProductAttribute
            {
                Name = "پسوند دامین",
                NameEn = "Domain Extension",
                AttributeType = ProductAttributeType.Dropdown,
                IsRequired = true,
                DisplayOrder = 15,
                CreatedDate = DateTime.Now,
                Options = new List<WebProductAttributeOption>
                {
                    new() { Value = ".ir", ValueEn = ".ir", DisplayOrder = 1, CreatedDate = DateTime.Now },
                    new() { Value = ".com", ValueEn = ".com", DisplayOrder = 2, CreatedDate = DateTime.Now },
                    new() { Value = ".net", ValueEn = ".net", DisplayOrder = 3, CreatedDate = DateTime.Now },
                    new() { Value = ".org", ValueEn = ".org", DisplayOrder = 4, CreatedDate = DateTime.Now },
                    new() { Value = ".co", ValueEn = ".co", DisplayOrder = 5, CreatedDate = DateTime.Now },
                    new() { Value = ".io", ValueEn = ".io", DisplayOrder = 6, CreatedDate = DateTime.Now },
                    new() { Value = ".info", ValueEn = ".info", DisplayOrder = 7, CreatedDate = DateTime.Now },
                    new() { Value = ".biz", ValueEn = ".biz", DisplayOrder = 8, CreatedDate = DateTime.Now },
                    new() { Value = ".me", ValueEn = ".me", DisplayOrder = 9, CreatedDate = DateTime.Now },
                    new() { Value = ".dev", ValueEn = ".dev", DisplayOrder = 10, CreatedDate = DateTime.Now },
                }
            },

            // ═══════════════════════════════════════════════════════════════════════
            // ویژگی‌های SSL
            // ═══════════════════════════════════════════════════════════════════════

            // 16. نوع SSL
            new WebProductAttribute
            {
                Name = "نوع SSL",
                NameEn = "SSL Type",
                AttributeType = ProductAttributeType.Dropdown,
                IsRequired = true,
                DisplayOrder = 16,
                CreatedDate = DateTime.Now,
                Options = new List<WebProductAttributeOption>
                {
                    new() { Value = "DV (اعتبارسنجی دامنه)", ValueEn = "DV (Domain Validation)", DisplayOrder = 1, CreatedDate = DateTime.Now },
                    new() { Value = "OV (اعتبارسنجی سازمان)", ValueEn = "OV (Organization Validation)", DisplayOrder = 2, CreatedDate = DateTime.Now },
                    new() { Value = "EV (اعتبارسنجی گسترده)", ValueEn = "EV (Extended Validation)", DisplayOrder = 3, CreatedDate = DateTime.Now },
                    new() { Value = "Wildcard (چند دامنه)", ValueEn = "Wildcard", DisplayOrder = 4, CreatedDate = DateTime.Now },
                    new() { Value = "Multi-Domain (SAN)", ValueEn = "Multi-Domain (SAN)", DisplayOrder = 5, CreatedDate = DateTime.Now },
                }
            },

            // 17. برند SSL
            new WebProductAttribute
            {
                Name = "برند SSL",
                NameEn = "SSL Brand",
                AttributeType = ProductAttributeType.Dropdown,
                IsRequired = true,
                DisplayOrder = 17,
                CreatedDate = DateTime.Now,
                Options = new List<WebProductAttributeOption>
                {
                    new() { Value = "Let's Encrypt (رایگان)", ValueEn = "Let's Encrypt (Free)", DisplayOrder = 1, CreatedDate = DateTime.Now },
                    new() { Value = "Comodo/Sectigo", ValueEn = "Comodo/Sectigo", DisplayOrder = 2, CreatedDate = DateTime.Now },
                    new() { Value = "DigiCert", ValueEn = "DigiCert", DisplayOrder = 3, CreatedDate = DateTime.Now },
                    new() { Value = "GeoTrust", ValueEn = "GeoTrust", DisplayOrder = 4, CreatedDate = DateTime.Now },
                    new() { Value = "Thawte", ValueEn = "Thawte", DisplayOrder = 5, CreatedDate = DateTime.Now },
                    new() { Value = "RapidSSL", ValueEn = "RapidSSL", DisplayOrder = 6, CreatedDate = DateTime.Now },
                }
            },

            // ═══════════════════════════════════════════════════════════════════════
            // ویژگی‌های CDN
            // ═══════════════════════════════════════════════════════════════════════

            // 18. ترافیک CDN
            new WebProductAttribute
            {
                Name = "ترافیک CDN ماهانه",
                NameEn = "Monthly CDN Traffic",
                AttributeType = ProductAttributeType.Dropdown,
                IsRequired = true,
                DisplayOrder = 18,
                CreatedDate = DateTime.Now,
                Options = new List<WebProductAttributeOption>
                {
                    new() { Value = "۵۰ گیگابایت", ValueEn = "50 GB", NumericValue = 50, DisplayOrder = 1, CreatedDate = DateTime.Now },
                    new() { Value = "۱۰۰ گیگابایت", ValueEn = "100 GB", NumericValue = 100, DisplayOrder = 2, CreatedDate = DateTime.Now },
                    new() { Value = "۵۰۰ گیگابایت", ValueEn = "500 GB", NumericValue = 500, DisplayOrder = 3, CreatedDate = DateTime.Now },
                    new() { Value = "۱ ترابایت", ValueEn = "1 TB", NumericValue = 1000, DisplayOrder = 4, CreatedDate = DateTime.Now },
                    new() { Value = "۵ ترابایت", ValueEn = "5 TB", NumericValue = 5000, DisplayOrder = 5, CreatedDate = DateTime.Now },
                    new() { Value = "۱۰ ترابایت", ValueEn = "10 TB", NumericValue = 10000, DisplayOrder = 6, CreatedDate = DateTime.Now },
                    new() { Value = "نامحدود", ValueEn = "Unlimited", NumericValue = -1, DisplayOrder = 7, CreatedDate = DateTime.Now },
                }
            },

            // ═══════════════════════════════════════════════════════════════════════
            // ویژگی‌های VPN
            // ═══════════════════════════════════════════════════════════════════════

            // 19. تعداد کاربر همزمان VPN
            new WebProductAttribute
            {
                Name = "تعداد کاربر همزمان",
                NameEn = "Concurrent Users",
                AttributeType = ProductAttributeType.Dropdown,
                IsRequired = true,
                DisplayOrder = 19,
                CreatedDate = DateTime.Now,
                Options = new List<WebProductAttributeOption>
                {
                    new() { Value = "۱ کاربر", ValueEn = "1 User", NumericValue = 1, DisplayOrder = 1, CreatedDate = DateTime.Now },
                    new() { Value = "۲ کاربر", ValueEn = "2 Users", NumericValue = 2, DisplayOrder = 2, CreatedDate = DateTime.Now },
                    new() { Value = "۳ کاربر", ValueEn = "3 Users", NumericValue = 3, DisplayOrder = 3, CreatedDate = DateTime.Now },
                    new() { Value = "۵ کاربر", ValueEn = "5 Users", NumericValue = 5, DisplayOrder = 4, CreatedDate = DateTime.Now },
                    new() { Value = "۱۰ کاربر", ValueEn = "10 Users", NumericValue = 10, DisplayOrder = 5, CreatedDate = DateTime.Now },
                }
            },

            // 20. پروتکل VPN
            new WebProductAttribute
            {
                Name = "پروتکل VPN",
                NameEn = "VPN Protocol",
                AttributeType = ProductAttributeType.Dropdown,
                IsRequired = true,
                DisplayOrder = 20,
                CreatedDate = DateTime.Now,
                Options = new List<WebProductAttributeOption>
                {
                    new() { Value = "OpenVPN", ValueEn = "OpenVPN", DisplayOrder = 1, CreatedDate = DateTime.Now },
                    new() { Value = "WireGuard", ValueEn = "WireGuard", DisplayOrder = 2, CreatedDate = DateTime.Now },
                    new() { Value = "IKEv2", ValueEn = "IKEv2", DisplayOrder = 3, CreatedDate = DateTime.Now },
                    new() { Value = "V2Ray", ValueEn = "V2Ray", DisplayOrder = 4, CreatedDate = DateTime.Now },
                    new() { Value = "Shadowsocks", ValueEn = "Shadowsocks", DisplayOrder = 5, CreatedDate = DateTime.Now },
                }
            },

            // ═══════════════════════════════════════════════════════════════════════
            // ویژگی‌های آنتی ویروس
            // ═══════════════════════════════════════════════════════════════════════

            // 21. تعداد دستگاه
            new WebProductAttribute
            {
                Name = "تعداد دستگاه",
                NameEn = "Number of Devices",
                AttributeType = ProductAttributeType.Dropdown,
                IsRequired = true,
                DisplayOrder = 21,
                CreatedDate = DateTime.Now,
                Options = new List<WebProductAttributeOption>
                {
                    new() { Value = "۱ دستگاه", ValueEn = "1 Device", NumericValue = 1, DisplayOrder = 1, CreatedDate = DateTime.Now },
                    new() { Value = "۳ دستگاه", ValueEn = "3 Devices", NumericValue = 3, DisplayOrder = 2, CreatedDate = DateTime.Now },
                    new() { Value = "۵ دستگاه", ValueEn = "5 Devices", NumericValue = 5, DisplayOrder = 3, CreatedDate = DateTime.Now },
                    new() { Value = "۱۰ دستگاه", ValueEn = "10 Devices", NumericValue = 10, DisplayOrder = 4, CreatedDate = DateTime.Now },
                }
            },

            // 22. برند آنتی ویروس
            new WebProductAttribute
            {
                Name = "برند آنتی ویروس",
                NameEn = "Antivirus Brand",
                AttributeType = ProductAttributeType.Dropdown,
                IsRequired = true,
                DisplayOrder = 22,
                CreatedDate = DateTime.Now,
                Options = new List<WebProductAttributeOption>
                {
                    new() { Value = "Kaspersky", ValueEn = "Kaspersky", DisplayOrder = 1, CreatedDate = DateTime.Now },
                    new() { Value = "ESET NOD32", ValueEn = "ESET NOD32", DisplayOrder = 2, CreatedDate = DateTime.Now },
                    new() { Value = "Bitdefender", ValueEn = "Bitdefender", DisplayOrder = 3, CreatedDate = DateTime.Now },
                    new() { Value = "Norton", ValueEn = "Norton", DisplayOrder = 4, CreatedDate = DateTime.Now },
                    new() { Value = "Avast", ValueEn = "Avast", DisplayOrder = 5, CreatedDate = DateTime.Now },
                    new() { Value = "McAfee", ValueEn = "McAfee", DisplayOrder = 6, CreatedDate = DateTime.Now },
                }
            },

            // ═══════════════════════════════════════════════════════════════════════
            // ویژگی‌های لایسنس
            // ═══════════════════════════════════════════════════════════════════════

            // 23. نوع لایسنس
            new WebProductAttribute
            {
                Name = "نوع لایسنس",
                NameEn = "License Type",
                AttributeType = ProductAttributeType.Dropdown,
                IsRequired = true,
                DisplayOrder = 23,
                CreatedDate = DateTime.Now,
                Options = new List<WebProductAttributeOption>
                {
                    new() { Value = "شخصی", ValueEn = "Personal", DisplayOrder = 1, CreatedDate = DateTime.Now },
                    new() { Value = "تجاری", ValueEn = "Commercial", DisplayOrder = 2, CreatedDate = DateTime.Now },
                    new() { Value = "سازمانی", ValueEn = "Enterprise", DisplayOrder = 3, CreatedDate = DateTime.Now },
                    new() { Value = "توسعه‌دهنده", ValueEn = "Developer", DisplayOrder = 4, CreatedDate = DateTime.Now },
                }
            },

            // 24. نام نرم‌افزار لایسنس
            new WebProductAttribute
            {
                Name = "نرم‌افزار",
                NameEn = "Software",
                AttributeType = ProductAttributeType.Dropdown,
                IsRequired = true,
                DisplayOrder = 24,
                CreatedDate = DateTime.Now,
                Options = new List<WebProductAttributeOption>
                {
                    new() { Value = "cPanel Solo", ValueEn = "cPanel Solo", DisplayOrder = 1, CreatedDate = DateTime.Now },
                    new() { Value = "cPanel Admin", ValueEn = "cPanel Admin", DisplayOrder = 2, CreatedDate = DateTime.Now },
                    new() { Value = "cPanel Pro", ValueEn = "cPanel Pro", DisplayOrder = 3, CreatedDate = DateTime.Now },
                    new() { Value = "cPanel Premier", ValueEn = "cPanel Premier", DisplayOrder = 4, CreatedDate = DateTime.Now },
                    new() { Value = "DirectAdmin", ValueEn = "DirectAdmin", DisplayOrder = 5, CreatedDate = DateTime.Now },
                    new() { Value = "Plesk Web Admin", ValueEn = "Plesk Web Admin", DisplayOrder = 6, CreatedDate = DateTime.Now },
                    new() { Value = "Plesk Web Pro", ValueEn = "Plesk Web Pro", DisplayOrder = 7, CreatedDate = DateTime.Now },
                    new() { Value = "Plesk Web Host", ValueEn = "Plesk Web Host", DisplayOrder = 8, CreatedDate = DateTime.Now },
                    new() { Value = "WHMCS", ValueEn = "WHMCS", DisplayOrder = 9, CreatedDate = DateTime.Now },
                    new() { Value = "CloudLinux", ValueEn = "CloudLinux", DisplayOrder = 10, CreatedDate = DateTime.Now },
                    new() { Value = "LiteSpeed Web Server", ValueEn = "LiteSpeed Web Server", DisplayOrder = 11, CreatedDate = DateTime.Now },
                    new() { Value = "JetBackup", ValueEn = "JetBackup", DisplayOrder = 12, CreatedDate = DateTime.Now },
                    new() { Value = "Imunify360", ValueEn = "Imunify360", DisplayOrder = 13, CreatedDate = DateTime.Now },
                    new() { Value = "Windows Server", ValueEn = "Windows Server", DisplayOrder = 14, CreatedDate = DateTime.Now },
                    new() { Value = "SQL Server", ValueEn = "SQL Server", DisplayOrder = 15, CreatedDate = DateTime.Now },
                }
            },

            // ═══════════════════════════════════════════════════════════════════════
            // ویژگی‌های اضافی
            // ═══════════════════════════════════════════════════════════════════════

            // 25. نوع RAID
            new WebProductAttribute
            {
                Name = "نوع RAID",
                NameEn = "RAID Type",
                AttributeType = ProductAttributeType.Dropdown,
                IsRequired = false,
                DisplayOrder = 25,
                CreatedDate = DateTime.Now,
                Options = new List<WebProductAttributeOption>
                {
                    new() { Value = "بدون RAID", ValueEn = "No RAID", DisplayOrder = 1, CreatedDate = DateTime.Now },
                    new() { Value = "RAID 0 (سرعت)", ValueEn = "RAID 0 (Speed)", DisplayOrder = 2, CreatedDate = DateTime.Now },
                    new() { Value = "RAID 1 (Mirror)", ValueEn = "RAID 1 (Mirror)", DisplayOrder = 3, CreatedDate = DateTime.Now },
                    new() { Value = "RAID 5", ValueEn = "RAID 5", DisplayOrder = 4, CreatedDate = DateTime.Now },
                    new() { Value = "RAID 10", ValueEn = "RAID 10", DisplayOrder = 5, CreatedDate = DateTime.Now },
                }
            },

            // 26. پورت شبکه
            new WebProductAttribute
            {
                Name = "پورت شبکه",
                NameEn = "Network Port",
                AttributeType = ProductAttributeType.Dropdown,
                IsRequired = false,
                DisplayOrder = 26,
                CreatedDate = DateTime.Now,
                Options = new List<WebProductAttributeOption>
                {
                    new() { Value = "۱۰۰ مگابیت", ValueEn = "100 Mbps", NumericValue = 100, DisplayOrder = 1, CreatedDate = DateTime.Now },
                    new() { Value = "۱ گیگابیت", ValueEn = "1 Gbps", NumericValue = 1000, DisplayOrder = 2, CreatedDate = DateTime.Now },
                    new() { Value = "۱۰ گیگابیت", ValueEn = "10 Gbps", NumericValue = 10000, DisplayOrder = 3, CreatedDate = DateTime.Now },
                }
            },

            // 27. بک‌آپ
            new WebProductAttribute
            {
                Name = "بک‌آپ",
                NameEn = "Backup",
                AttributeType = ProductAttributeType.Dropdown,
                IsRequired = false,
                DisplayOrder = 27,
                CreatedDate = DateTime.Now,
                Options = new List<WebProductAttributeOption>
                {
                    new() { Value = "بدون بک‌آپ", ValueEn = "No Backup", DisplayOrder = 1, CreatedDate = DateTime.Now },
                    new() { Value = "بک‌آپ روزانه", ValueEn = "Daily Backup", DisplayOrder = 2, CreatedDate = DateTime.Now },
                    new() { Value = "بک‌آپ هفتگی", ValueEn = "Weekly Backup", DisplayOrder = 3, CreatedDate = DateTime.Now },
                    new() { Value = "بک‌آپ ماهانه", ValueEn = "Monthly Backup", DisplayOrder = 4, CreatedDate = DateTime.Now },
                }
            },
        };

        await _context.WebProductAttributes.AddRangeAsync(attributes);
        await _context.SaveChangesAsync();
        return attributes;
    }

    /// <summary>
    /// ایجاد محصولات پایه
    /// </summary>
    private async Task<List<WebProduct>> SeedProductsAsync()
    {
        var products = new List<WebProduct>
        {
            // 1. هاست لینوکس
            new WebProduct
            {
                ProductType = ProductType.Hosting,
                Title = "هاست لینوکس",
                TitleEn = "Linux Hosting",
                Slug = "linux-hosting",
                Description = "هاست لینوکس با پنل cPanel/DirectAdmin، سیستم عامل CloudLinux و LiteSpeed برای میزبانی وب‌سایت‌های PHP، WordPress و...",
                DescriptionEn = "Linux hosting with cPanel/DirectAdmin panel, CloudLinux OS and LiteSpeed for hosting PHP, WordPress websites...",
                IsActive = true,
                DisplayOrder = 1,
                CreatedDate = DateTime.Now
            },
            // 2. هاست ویندوز
            new WebProduct
            {
                ProductType = ProductType.Hosting,
                Title = "هاست ویندوز",
                TitleEn = "Windows Hosting",
                Slug = "windows-hosting",
                Description = "هاست ویندوز با پنل Plesk، IIS و پشتیبانی از ASP.NET، MSSQL و تکنولوژی‌های مایکروسافت",
                DescriptionEn = "Windows hosting with Plesk panel, IIS and support for ASP.NET, MSSQL and Microsoft technologies",
                IsActive = true,
                DisplayOrder = 2,
                CreatedDate = DateTime.Now
            },
            // 3. سرور مجازی لینوکس
            new WebProduct
            {
                ProductType = ProductType.VirtualServer,
                Title = "سرور مجازی لینوکس",
                TitleEn = "Linux VPS",
                Slug = "linux-vps",
                Description = "سرور مجازی لینوکس با منابع اختصاصی، دسترسی root و انتخاب سیستم عامل دلخواه",
                DescriptionEn = "Linux VPS with dedicated resources, root access and choice of operating system",
                IsActive = true,
                DisplayOrder = 3,
                CreatedDate = DateTime.Now
            },
            // 4. سرور مجازی ویندوز
            new WebProduct
            {
                ProductType = ProductType.VirtualServer,
                Title = "سرور مجازی ویندوز",
                TitleEn = "Windows VPS",
                Slug = "windows-vps",
                Description = "سرور مجازی ویندوز با لایسنس معتبر، RDP و پشتیبانی از نرم‌افزارهای ویندوزی",
                DescriptionEn = "Windows VPS with valid license, RDP and support for Windows applications",
                IsActive = true,
                DisplayOrder = 4,
                CreatedDate = DateTime.Now
            },
            // 5. سرور اختصاصی
            new WebProduct
            {
                ProductType = ProductType.DedicatedServer,
                Title = "سرور اختصاصی",
                TitleEn = "Dedicated Server",
                Slug = "dedicated-server",
                Description = "سرور اختصاصی با سخت‌افزار قدرتمند، پهنای باند بالا و دسترسی کامل فیزیکی",
                DescriptionEn = "Dedicated server with powerful hardware, high bandwidth and full physical access",
                IsActive = true,
                DisplayOrder = 5,
                CreatedDate = DateTime.Now
            },
            // 6. ثبت دامین
            new WebProduct
            {
                ProductType = ProductType.Domain,
                Title = "ثبت دامین",
                TitleEn = "Domain Registration",
                Slug = "domain-registration",
                Description = "ثبت و تمدید انواع دامنه‌های ملی (.ir) و بین‌المللی با قیمت مناسب",
                DescriptionEn = "Register and renew national (.ir) and international domains at affordable prices",
                IsActive = true,
                DisplayOrder = 6,
                CreatedDate = DateTime.Now
            },
            // 7. گواهی SSL
            new WebProduct
            {
                ProductType = ProductType.SSL,
                Title = "گواهی SSL",
                TitleEn = "SSL Certificate",
                Slug = "ssl-certificate",
                Description = "گواهی امنیتی SSL برای رمزنگاری ارتباطات، افزایش اعتماد کاربران و بهبود SEO",
                DescriptionEn = "SSL security certificate for encrypting communications, increasing user trust and improving SEO",
                IsActive = true,
                DisplayOrder = 7,
                CreatedDate = DateTime.Now
            },
            // 8. CDN
            new WebProduct
            {
                ProductType = ProductType.CDN,
                Title = "شبکه توزیع محتوا",
                TitleEn = "CDN Service",
                Slug = "cdn-service",
                Description = "سرویس CDN برای افزایش سرعت بارگذاری، کاهش بار سرور و محافظت DDoS",
                DescriptionEn = "CDN service to increase loading speed, reduce server load and DDoS protection",
                IsActive = true,
                DisplayOrder = 8,
                CreatedDate = DateTime.Now
            },
            // 9. VPN
            new WebProduct
            {
                ProductType = ProductType.VPN,
                Title = "سرویس VPN",
                TitleEn = "VPN Service",
                Slug = "vpn-service",
                Description = "سرویس VPN امن و پرسرعت با پروتکل‌های مختلف برای دسترسی امن به اینترنت",
                DescriptionEn = "Secure and fast VPN service with various protocols for safe internet access",
                IsActive = true,
                DisplayOrder = 9,
                CreatedDate = DateTime.Now
            },
            // 10. آنتی ویروس
            new WebProduct
            {
                ProductType = ProductType.Antivirus,
                Title = "آنتی ویروس",
                TitleEn = "Antivirus",
                Slug = "antivirus",
                Description = "نرم‌افزار آنتی ویروس معتبر برای محافظت از سیستم‌ها در برابر ویروس و بدافزار",
                DescriptionEn = "Trusted antivirus software to protect systems against viruses and malware",
                IsActive = true,
                DisplayOrder = 10,
                CreatedDate = DateTime.Now
            },
            // 11. لایسنس نرم‌افزار
            new WebProduct
            {
                ProductType = ProductType.License,
                Title = "لایسنس نرم‌افزار",
                TitleEn = "Software License",
                Slug = "software-license",
                Description = "انواع لایسنس نرم‌افزاری معتبر: cPanel، Plesk، DirectAdmin، WHMCS، CloudLinux و...",
                DescriptionEn = "Various valid software licenses: cPanel, Plesk, DirectAdmin, WHMCS, CloudLinux...",
                IsActive = true,
                DisplayOrder = 11,
                CreatedDate = DateTime.Now
            },
            // 12. خدمات ابری
            new WebProduct
            {
                ProductType = ProductType.CloudServices,
                Title = "خدمات ابری",
                TitleEn = "Cloud Services",
                Slug = "cloud-services",
                Description = "سرویس‌های ابری شامل ذخیره‌سازی ابری، پردازش ابری و سرویس‌های AWS/Azure",
                DescriptionEn = "Cloud services including cloud storage, cloud computing and AWS/Azure services",
                IsActive = true,
                DisplayOrder = 12,
                CreatedDate = DateTime.Now
            },
            // 13. متفرقه
            new WebProduct
            {
                ProductType = ProductType.Miscellaneous,
                Title = "متفرقه",
                TitleEn = "Miscellaneous",
                Slug = "miscellaneous",
                Description = "سایر خدمات و محصولات بدون نیاز به تعریف ویژگی خاص",
                DescriptionEn = "Other services and products without specific feature requirements",
                IsActive = true,
                DisplayOrder = 99,
                CreatedDate = DateTime.Now
            },
        };

        await _context.WebProducts.AddRangeAsync(products);
        await _context.SaveChangesAsync();
        return products;
    }

    /// <summary>
    /// ایجاد نقشه ویژگی‌ها به محصولات
    /// </summary>
    private async Task SeedAttributeMapsAsync(List<WebProduct> products, List<WebProductAttribute> attributes)
    {
        var maps = new List<WebProductAttributeMap>();

        // دسترسی به ویژگی‌ها با نام انگلیسی
        var durationAttr = attributes.First(a => a.NameEn == "Duration");
        var diskSpaceAttr = attributes.First(a => a.NameEn == "Disk Space");
        var diskTypeAttr = attributes.First(a => a.NameEn == "Disk Type");
        var bandwidthAttr = attributes.First(a => a.NameEn == "Monthly Bandwidth");
        var ramAttr = attributes.First(a => a.NameEn == "RAM");
        var cpuCoresAttr = attributes.First(a => a.NameEn == "CPU Cores");
        var processorTypeAttr = attributes.First(a => a.NameEn == "Processor Type");
        var osAttr = attributes.First(a => a.NameEn == "Operating System");
        var controlPanelAttr = attributes.First(a => a.NameEn == "Control Panel");
        var websitesAttr = attributes.First(a => a.NameEn == "Number of Websites");
        var emailsAttr = attributes.First(a => a.NameEn == "Email Accounts");
        var databasesAttr = attributes.First(a => a.NameEn == "Databases");
        var locationAttr = attributes.First(a => a.NameEn == "Datacenter Location");
        var dedicatedIpAttr = attributes.First(a => a.NameEn == "Dedicated IPs");
        var domainExtAttr = attributes.First(a => a.NameEn == "Domain Extension");
        var sslTypeAttr = attributes.First(a => a.NameEn == "SSL Type");
        var sslBrandAttr = attributes.First(a => a.NameEn == "SSL Brand");
        var cdnTrafficAttr = attributes.First(a => a.NameEn == "Monthly CDN Traffic");
        var vpnUsersAttr = attributes.First(a => a.NameEn == "Concurrent Users");
        var vpnProtocolAttr = attributes.First(a => a.NameEn == "VPN Protocol");
        var devicesAttr = attributes.First(a => a.NameEn == "Number of Devices");
        var antivirusBrandAttr = attributes.First(a => a.NameEn == "Antivirus Brand");
        var licenseTypeAttr = attributes.First(a => a.NameEn == "License Type");
        var softwareAttr = attributes.First(a => a.NameEn == "Software");
        var raidAttr = attributes.First(a => a.NameEn == "RAID Type");
        var networkPortAttr = attributes.First(a => a.NameEn == "Network Port");
        var backupAttr = attributes.First(a => a.NameEn == "Backup");

        // ═══════════════════════════════════════════════════════════════════════
        // هاست لینوکس: تمام ویژگی‌های لازم
        // ═══════════════════════════════════════════════════════════════════════
        var linuxHosting = products.First(p => p.Slug == "linux-hosting");
        maps.AddRange(new[]
        {
            new WebProductAttributeMap { WebProductId = linuxHosting.Id, AttributeId = durationAttr.Id, IsRequired = true, DisplayOrder = 1, CreatedDate = DateTime.Now },
            new WebProductAttributeMap { WebProductId = linuxHosting.Id, AttributeId = diskSpaceAttr.Id, IsRequired = true, DisplayOrder = 2, CreatedDate = DateTime.Now },
            new WebProductAttributeMap { WebProductId = linuxHosting.Id, AttributeId = diskTypeAttr.Id, IsRequired = true, DisplayOrder = 3, CreatedDate = DateTime.Now },
            new WebProductAttributeMap { WebProductId = linuxHosting.Id, AttributeId = bandwidthAttr.Id, IsRequired = true, DisplayOrder = 4, CreatedDate = DateTime.Now },
            new WebProductAttributeMap { WebProductId = linuxHosting.Id, AttributeId = ramAttr.Id, IsRequired = false, DisplayOrder = 5, CreatedDate = DateTime.Now },
            new WebProductAttributeMap { WebProductId = linuxHosting.Id, AttributeId = cpuCoresAttr.Id, IsRequired = false, DisplayOrder = 6, CreatedDate = DateTime.Now },
            new WebProductAttributeMap { WebProductId = linuxHosting.Id, AttributeId = osAttr.Id, IsRequired = true, DisplayOrder = 7, CreatedDate = DateTime.Now },
            new WebProductAttributeMap { WebProductId = linuxHosting.Id, AttributeId = controlPanelAttr.Id, IsRequired = true, DisplayOrder = 8, CreatedDate = DateTime.Now },
            new WebProductAttributeMap { WebProductId = linuxHosting.Id, AttributeId = websitesAttr.Id, IsRequired = true, DisplayOrder = 9, CreatedDate = DateTime.Now },
            new WebProductAttributeMap { WebProductId = linuxHosting.Id, AttributeId = emailsAttr.Id, IsRequired = true, DisplayOrder = 10, CreatedDate = DateTime.Now },
            new WebProductAttributeMap { WebProductId = linuxHosting.Id, AttributeId = databasesAttr.Id, IsRequired = true, DisplayOrder = 11, CreatedDate = DateTime.Now },
            new WebProductAttributeMap { WebProductId = linuxHosting.Id, AttributeId = locationAttr.Id, IsRequired = true, DisplayOrder = 12, CreatedDate = DateTime.Now },
            new WebProductAttributeMap { WebProductId = linuxHosting.Id, AttributeId = backupAttr.Id, IsRequired = false, DisplayOrder = 13, CreatedDate = DateTime.Now },
        });

        // ═══════════════════════════════════════════════════════════════════════
        // هاست ویندوز
        // ═══════════════════════════════════════════════════════════════════════
        var windowsHosting = products.First(p => p.Slug == "windows-hosting");
        maps.AddRange(new[]
        {
            new WebProductAttributeMap { WebProductId = windowsHosting.Id, AttributeId = durationAttr.Id, IsRequired = true, DisplayOrder = 1, CreatedDate = DateTime.Now },
            new WebProductAttributeMap { WebProductId = windowsHosting.Id, AttributeId = diskSpaceAttr.Id, IsRequired = true, DisplayOrder = 2, CreatedDate = DateTime.Now },
            new WebProductAttributeMap { WebProductId = windowsHosting.Id, AttributeId = diskTypeAttr.Id, IsRequired = true, DisplayOrder = 3, CreatedDate = DateTime.Now },
            new WebProductAttributeMap { WebProductId = windowsHosting.Id, AttributeId = bandwidthAttr.Id, IsRequired = true, DisplayOrder = 4, CreatedDate = DateTime.Now },
            new WebProductAttributeMap { WebProductId = windowsHosting.Id, AttributeId = ramAttr.Id, IsRequired = false, DisplayOrder = 5, CreatedDate = DateTime.Now },
            new WebProductAttributeMap { WebProductId = windowsHosting.Id, AttributeId = cpuCoresAttr.Id, IsRequired = false, DisplayOrder = 6, CreatedDate = DateTime.Now },
            new WebProductAttributeMap { WebProductId = windowsHosting.Id, AttributeId = osAttr.Id, IsRequired = true, DisplayOrder = 7, CreatedDate = DateTime.Now },
            new WebProductAttributeMap { WebProductId = windowsHosting.Id, AttributeId = controlPanelAttr.Id, IsRequired = true, DisplayOrder = 8, CreatedDate = DateTime.Now },
            new WebProductAttributeMap { WebProductId = windowsHosting.Id, AttributeId = websitesAttr.Id, IsRequired = true, DisplayOrder = 9, CreatedDate = DateTime.Now },
            new WebProductAttributeMap { WebProductId = windowsHosting.Id, AttributeId = emailsAttr.Id, IsRequired = true, DisplayOrder = 10, CreatedDate = DateTime.Now },
            new WebProductAttributeMap { WebProductId = windowsHosting.Id, AttributeId = databasesAttr.Id, IsRequired = true, DisplayOrder = 11, CreatedDate = DateTime.Now },
            new WebProductAttributeMap { WebProductId = windowsHosting.Id, AttributeId = locationAttr.Id, IsRequired = true, DisplayOrder = 12, CreatedDate = DateTime.Now },
            new WebProductAttributeMap { WebProductId = windowsHosting.Id, AttributeId = backupAttr.Id, IsRequired = false, DisplayOrder = 13, CreatedDate = DateTime.Now },
        });

        // ═══════════════════════════════════════════════════════════════════════
        // سرور مجازی لینوکس: تمام ویژگی‌های سخت‌افزاری
        // ═══════════════════════════════════════════════════════════════════════
        var linuxVps = products.First(p => p.Slug == "linux-vps");
        maps.AddRange(new[]
        {
            new WebProductAttributeMap { WebProductId = linuxVps.Id, AttributeId = durationAttr.Id, IsRequired = true, DisplayOrder = 1, CreatedDate = DateTime.Now },
            new WebProductAttributeMap { WebProductId = linuxVps.Id, AttributeId = ramAttr.Id, IsRequired = true, DisplayOrder = 2, CreatedDate = DateTime.Now },
            new WebProductAttributeMap { WebProductId = linuxVps.Id, AttributeId = cpuCoresAttr.Id, IsRequired = true, DisplayOrder = 3, CreatedDate = DateTime.Now },
            new WebProductAttributeMap { WebProductId = linuxVps.Id, AttributeId = diskSpaceAttr.Id, IsRequired = true, DisplayOrder = 4, CreatedDate = DateTime.Now },
            new WebProductAttributeMap { WebProductId = linuxVps.Id, AttributeId = diskTypeAttr.Id, IsRequired = true, DisplayOrder = 5, CreatedDate = DateTime.Now },
            new WebProductAttributeMap { WebProductId = linuxVps.Id, AttributeId = bandwidthAttr.Id, IsRequired = true, DisplayOrder = 6, CreatedDate = DateTime.Now },
            new WebProductAttributeMap { WebProductId = linuxVps.Id, AttributeId = osAttr.Id, IsRequired = true, DisplayOrder = 7, CreatedDate = DateTime.Now },
            new WebProductAttributeMap { WebProductId = linuxVps.Id, AttributeId = locationAttr.Id, IsRequired = true, DisplayOrder = 8, CreatedDate = DateTime.Now },
            new WebProductAttributeMap { WebProductId = linuxVps.Id, AttributeId = dedicatedIpAttr.Id, IsRequired = false, DisplayOrder = 9, CreatedDate = DateTime.Now },
            new WebProductAttributeMap { WebProductId = linuxVps.Id, AttributeId = networkPortAttr.Id, IsRequired = false, DisplayOrder = 10, CreatedDate = DateTime.Now },
            new WebProductAttributeMap { WebProductId = linuxVps.Id, AttributeId = backupAttr.Id, IsRequired = false, DisplayOrder = 11, CreatedDate = DateTime.Now },
        });

        // ═══════════════════════════════════════════════════════════════════════
        // سرور مجازی ویندوز
        // ═══════════════════════════════════════════════════════════════════════
        var windowsVps = products.First(p => p.Slug == "windows-vps");
        maps.AddRange(new[]
        {
            new WebProductAttributeMap { WebProductId = windowsVps.Id, AttributeId = durationAttr.Id, IsRequired = true, DisplayOrder = 1, CreatedDate = DateTime.Now },
            new WebProductAttributeMap { WebProductId = windowsVps.Id, AttributeId = ramAttr.Id, IsRequired = true, DisplayOrder = 2, CreatedDate = DateTime.Now },
            new WebProductAttributeMap { WebProductId = windowsVps.Id, AttributeId = cpuCoresAttr.Id, IsRequired = true, DisplayOrder = 3, CreatedDate = DateTime.Now },
            new WebProductAttributeMap { WebProductId = windowsVps.Id, AttributeId = diskSpaceAttr.Id, IsRequired = true, DisplayOrder = 4, CreatedDate = DateTime.Now },
            new WebProductAttributeMap { WebProductId = windowsVps.Id, AttributeId = diskTypeAttr.Id, IsRequired = true, DisplayOrder = 5, CreatedDate = DateTime.Now },
            new WebProductAttributeMap { WebProductId = windowsVps.Id, AttributeId = bandwidthAttr.Id, IsRequired = true, DisplayOrder = 6, CreatedDate = DateTime.Now },
            new WebProductAttributeMap { WebProductId = windowsVps.Id, AttributeId = osAttr.Id, IsRequired = true, DisplayOrder = 7, CreatedDate = DateTime.Now },
            new WebProductAttributeMap { WebProductId = windowsVps.Id, AttributeId = locationAttr.Id, IsRequired = true, DisplayOrder = 8, CreatedDate = DateTime.Now },
            new WebProductAttributeMap { WebProductId = windowsVps.Id, AttributeId = dedicatedIpAttr.Id, IsRequired = false, DisplayOrder = 9, CreatedDate = DateTime.Now },
            new WebProductAttributeMap { WebProductId = windowsVps.Id, AttributeId = networkPortAttr.Id, IsRequired = false, DisplayOrder = 10, CreatedDate = DateTime.Now },
            new WebProductAttributeMap { WebProductId = windowsVps.Id, AttributeId = backupAttr.Id, IsRequired = false, DisplayOrder = 11, CreatedDate = DateTime.Now },
        });

        // ═══════════════════════════════════════════════════════════════════════
        // سرور اختصاصی: تمام ویژگی‌های سخت‌افزاری + RAID + پورت شبکه
        // ═══════════════════════════════════════════════════════════════════════
        var dedicatedServer = products.First(p => p.Slug == "dedicated-server");
        maps.AddRange(new[]
        {
            new WebProductAttributeMap { WebProductId = dedicatedServer.Id, AttributeId = durationAttr.Id, IsRequired = true, DisplayOrder = 1, CreatedDate = DateTime.Now },
            new WebProductAttributeMap { WebProductId = dedicatedServer.Id, AttributeId = processorTypeAttr.Id, IsRequired = true, DisplayOrder = 2, CreatedDate = DateTime.Now },
            new WebProductAttributeMap { WebProductId = dedicatedServer.Id, AttributeId = cpuCoresAttr.Id, IsRequired = true, DisplayOrder = 3, CreatedDate = DateTime.Now },
            new WebProductAttributeMap { WebProductId = dedicatedServer.Id, AttributeId = ramAttr.Id, IsRequired = true, DisplayOrder = 4, CreatedDate = DateTime.Now },
            new WebProductAttributeMap { WebProductId = dedicatedServer.Id, AttributeId = diskSpaceAttr.Id, IsRequired = true, DisplayOrder = 5, CreatedDate = DateTime.Now },
            new WebProductAttributeMap { WebProductId = dedicatedServer.Id, AttributeId = diskTypeAttr.Id, IsRequired = true, DisplayOrder = 6, CreatedDate = DateTime.Now },
            new WebProductAttributeMap { WebProductId = dedicatedServer.Id, AttributeId = raidAttr.Id, IsRequired = true, DisplayOrder = 7, CreatedDate = DateTime.Now },
            new WebProductAttributeMap { WebProductId = dedicatedServer.Id, AttributeId = bandwidthAttr.Id, IsRequired = true, DisplayOrder = 8, CreatedDate = DateTime.Now },
            new WebProductAttributeMap { WebProductId = dedicatedServer.Id, AttributeId = networkPortAttr.Id, IsRequired = true, DisplayOrder = 9, CreatedDate = DateTime.Now },
            new WebProductAttributeMap { WebProductId = dedicatedServer.Id, AttributeId = osAttr.Id, IsRequired = true, DisplayOrder = 10, CreatedDate = DateTime.Now },
            new WebProductAttributeMap { WebProductId = dedicatedServer.Id, AttributeId = locationAttr.Id, IsRequired = true, DisplayOrder = 11, CreatedDate = DateTime.Now },
            new WebProductAttributeMap { WebProductId = dedicatedServer.Id, AttributeId = dedicatedIpAttr.Id, IsRequired = true, DisplayOrder = 12, CreatedDate = DateTime.Now },
            new WebProductAttributeMap { WebProductId = dedicatedServer.Id, AttributeId = backupAttr.Id, IsRequired = false, DisplayOrder = 13, CreatedDate = DateTime.Now },
        });

        // ═══════════════════════════════════════════════════════════════════════
        // دامین
        // ═══════════════════════════════════════════════════════════════════════
        var domain = products.First(p => p.Slug == "domain-registration");
        maps.AddRange(new[]
        {
            new WebProductAttributeMap { WebProductId = domain.Id, AttributeId = durationAttr.Id, IsRequired = true, DisplayOrder = 1, CreatedDate = DateTime.Now },
            new WebProductAttributeMap { WebProductId = domain.Id, AttributeId = domainExtAttr.Id, IsRequired = true, DisplayOrder = 2, CreatedDate = DateTime.Now },
        });

        // ═══════════════════════════════════════════════════════════════════════
        // SSL
        // ═══════════════════════════════════════════════════════════════════════
        var ssl = products.First(p => p.Slug == "ssl-certificate");
        maps.AddRange(new[]
        {
            new WebProductAttributeMap { WebProductId = ssl.Id, AttributeId = durationAttr.Id, IsRequired = true, DisplayOrder = 1, CreatedDate = DateTime.Now },
            new WebProductAttributeMap { WebProductId = ssl.Id, AttributeId = sslTypeAttr.Id, IsRequired = true, DisplayOrder = 2, CreatedDate = DateTime.Now },
            new WebProductAttributeMap { WebProductId = ssl.Id, AttributeId = sslBrandAttr.Id, IsRequired = true, DisplayOrder = 3, CreatedDate = DateTime.Now },
        });

        // ═══════════════════════════════════════════════════════════════════════
        // CDN
        // ═══════════════════════════════════════════════════════════════════════
        var cdn = products.First(p => p.Slug == "cdn-service");
        maps.AddRange(new[]
        {
            new WebProductAttributeMap { WebProductId = cdn.Id, AttributeId = durationAttr.Id, IsRequired = true, DisplayOrder = 1, CreatedDate = DateTime.Now },
            new WebProductAttributeMap { WebProductId = cdn.Id, AttributeId = cdnTrafficAttr.Id, IsRequired = true, DisplayOrder = 2, CreatedDate = DateTime.Now },
        });

        // ═══════════════════════════════════════════════════════════════════════
        // VPN
        // ═══════════════════════════════════════════════════════════════════════
        var vpn = products.First(p => p.Slug == "vpn-service");
        maps.AddRange(new[]
        {
            new WebProductAttributeMap { WebProductId = vpn.Id, AttributeId = durationAttr.Id, IsRequired = true, DisplayOrder = 1, CreatedDate = DateTime.Now },
            new WebProductAttributeMap { WebProductId = vpn.Id, AttributeId = vpnUsersAttr.Id, IsRequired = true, DisplayOrder = 2, CreatedDate = DateTime.Now },
            new WebProductAttributeMap { WebProductId = vpn.Id, AttributeId = vpnProtocolAttr.Id, IsRequired = true, DisplayOrder = 3, CreatedDate = DateTime.Now },
            new WebProductAttributeMap { WebProductId = vpn.Id, AttributeId = locationAttr.Id, IsRequired = true, DisplayOrder = 4, CreatedDate = DateTime.Now },
        });

        // ═══════════════════════════════════════════════════════════════════════
        // آنتی ویروس
        // ═══════════════════════════════════════════════════════════════════════
        var antivirus = products.First(p => p.Slug == "antivirus");
        maps.AddRange(new[]
        {
            new WebProductAttributeMap { WebProductId = antivirus.Id, AttributeId = durationAttr.Id, IsRequired = true, DisplayOrder = 1, CreatedDate = DateTime.Now },
            new WebProductAttributeMap { WebProductId = antivirus.Id, AttributeId = antivirusBrandAttr.Id, IsRequired = true, DisplayOrder = 2, CreatedDate = DateTime.Now },
            new WebProductAttributeMap { WebProductId = antivirus.Id, AttributeId = devicesAttr.Id, IsRequired = true, DisplayOrder = 3, CreatedDate = DateTime.Now },
        });

        // ═══════════════════════════════════════════════════════════════════════
        // لایسنس نرم‌افزار
        // ═══════════════════════════════════════════════════════════════════════
        var license = products.First(p => p.Slug == "software-license");
        maps.AddRange(new[]
        {
            new WebProductAttributeMap { WebProductId = license.Id, AttributeId = durationAttr.Id, IsRequired = true, DisplayOrder = 1, CreatedDate = DateTime.Now },
            new WebProductAttributeMap { WebProductId = license.Id, AttributeId = softwareAttr.Id, IsRequired = true, DisplayOrder = 2, CreatedDate = DateTime.Now },
            new WebProductAttributeMap { WebProductId = license.Id, AttributeId = licenseTypeAttr.Id, IsRequired = true, DisplayOrder = 3, CreatedDate = DateTime.Now },
        });

        // ═══════════════════════════════════════════════════════════════════════
        // خدمات ابری
        // ═══════════════════════════════════════════════════════════════════════
        var cloud = products.First(p => p.Slug == "cloud-services");
        maps.AddRange(new[]
        {
            new WebProductAttributeMap { WebProductId = cloud.Id, AttributeId = durationAttr.Id, IsRequired = true, DisplayOrder = 1, CreatedDate = DateTime.Now },
            new WebProductAttributeMap { WebProductId = cloud.Id, AttributeId = diskSpaceAttr.Id, IsRequired = false, DisplayOrder = 2, CreatedDate = DateTime.Now },
            new WebProductAttributeMap { WebProductId = cloud.Id, AttributeId = bandwidthAttr.Id, IsRequired = false, DisplayOrder = 3, CreatedDate = DateTime.Now },
        });

        // متفرقه: فقط مدت زمان
        var misc = products.First(p => p.Slug == "miscellaneous");
        maps.Add(new WebProductAttributeMap { WebProductId = misc.Id, AttributeId = durationAttr.Id, IsRequired = false, DisplayOrder = 1, CreatedDate = DateTime.Now });

        await _context.WebProductAttributeMaps.AddRangeAsync(maps);
        await _context.SaveChangesAsync();
    }

    /// <summary>
    /// ایجاد آیتم‌های محصول با قیمت
    /// </summary>
    private async Task<List<WebProductItem>> SeedProductItemsAsync(List<WebProduct> products, List<WebProductAttribute> attributes)
    {
        var items = new List<WebProductItem>();

        // ═══════════════════════════════════════════════════════════════════════
        // آیتم‌های هاست لینوکس
        // ═══════════════════════════════════════════════════════════════════════
        var linuxHosting = products.First(p => p.Slug == "linux-hosting");
        items.AddRange(new[]
        {
            new WebProductItem
            {
                WebProductId = linuxHosting.Id,
                Title = "هاست پایه لینوکس",
                TitleEn = "Basic Linux Hosting",
                Slug = "basic-linux-hosting",
                SKU = "HOST-LNX-BASIC",
                Description = "1GB SSD، 10GB ترافیک، 1 وب‌سایت، cPanel، CloudLinux",
                BasePrice = 50000,
                Price = 50000,
                Stock = -1,
                IsActive = true,
                IsFeatured = true,
                Currency = "تومان",
                ServiceDurationDays = 30,
                ActivationMode = ServiceActivationMode.Auto,
                DisplayOrder = 1,
                CreatedDate = DateTime.Now
            },
            new WebProductItem
            {
                WebProductId = linuxHosting.Id,
                Title = "هاست استاندارد لینوکس",
                TitleEn = "Standard Linux Hosting",
                Slug = "standard-linux-hosting",
                SKU = "HOST-LNX-STD",
                Description = "5GB SSD، 50GB ترافیک، 3 وب‌سایت، cPanel، CloudLinux",
                BasePrice = 100000,
                Price = 100000,
                Stock = -1,
                IsActive = true,
                IsFeatured = true,
                Currency = "تومان",
                ServiceDurationDays = 30,
                ActivationMode = ServiceActivationMode.Auto,
                DisplayOrder = 2,
                CreatedDate = DateTime.Now
            },
            new WebProductItem
            {
                WebProductId = linuxHosting.Id,
                Title = "هاست حرفه‌ای لینوکس",
                TitleEn = "Professional Linux Hosting",
                Slug = "professional-linux-hosting",
                SKU = "HOST-LNX-PRO",
                Description = "20GB NVMe، 200GB ترافیک، 10 وب‌سایت، cPanel، CloudLinux، LiteSpeed",
                BasePrice = 200000,
                Price = 200000,
                Stock = -1,
                IsActive = true,
                IsFeatured = false,
                Currency = "تومان",
                ServiceDurationDays = 30,
                ActivationMode = ServiceActivationMode.Manual,
                RequiredApprovalSteps = OrderApprovalSteps.Accounting,
                DisplayOrder = 3,
                CreatedDate = DateTime.Now
            },
            new WebProductItem
            {
                WebProductId = linuxHosting.Id,
                Title = "هاست نامحدود لینوکس",
                TitleEn = "Unlimited Linux Hosting",
                Slug = "unlimited-linux-hosting",
                SKU = "HOST-LNX-UNLIM",
                Description = "فضا نامحدود NVMe، ترافیک نامحدود، وب‌سایت نامحدود، cPanel، CloudLinux، LiteSpeed",
                BasePrice = 350000,
                Price = 350000,
                Stock = -1,
                IsActive = true,
                IsFeatured = true,
                Currency = "تومان",
                ServiceDurationDays = 30,
                ActivationMode = ServiceActivationMode.Manual,
                RequiredApprovalSteps = OrderApprovalSteps.Accounting,
                DisplayOrder = 4,
                CreatedDate = DateTime.Now
            },
        });

        // ═══════════════════════════════════════════════════════════════════════
        // آیتم‌های سرور مجازی لینوکس
        // ═══════════════════════════════════════════════════════════════════════
        var linuxVps = products.First(p => p.Slug == "linux-vps");
        items.AddRange(new[]
        {
            new WebProductItem
            {
                WebProductId = linuxVps.Id,
                Title = "VPS لینوکس پایه",
                TitleEn = "Basic Linux VPS",
                Slug = "basic-linux-vps",
                SKU = "VPS-LNX-BASIC",
                Description = "1 هسته CPU، 1GB RAM، 20GB SSD، 500GB ترافیک",
                BasePrice = 150000,
                Price = 150000,
                Stock = 50,
                IsActive = true,
                IsFeatured = true,
                Currency = "تومان",
                ServiceDurationDays = 30,
                ActivationMode = ServiceActivationMode.Manual,
                RequiredApprovalSteps = OrderApprovalSteps.Accounting | OrderApprovalSteps.TechnicalManager,
                DisplayOrder = 1,
                CreatedDate = DateTime.Now
            },
            new WebProductItem
            {
                WebProductId = linuxVps.Id,
                Title = "VPS لینوکس استاندارد",
                TitleEn = "Standard Linux VPS",
                Slug = "standard-linux-vps",
                SKU = "VPS-LNX-STD",
                Description = "2 هسته CPU، 4GB RAM، 50GB NVMe، 1TB ترافیک",
                BasePrice = 350000,
                Price = 350000,
                Stock = 30,
                IsActive = true,
                IsFeatured = true,
                Currency = "تومان",
                ServiceDurationDays = 30,
                ActivationMode = ServiceActivationMode.Manual,
                RequiredApprovalSteps = OrderApprovalSteps.Accounting | OrderApprovalSteps.TechnicalManager,
                DisplayOrder = 2,
                CreatedDate = DateTime.Now
            },
            new WebProductItem
            {
                WebProductId = linuxVps.Id,
                Title = "VPS لینوکس حرفه‌ای",
                TitleEn = "Professional Linux VPS",
                Slug = "professional-linux-vps",
                SKU = "VPS-LNX-PRO",
                Description = "4 هسته CPU، 8GB RAM، 100GB NVMe، 2TB ترافیک",
                BasePrice = 650000,
                Price = 650000,
                Stock = 20,
                IsActive = true,
                IsFeatured = false,
                Currency = "تومان",
                ServiceDurationDays = 30,
                ActivationMode = ServiceActivationMode.Manual,
                RequiredApprovalSteps = OrderApprovalSteps.Accounting | OrderApprovalSteps.TechnicalManager,
                DisplayOrder = 3,
                CreatedDate = DateTime.Now
            },
        });

        // ═══════════════════════════════════════════════════════════════════════
        // آیتم‌های سرور مجازی ویندوز
        // ═══════════════════════════════════════════════════════════════════════
        var windowsVps = products.First(p => p.Slug == "windows-vps");
        items.AddRange(new[]
        {
            new WebProductItem
            {
                WebProductId = windowsVps.Id,
                Title = "VPS ویندوز پایه",
                TitleEn = "Basic Windows VPS",
                Slug = "basic-windows-vps",
                SKU = "VPS-WIN-BASIC",
                Description = "2 هسته CPU، 2GB RAM، 40GB SSD، Windows Server 2019",
                BasePrice = 250000,
                Price = 250000,
                Stock = 20,
                IsActive = true,
                IsFeatured = true,
                Currency = "تومان",
                ServiceDurationDays = 30,
                ActivationMode = ServiceActivationMode.Manual,
                RequiredApprovalSteps = OrderApprovalSteps.Accounting | OrderApprovalSteps.TechnicalManager,
                DisplayOrder = 1,
                CreatedDate = DateTime.Now
            },
            new WebProductItem
            {
                WebProductId = windowsVps.Id,
                Title = "VPS ویندوز استاندارد",
                TitleEn = "Standard Windows VPS",
                Slug = "standard-windows-vps",
                SKU = "VPS-WIN-STD",
                Description = "4 هسته CPU، 8GB RAM، 100GB SSD، Windows Server 2022",
                BasePrice = 550000,
                Price = 550000,
                Stock = 15,
                IsActive = true,
                IsFeatured = true,
                Currency = "تومان",
                ServiceDurationDays = 30,
                ActivationMode = ServiceActivationMode.Manual,
                RequiredApprovalSteps = OrderApprovalSteps.Accounting | OrderApprovalSteps.TechnicalManager,
                DisplayOrder = 2,
                CreatedDate = DateTime.Now
            },
        });

        // ═══════════════════════════════════════════════════════════════════════
        // آیتم‌های سرور اختصاصی
        // ═══════════════════════════════════════════════════════════════════════
        var dedicatedServer = products.First(p => p.Slug == "dedicated-server");
        items.AddRange(new[]
        {
            new WebProductItem
            {
                WebProductId = dedicatedServer.Id,
                Title = "سرور اختصاصی E3",
                TitleEn = "Dedicated Server E3",
                Slug = "dedicated-e3",
                SKU = "DED-E3",
                Description = "Intel Xeon E3، 8 هسته، 32GB RAM، 2×480GB SSD RAID1، 10TB ترافیک، 1Gbps",
                BasePrice = 3500000,
                Price = 3500000,
                Stock = 5,
                IsActive = true,
                IsFeatured = true,
                Currency = "تومان",
                ServiceDurationDays = 30,
                ActivationMode = ServiceActivationMode.Manual,
                RequiredApprovalSteps = OrderApprovalSteps.Accounting | OrderApprovalSteps.TechnicalManager | OrderApprovalSteps.Supervisor,
                DisplayOrder = 1,
                CreatedDate = DateTime.Now
            },
            new WebProductItem
            {
                WebProductId = dedicatedServer.Id,
                Title = "سرور اختصاصی E5",
                TitleEn = "Dedicated Server E5",
                Slug = "dedicated-e5",
                SKU = "DED-E5",
                Description = "Intel Xeon E5، 16 هسته، 64GB RAM، 4×1TB SSD RAID10، ترافیک نامحدود، 1Gbps",
                BasePrice = 6500000,
                Price = 6500000,
                Stock = 3,
                IsActive = true,
                IsFeatured = false,
                Currency = "تومان",
                ServiceDurationDays = 30,
                ActivationMode = ServiceActivationMode.Manual,
                RequiredApprovalSteps = OrderApprovalSteps.Accounting | OrderApprovalSteps.TechnicalManager | OrderApprovalSteps.Supervisor,
                DisplayOrder = 2,
                CreatedDate = DateTime.Now
            },
        });

        // ═══════════════════════════════════════════════════════════════════════
        // آیتم‌های دامین
        // ═══════════════════════════════════════════════════════════════════════
        var domain = products.First(p => p.Slug == "domain-registration");
        items.AddRange(new[]
        {
            new WebProductItem
            {
                WebProductId = domain.Id,
                Title = "دامین .ir",
                TitleEn = "Domain .ir",
                Slug = "domain-ir",
                SKU = "DOM-IR",
                Description = "ثبت دامین ملی ایران با تمدید خودکار",
                BasePrice = 15000,
                Price = 15000,
                Stock = -1,
                IsActive = true,
                IsFeatured = true,
                Currency = "تومان",
                ServiceDurationDays = 365,
                ActivationMode = ServiceActivationMode.Auto,
                DisplayOrder = 1,
                CreatedDate = DateTime.Now
            },
            new WebProductItem
            {
                WebProductId = domain.Id,
                Title = "دامین .com",
                TitleEn = "Domain .com",
                Slug = "domain-com",
                SKU = "DOM-COM",
                Description = "ثبت دامین بین‌المللی .com",
                BasePrice = 450000,
                Price = 450000,
                Stock = -1,
                IsActive = true,
                IsFeatured = true,
                Currency = "تومان",
                ServiceDurationDays = 365,
                ActivationMode = ServiceActivationMode.Auto,
                DisplayOrder = 2,
                CreatedDate = DateTime.Now
            },
            new WebProductItem
            {
                WebProductId = domain.Id,
                Title = "دامین .net",
                TitleEn = "Domain .net",
                Slug = "domain-net",
                SKU = "DOM-NET",
                Description = "ثبت دامین بین‌المللی .net",
                BasePrice = 480000,
                Price = 480000,
                Stock = -1,
                IsActive = true,
                IsFeatured = false,
                Currency = "تومان",
                ServiceDurationDays = 365,
                ActivationMode = ServiceActivationMode.Auto,
                DisplayOrder = 3,
                CreatedDate = DateTime.Now
            },
        });

        // ═══════════════════════════════════════════════════════════════════════
        // آیتم‌های SSL
        // ═══════════════════════════════════════════════════════════════════════
        var ssl = products.First(p => p.Slug == "ssl-certificate");
        items.AddRange(new[]
        {
            new WebProductItem
            {
                WebProductId = ssl.Id,
                Title = "SSL رایگان Let's Encrypt",
                TitleEn = "Free Let's Encrypt SSL",
                Slug = "ssl-free-letsencrypt",
                SKU = "SSL-FREE",
                Description = "گواهی SSL رایگان Let's Encrypt - تمدید خودکار هر 90 روز",
                BasePrice = 0,
                Price = 0,
                Stock = -1,
                IsActive = true,
                IsFeatured = true,
                Currency = "تومان",
                ServiceDurationDays = 90,
                ActivationMode = ServiceActivationMode.Auto,
                DisplayOrder = 1,
                CreatedDate = DateTime.Now
            },
            new WebProductItem
            {
                WebProductId = ssl.Id,
                Title = "SSL DV Comodo",
                TitleEn = "Comodo DV SSL",
                Slug = "ssl-dv-comodo",
                SKU = "SSL-DV-COM",
                Description = "گواهی SSL اعتبارسنجی دامنه Comodo/Sectigo",
                BasePrice = 500000,
                Price = 500000,
                Stock = -1,
                IsActive = true,
                IsFeatured = true,
                Currency = "تومان",
                ServiceDurationDays = 365,
                ActivationMode = ServiceActivationMode.Manual,
                DisplayOrder = 2,
                CreatedDate = DateTime.Now
            },
            new WebProductItem
            {
                WebProductId = ssl.Id,
                Title = "SSL Wildcard",
                TitleEn = "Wildcard SSL",
                Slug = "ssl-wildcard",
                SKU = "SSL-WILD",
                Description = "گواهی SSL برای دامنه و تمام ساب‌دامنه‌ها",
                BasePrice = 2500000,
                Price = 2500000,
                Stock = -1,
                IsActive = true,
                IsFeatured = false,
                Currency = "تومان",
                ServiceDurationDays = 365,
                ActivationMode = ServiceActivationMode.Manual,
                RequiredApprovalSteps = OrderApprovalSteps.TechnicalManager,
                DisplayOrder = 3,
                CreatedDate = DateTime.Now
            },
        });

        // ═══════════════════════════════════════════════════════════════════════
        // آیتم‌های CDN
        // ═══════════════════════════════════════════════════════════════════════
        var cdn = products.First(p => p.Slug == "cdn-service");
        items.AddRange(new[]
        {
            new WebProductItem
            {
                WebProductId = cdn.Id,
                Title = "CDN پایه",
                TitleEn = "Basic CDN",
                Slug = "cdn-basic",
                SKU = "CDN-BASIC",
                Description = "100GB ترافیک ماهانه + محافظت DDoS",
                BasePrice = 100000,
                Price = 100000,
                Stock = -1,
                IsActive = true,
                IsFeatured = true,
                Currency = "تومان",
                ServiceDurationDays = 30,
                ActivationMode = ServiceActivationMode.Auto,
                DisplayOrder = 1,
                CreatedDate = DateTime.Now
            },
            new WebProductItem
            {
                WebProductId = cdn.Id,
                Title = "CDN حرفه‌ای",
                TitleEn = "Professional CDN",
                Slug = "cdn-pro",
                SKU = "CDN-PRO",
                Description = "1TB ترافیک ماهانه + محافظت DDoS پیشرفته + WAF",
                BasePrice = 500000,
                Price = 500000,
                Stock = -1,
                IsActive = true,
                IsFeatured = false,
                Currency = "تومان",
                ServiceDurationDays = 30,
                ActivationMode = ServiceActivationMode.Manual,
                DisplayOrder = 2,
                CreatedDate = DateTime.Now
            },
        });

        // ═══════════════════════════════════════════════════════════════════════
        // آیتم‌های VPN
        // ═══════════════════════════════════════════════════════════════════════
        var vpn = products.First(p => p.Slug == "vpn-service");
        items.AddRange(new[]
        {
            new WebProductItem
            {
                WebProductId = vpn.Id,
                Title = "VPN شخصی",
                TitleEn = "Personal VPN",
                Slug = "vpn-personal",
                SKU = "VPN-PER",
                Description = "1 کاربر همزمان، پروتکل‌های متنوع، سرعت نامحدود",
                BasePrice = 50000,
                Price = 50000,
                Stock = -1,
                IsActive = true,
                IsFeatured = true,
                Currency = "تومان",
                ServiceDurationDays = 30,
                ActivationMode = ServiceActivationMode.Auto,
                DisplayOrder = 1,
                CreatedDate = DateTime.Now
            },
            new WebProductItem
            {
                WebProductId = vpn.Id,
                Title = "VPN خانواده",
                TitleEn = "Family VPN",
                Slug = "vpn-family",
                SKU = "VPN-FAM",
                Description = "5 کاربر همزمان، پروتکل‌های متنوع، سرعت نامحدود",
                BasePrice = 150000,
                Price = 150000,
                Stock = -1,
                IsActive = true,
                IsFeatured = true,
                Currency = "تومان",
                ServiceDurationDays = 30,
                ActivationMode = ServiceActivationMode.Auto,
                DisplayOrder = 2,
                CreatedDate = DateTime.Now
            },
        });

        // ═══════════════════════════════════════════════════════════════════════
        // آیتم‌های آنتی ویروس
        // ═══════════════════════════════════════════════════════════════════════
        var antivirus = products.First(p => p.Slug == "antivirus");
        items.AddRange(new[]
        {
            new WebProductItem
            {
                WebProductId = antivirus.Id,
                Title = "Kaspersky 1 دستگاه",
                TitleEn = "Kaspersky 1 Device",
                Slug = "kaspersky-1-device",
                SKU = "AV-KAS-1",
                Description = "لایسنس اصلی Kaspersky برای 1 دستگاه - 1 ساله",
                BasePrice = 250000,
                Price = 250000,
                Stock = -1,
                IsActive = true,
                IsFeatured = true,
                Currency = "تومان",
                ServiceDurationDays = 365,
                ActivationMode = ServiceActivationMode.Auto,
                DisplayOrder = 1,
                CreatedDate = DateTime.Now
            },
            new WebProductItem
            {
                WebProductId = antivirus.Id,
                Title = "ESET NOD32 1 دستگاه",
                TitleEn = "ESET NOD32 1 Device",
                Slug = "eset-1-device",
                SKU = "AV-ESET-1",
                Description = "لایسنس اصلی ESET NOD32 برای 1 دستگاه - 1 ساله",
                BasePrice = 200000,
                Price = 200000,
                Stock = -1,
                IsActive = true,
                IsFeatured = true,
                Currency = "تومان",
                ServiceDurationDays = 365,
                ActivationMode = ServiceActivationMode.Auto,
                DisplayOrder = 2,
                CreatedDate = DateTime.Now
            },
        });

        // ═══════════════════════════════════════════════════════════════════════
        // آیتم‌های لایسنس
        // ═══════════════════════════════════════════════════════════════════════
        var license = products.First(p => p.Slug == "software-license");
        items.AddRange(new[]
        {
            new WebProductItem
            {
                WebProductId = license.Id,
                Title = "لایسنس cPanel Solo",
                TitleEn = "cPanel Solo License",
                Slug = "cpanel-solo-license",
                SKU = "LIC-CPANEL-SOLO",
                Description = "لایسنس cPanel Solo برای 1 اکانت",
                BasePrice = 400000,
                Price = 400000,
                Stock = -1,
                IsActive = true,
                IsFeatured = true,
                Currency = "تومان",
                ServiceDurationDays = 30,
                ActivationMode = ServiceActivationMode.Manual,
                RequiredApprovalSteps = OrderApprovalSteps.TechnicalManager,
                DisplayOrder = 1,
                CreatedDate = DateTime.Now
            },
            new WebProductItem
            {
                WebProductId = license.Id,
                Title = "لایسنس cPanel Admin",
                TitleEn = "cPanel Admin License",
                Slug = "cpanel-admin-license",
                SKU = "LIC-CPANEL-ADMIN",
                Description = "لایسنس cPanel Admin برای 5 اکانت",
                BasePrice = 600000,
                Price = 600000,
                Stock = -1,
                IsActive = true,
                IsFeatured = true,
                Currency = "تومان",
                ServiceDurationDays = 30,
                ActivationMode = ServiceActivationMode.Manual,
                RequiredApprovalSteps = OrderApprovalSteps.TechnicalManager,
                DisplayOrder = 2,
                CreatedDate = DateTime.Now
            },
            new WebProductItem
            {
                WebProductId = license.Id,
                Title = "لایسنس WHMCS",
                TitleEn = "WHMCS License",
                Slug = "whmcs-license",
                SKU = "LIC-WHMCS",
                Description = "لایسنس WHMCS برای مدیریت هاستینگ",
                BasePrice = 800000,
                Price = 800000,
                Stock = -1,
                IsActive = true,
                IsFeatured = false,
                Currency = "تومان",
                ServiceDurationDays = 30,
                ActivationMode = ServiceActivationMode.Manual,
                RequiredApprovalSteps = OrderApprovalSteps.TechnicalManager,
                DisplayOrder = 3,
                CreatedDate = DateTime.Now
            },
            new WebProductItem
            {
                WebProductId = license.Id,
                Title = "لایسنس CloudLinux",
                TitleEn = "CloudLinux License",
                Slug = "cloudlinux-license",
                SKU = "LIC-CLOUDLINUX",
                Description = "لایسنس CloudLinux برای سرور",
                BasePrice = 500000,
                Price = 500000,
                Stock = -1,
                IsActive = true,
                IsFeatured = false,
                Currency = "تومان",
                ServiceDurationDays = 30,
                ActivationMode = ServiceActivationMode.Manual,
                RequiredApprovalSteps = OrderApprovalSteps.TechnicalManager,
                DisplayOrder = 4,
                CreatedDate = DateTime.Now
            },
            new WebProductItem
            {
                WebProductId = license.Id,
                Title = "لایسنس LiteSpeed",
                TitleEn = "LiteSpeed License",
                Slug = "litespeed-license",
                SKU = "LIC-LITESPEED",
                Description = "لایسنس LiteSpeed Web Server",
                BasePrice = 450000,
                Price = 450000,
                Stock = -1,
                IsActive = true,
                IsFeatured = false,
                Currency = "تومان",
                ServiceDurationDays = 30,
                ActivationMode = ServiceActivationMode.Manual,
                RequiredApprovalSteps = OrderApprovalSteps.TechnicalManager,
                DisplayOrder = 5,
                CreatedDate = DateTime.Now
            },
        });

        await _context.WebProductItems.AddRangeAsync(items);
        await _context.SaveChangesAsync();
        return items;
    }

    /// <summary>
    /// حذف تمام داده‌های محصولات
    /// </summary>
    public async Task<SeedResult> ClearAllProductDataAsync()
    {
        var result = new SeedResult();

        try
        {
            // حذف به ترتیب وابستگی
            _context.WebProductItemAttributeValues.RemoveRange(_context.WebProductItemAttributeValues);
            _context.WebProductItems.RemoveRange(_context.WebProductItems);
            _context.WebProductAttributeMaps.RemoveRange(_context.WebProductAttributeMaps);
            _context.WebProductAttributeOptions.RemoveRange(_context.WebProductAttributeOptions);
            _context.WebProductAttributes.RemoveRange(_context.WebProductAttributes);
            _context.WebProducts.RemoveRange(_context.WebProducts);

            await _context.SaveChangesAsync();

            result.Success = true;
            result.Message = "تمام داده‌های محصولات با موفقیت حذف شد";
        }
        catch (Exception ex)
        {
            result.Success = false;
            result.Message = $"خطا در حذف داده‌ها: {ex.Message}";
        }

        return result;
    }
}

/// <summary>
/// نتیجه عملیات Seed
/// </summary>
public class SeedResult
{
    public bool Success { get; set; }
    public string Message { get; set; } = "";
    public int ProductsCreated { get; set; }
    public int ProductItemsCreated { get; set; }
    public int AttributesCreated { get; set; }
}
