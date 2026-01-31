using ResnaWebServices.CommonLayer.Enums;
using ResnaWebServices.DataLayer.Context;
using ResnaWebServices.DataLayer.Entities;

namespace ResnaWebServices.DataLayer.Services.Seeding;

/// <summary>
/// سرویس ایجاد آیتم‌های محصول با قیمت
/// </summary>
public class ProductItemSeeder
{
    private readonly ApplicationDbContext _context;

    public ProductItemSeeder(ApplicationDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// ایجاد تمام آیتم‌های محصول
    /// </summary>
    public async Task<List<WebProductItem>> SeedAsync(List<WebProduct> products)
    {
        var items = new List<WebProductItem>();

        // هاست لینوکس
        items.AddRange(CreateLinuxHostingItems(products.First(p => p.Slug == "linux-hosting")));

        // سرور مجازی لینوکس
        items.AddRange(CreateLinuxVpsItems(products.First(p => p.Slug == "linux-vps")));

        // سرور مجازی ویندوز
        items.AddRange(CreateWindowsVpsItems(products.First(p => p.Slug == "windows-vps")));

        // سرور اختصاصی
        items.AddRange(CreateDedicatedServerItems(products.First(p => p.Slug == "dedicated-server")));

        // دامین
        items.AddRange(CreateDomainItems(products.First(p => p.Slug == "domain-registration")));

        // SSL
        items.AddRange(CreateSslItems(products.First(p => p.Slug == "ssl-certificate")));

        // CDN
        items.AddRange(CreateCdnItems(products.First(p => p.Slug == "cdn-service")));

        // VPN
        items.AddRange(CreateVpnItems(products.First(p => p.Slug == "vpn-service")));

        // آنتی ویروس
        items.AddRange(CreateAntivirusItems(products.First(p => p.Slug == "antivirus")));

        // لایسنس
        items.AddRange(CreateLicenseItems(products.First(p => p.Slug == "software-license")));

        await _context.WebProductItems.AddRangeAsync(items);
        await _context.SaveChangesAsync();

        return items;
    }

    #region Linux Hosting Items

    private List<WebProductItem> CreateLinuxHostingItems(WebProduct product)
    {
        return new List<WebProductItem>
        {
            new()
            {
                WebProductId = product.Id,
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
            new()
            {
                WebProductId = product.Id,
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
            new()
            {
                WebProductId = product.Id,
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
            new()
            {
                WebProductId = product.Id,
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
        };
    }

    #endregion

    #region Linux VPS Items

    private List<WebProductItem> CreateLinuxVpsItems(WebProduct product)
    {
        return new List<WebProductItem>
        {
            new()
            {
                WebProductId = product.Id,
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
            new()
            {
                WebProductId = product.Id,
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
            new()
            {
                WebProductId = product.Id,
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
        };
    }

    #endregion

    #region Windows VPS Items

    private List<WebProductItem> CreateWindowsVpsItems(WebProduct product)
    {
        return new List<WebProductItem>
        {
            new()
            {
                WebProductId = product.Id,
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
            new()
            {
                WebProductId = product.Id,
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
        };
    }

    #endregion

    #region Dedicated Server Items

    private List<WebProductItem> CreateDedicatedServerItems(WebProduct product)
    {
        return new List<WebProductItem>
        {
            new()
            {
                WebProductId = product.Id,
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
            new()
            {
                WebProductId = product.Id,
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
        };
    }

    #endregion

    #region Domain Items

    private List<WebProductItem> CreateDomainItems(WebProduct product)
    {
        return new List<WebProductItem>
        {
            new()
            {
                WebProductId = product.Id,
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
            new()
            {
                WebProductId = product.Id,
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
            new()
            {
                WebProductId = product.Id,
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
        };
    }

    #endregion

    #region SSL Items

    private List<WebProductItem> CreateSslItems(WebProduct product)
    {
        return new List<WebProductItem>
        {
            new()
            {
                WebProductId = product.Id,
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
            new()
            {
                WebProductId = product.Id,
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
            new()
            {
                WebProductId = product.Id,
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
        };
    }

    #endregion

    #region CDN Items

    private List<WebProductItem> CreateCdnItems(WebProduct product)
    {
        return new List<WebProductItem>
        {
            new()
            {
                WebProductId = product.Id,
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
            new()
            {
                WebProductId = product.Id,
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
        };
    }

    #endregion

    #region VPN Items

    private List<WebProductItem> CreateVpnItems(WebProduct product)
    {
        return new List<WebProductItem>
        {
            new()
            {
                WebProductId = product.Id,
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
            new()
            {
                WebProductId = product.Id,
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
        };
    }

    #endregion

    #region Antivirus Items

    private List<WebProductItem> CreateAntivirusItems(WebProduct product)
    {
        return new List<WebProductItem>
        {
            new()
            {
                WebProductId = product.Id,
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
            new()
            {
                WebProductId = product.Id,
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
        };
    }

    #endregion

    #region License Items

    private List<WebProductItem> CreateLicenseItems(WebProduct product)
    {
        return new List<WebProductItem>
        {
            new()
            {
                WebProductId = product.Id,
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
            new()
            {
                WebProductId = product.Id,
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
            new()
            {
                WebProductId = product.Id,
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
            new()
            {
                WebProductId = product.Id,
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
            new()
            {
                WebProductId = product.Id,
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
        };
    }

    #endregion
}
