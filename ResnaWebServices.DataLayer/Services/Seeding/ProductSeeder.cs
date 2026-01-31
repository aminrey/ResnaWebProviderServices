using ResnaWebServices.CommonLayer.Enums;
using ResnaWebServices.DataLayer.Context;
using ResnaWebServices.DataLayer.Entities;

namespace ResnaWebServices.DataLayer.Services.Seeding;

/// <summary>
/// سرویس ایجاد محصولات پیش‌فرض
/// </summary>
public class ProductSeeder
{
    private readonly ApplicationDbContext _context;

    public ProductSeeder(ApplicationDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// ایجاد تمام محصولات پیش‌فرض
    /// </summary>
    public async Task<List<WebProduct>> SeedAsync()
    {
        var products = new List<WebProduct>
        {
            // هاست
            CreateLinuxHosting(),
            CreateWindowsHosting(),

            // سرور مجازی
            CreateLinuxVps(),
            CreateWindowsVps(),

            // سرور اختصاصی
            CreateDedicatedServer(),

            // دامین
            CreateDomainRegistration(),

            // SSL
            CreateSslCertificate(),

            // CDN
            CreateCdnService(),

            // VPN
            CreateVpnService(),

            // آنتی ویروس
            CreateAntivirus(),

            // لایسنس
            CreateSoftwareLicense(),

            // خدمات ابری
            CreateCloudServices(),

            // متفرقه
            CreateMiscellaneous(),
        };

        await _context.WebProducts.AddRangeAsync(products);
        await _context.SaveChangesAsync();

        return products;
    }

    #region هاست

    private WebProduct CreateLinuxHosting() => new()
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
    };

    private WebProduct CreateWindowsHosting() => new()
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
    };

    #endregion

    #region سرور مجازی

    private WebProduct CreateLinuxVps() => new()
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
    };

    private WebProduct CreateWindowsVps() => new()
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
    };

    #endregion

    #region سرور اختصاصی

    private WebProduct CreateDedicatedServer() => new()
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
    };

    #endregion

    #region دامین

    private WebProduct CreateDomainRegistration() => new()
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
    };

    #endregion

    #region SSL

    private WebProduct CreateSslCertificate() => new()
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
    };

    #endregion

    #region CDN

    private WebProduct CreateCdnService() => new()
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
    };

    #endregion

    #region VPN

    private WebProduct CreateVpnService() => new()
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
    };

    #endregion

    #region آنتی ویروس

    private WebProduct CreateAntivirus() => new()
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
    };

    #endregion

    #region لایسنس

    private WebProduct CreateSoftwareLicense() => new()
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
    };

    #endregion

    #region خدمات ابری

    private WebProduct CreateCloudServices() => new()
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
    };

    #endregion

    #region متفرقه

    private WebProduct CreateMiscellaneous() => new()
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
    };

    #endregion
}
