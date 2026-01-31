using ResnaWebServices.CommonLayer.Enums;
using ResnaWebServices.DataLayer.Context;
using ResnaWebServices.DataLayer.Entities;

namespace ResnaWebServices.DataLayer.Services.Seeding;

/// <summary>
/// سرویس ایجاد ویژگی‌های پیش‌فرض محصولات
/// </summary>
public class AttributeSeeder
{
    private readonly ApplicationDbContext _context;

    public AttributeSeeder(ApplicationDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// ایجاد تمام ویژگی‌های پیش‌فرض
    /// </summary>
    public async Task<List<WebProductAttribute>> SeedAsync()
    {
        var attributes = new List<WebProductAttribute>();

        // ویژگی‌های مشترک
        attributes.Add(CreateDurationAttribute());

        // ویژگی‌های سخت‌افزاری
        attributes.Add(CreateDiskSpaceAttribute());
        attributes.Add(CreateDiskTypeAttribute());
        attributes.Add(CreateBandwidthAttribute());
        attributes.Add(CreateRamAttribute());
        attributes.Add(CreateCpuCoresAttribute());
        attributes.Add(CreateProcessorTypeAttribute());
        attributes.Add(CreateOperatingSystemAttribute());
        attributes.Add(CreateControlPanelAttribute());
        attributes.Add(CreateWebsitesAttribute());
        attributes.Add(CreateEmailsAttribute());
        attributes.Add(CreateDatabasesAttribute());
        attributes.Add(CreateLocationAttribute());
        attributes.Add(CreateDedicatedIpAttribute());

        // ویژگی‌های دامین
        attributes.Add(CreateDomainExtensionAttribute());

        // ویژگی‌های SSL
        attributes.Add(CreateSslTypeAttribute());
        attributes.Add(CreateSslBrandAttribute());

        // ویژگی‌های CDN
        attributes.Add(CreateCdnTrafficAttribute());

        // ویژگی‌های VPN
        attributes.Add(CreateVpnUsersAttribute());
        attributes.Add(CreateVpnProtocolAttribute());

        // ویژگی‌های آنتی ویروس
        attributes.Add(CreateDevicesAttribute());
        attributes.Add(CreateAntivirusBrandAttribute());

        // ویژگی‌های لایسنس
        attributes.Add(CreateLicenseTypeAttribute());
        attributes.Add(CreateSoftwareAttribute());

        // ویژگی‌های اضافی
        attributes.Add(CreateRaidAttribute());
        attributes.Add(CreateNetworkPortAttribute());
        attributes.Add(CreateBackupAttribute());

        await _context.WebProductAttributes.AddRangeAsync(attributes);
        await _context.SaveChangesAsync();

        return attributes;
    }

    #region ویژگی‌های مشترک

    private WebProductAttribute CreateDurationAttribute() => new()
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
    };

    #endregion

    #region ویژگی‌های سخت‌افزاری

    private WebProductAttribute CreateDiskSpaceAttribute() => new()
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
    };

    private WebProductAttribute CreateDiskTypeAttribute() => new()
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
    };

    private WebProductAttribute CreateBandwidthAttribute() => new()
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
    };

    private WebProductAttribute CreateRamAttribute() => new()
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
    };

    private WebProductAttribute CreateCpuCoresAttribute() => new()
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
    };

    private WebProductAttribute CreateProcessorTypeAttribute() => new()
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
    };

    private WebProductAttribute CreateOperatingSystemAttribute() => new()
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
    };

    private WebProductAttribute CreateControlPanelAttribute() => new()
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
    };

    private WebProductAttribute CreateWebsitesAttribute() => new()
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
    };

    private WebProductAttribute CreateEmailsAttribute() => new()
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
    };

    private WebProductAttribute CreateDatabasesAttribute() => new()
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
    };

    private WebProductAttribute CreateLocationAttribute() => new()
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
    };

    private WebProductAttribute CreateDedicatedIpAttribute() => new()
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
    };

    #endregion

    #region ویژگی‌های دامین

    private WebProductAttribute CreateDomainExtensionAttribute() => new()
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
    };

    #endregion

    #region ویژگی‌های SSL

    private WebProductAttribute CreateSslTypeAttribute() => new()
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
    };

    private WebProductAttribute CreateSslBrandAttribute() => new()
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
    };

    #endregion

    #region ویژگی‌های CDN

    private WebProductAttribute CreateCdnTrafficAttribute() => new()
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
    };

    #endregion

    #region ویژگی‌های VPN

    private WebProductAttribute CreateVpnUsersAttribute() => new()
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
    };

    private WebProductAttribute CreateVpnProtocolAttribute() => new()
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
    };

    #endregion

    #region ویژگی‌های آنتی ویروس

    private WebProductAttribute CreateDevicesAttribute() => new()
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
    };

    private WebProductAttribute CreateAntivirusBrandAttribute() => new()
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
    };

    #endregion

    #region ویژگی‌های لایسنس

    private WebProductAttribute CreateLicenseTypeAttribute() => new()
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
    };

    private WebProductAttribute CreateSoftwareAttribute() => new()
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
    };

    #endregion

    #region ویژگی‌های اضافی

    private WebProductAttribute CreateRaidAttribute() => new()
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
    };

    private WebProductAttribute CreateNetworkPortAttribute() => new()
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
    };

    private WebProductAttribute CreateBackupAttribute() => new()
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
    };

    #endregion
}
