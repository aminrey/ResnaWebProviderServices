using ResnaWebServices.DataLayer.Context;
using ResnaWebServices.DataLayer.Entities;

namespace ResnaWebServices.DataLayer.Services.Seeding;

/// <summary>
/// سرویس انتساب ویژگی‌ها به محصولات
/// </summary>
public class AttributeMapSeeder
{
    private readonly ApplicationDbContext _context;

    public AttributeMapSeeder(ApplicationDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// ایجاد نقشه ویژگی‌ها به محصولات
    /// </summary>
    public async Task SeedAsync(List<WebProduct> products, List<WebProductAttribute> attributes)
    {
        var maps = new List<WebProductAttributeMap>();

        // دسترسی به ویژگی‌ها با نام انگلیسی
        var attrs = new AttributeHelper(attributes);

        // هاست لینوکس
        maps.AddRange(CreateHostingMaps(products.First(p => p.Slug == "linux-hosting"), attrs));

        // هاست ویندوز
        maps.AddRange(CreateHostingMaps(products.First(p => p.Slug == "windows-hosting"), attrs));

        // سرور مجازی لینوکس
        maps.AddRange(CreateVpsMaps(products.First(p => p.Slug == "linux-vps"), attrs));

        // سرور مجازی ویندوز
        maps.AddRange(CreateVpsMaps(products.First(p => p.Slug == "windows-vps"), attrs));

        // سرور اختصاصی
        maps.AddRange(CreateDedicatedServerMaps(products.First(p => p.Slug == "dedicated-server"), attrs));

        // دامین
        maps.AddRange(CreateDomainMaps(products.First(p => p.Slug == "domain-registration"), attrs));

        // SSL
        maps.AddRange(CreateSslMaps(products.First(p => p.Slug == "ssl-certificate"), attrs));

        // CDN
        maps.AddRange(CreateCdnMaps(products.First(p => p.Slug == "cdn-service"), attrs));

        // VPN
        maps.AddRange(CreateVpnMaps(products.First(p => p.Slug == "vpn-service"), attrs));

        // آنتی ویروس
        maps.AddRange(CreateAntivirusMaps(products.First(p => p.Slug == "antivirus"), attrs));

        // لایسنس
        maps.AddRange(CreateLicenseMaps(products.First(p => p.Slug == "software-license"), attrs));

        // خدمات ابری
        maps.AddRange(CreateCloudMaps(products.First(p => p.Slug == "cloud-services"), attrs));

        // متفرقه
        maps.AddRange(CreateMiscMaps(products.First(p => p.Slug == "miscellaneous"), attrs));

        await _context.WebProductAttributeMaps.AddRangeAsync(maps);
        await _context.SaveChangesAsync();
    }

    #region Hosting Maps

    private List<WebProductAttributeMap> CreateHostingMaps(WebProduct product, AttributeHelper attrs)
    {
        return new List<WebProductAttributeMap>
        {
            CreateMap(product, attrs.Duration, true, 1),
            CreateMap(product, attrs.DiskSpace, true, 2),
            CreateMap(product, attrs.DiskType, true, 3),
            CreateMap(product, attrs.Bandwidth, true, 4),
            CreateMap(product, attrs.Ram, false, 5),
            CreateMap(product, attrs.CpuCores, false, 6),
            CreateMap(product, attrs.OperatingSystem, true, 7),
            CreateMap(product, attrs.ControlPanel, true, 8),
            CreateMap(product, attrs.Websites, true, 9),
            CreateMap(product, attrs.Emails, true, 10),
            CreateMap(product, attrs.Databases, true, 11),
            CreateMap(product, attrs.Location, true, 12),
            CreateMap(product, attrs.Backup, false, 13),
        };
    }

    #endregion

    #region VPS Maps

    private List<WebProductAttributeMap> CreateVpsMaps(WebProduct product, AttributeHelper attrs)
    {
        return new List<WebProductAttributeMap>
        {
            CreateMap(product, attrs.Duration, true, 1),
            CreateMap(product, attrs.Ram, true, 2),
            CreateMap(product, attrs.CpuCores, true, 3),
            CreateMap(product, attrs.DiskSpace, true, 4),
            CreateMap(product, attrs.DiskType, true, 5),
            CreateMap(product, attrs.Bandwidth, true, 6),
            CreateMap(product, attrs.OperatingSystem, true, 7),
            CreateMap(product, attrs.Location, true, 8),
            CreateMap(product, attrs.DedicatedIp, false, 9),
            CreateMap(product, attrs.NetworkPort, false, 10),
            CreateMap(product, attrs.Backup, false, 11),
        };
    }

    #endregion

    #region Dedicated Server Maps

    private List<WebProductAttributeMap> CreateDedicatedServerMaps(WebProduct product, AttributeHelper attrs)
    {
        return new List<WebProductAttributeMap>
        {
            CreateMap(product, attrs.Duration, true, 1),
            CreateMap(product, attrs.ProcessorType, true, 2),
            CreateMap(product, attrs.CpuCores, true, 3),
            CreateMap(product, attrs.Ram, true, 4),
            CreateMap(product, attrs.DiskSpace, true, 5),
            CreateMap(product, attrs.DiskType, true, 6),
            CreateMap(product, attrs.Raid, true, 7),
            CreateMap(product, attrs.Bandwidth, true, 8),
            CreateMap(product, attrs.NetworkPort, true, 9),
            CreateMap(product, attrs.OperatingSystem, true, 10),
            CreateMap(product, attrs.Location, true, 11),
            CreateMap(product, attrs.DedicatedIp, true, 12),
            CreateMap(product, attrs.Backup, false, 13),
        };
    }

    #endregion

    #region Domain Maps

    private List<WebProductAttributeMap> CreateDomainMaps(WebProduct product, AttributeHelper attrs)
    {
        return new List<WebProductAttributeMap>
        {
            CreateMap(product, attrs.Duration, true, 1),
            CreateMap(product, attrs.DomainExtension, true, 2),
        };
    }

    #endregion

    #region SSL Maps

    private List<WebProductAttributeMap> CreateSslMaps(WebProduct product, AttributeHelper attrs)
    {
        return new List<WebProductAttributeMap>
        {
            CreateMap(product, attrs.Duration, true, 1),
            CreateMap(product, attrs.SslType, true, 2),
            CreateMap(product, attrs.SslBrand, true, 3),
        };
    }

    #endregion

    #region CDN Maps

    private List<WebProductAttributeMap> CreateCdnMaps(WebProduct product, AttributeHelper attrs)
    {
        return new List<WebProductAttributeMap>
        {
            CreateMap(product, attrs.Duration, true, 1),
            CreateMap(product, attrs.CdnTraffic, true, 2),
        };
    }

    #endregion

    #region VPN Maps

    private List<WebProductAttributeMap> CreateVpnMaps(WebProduct product, AttributeHelper attrs)
    {
        return new List<WebProductAttributeMap>
        {
            CreateMap(product, attrs.Duration, true, 1),
            CreateMap(product, attrs.VpnUsers, true, 2),
            CreateMap(product, attrs.VpnProtocol, true, 3),
            CreateMap(product, attrs.Location, true, 4),
        };
    }

    #endregion

    #region Antivirus Maps

    private List<WebProductAttributeMap> CreateAntivirusMaps(WebProduct product, AttributeHelper attrs)
    {
        return new List<WebProductAttributeMap>
        {
            CreateMap(product, attrs.Duration, true, 1),
            CreateMap(product, attrs.AntivirusBrand, true, 2),
            CreateMap(product, attrs.Devices, true, 3),
        };
    }

    #endregion

    #region License Maps

    private List<WebProductAttributeMap> CreateLicenseMaps(WebProduct product, AttributeHelper attrs)
    {
        return new List<WebProductAttributeMap>
        {
            CreateMap(product, attrs.Duration, true, 1),
            CreateMap(product, attrs.Software, true, 2),
            CreateMap(product, attrs.LicenseType, true, 3),
        };
    }

    #endregion

    #region Cloud Maps

    private List<WebProductAttributeMap> CreateCloudMaps(WebProduct product, AttributeHelper attrs)
    {
        return new List<WebProductAttributeMap>
        {
            CreateMap(product, attrs.Duration, true, 1),
            CreateMap(product, attrs.DiskSpace, false, 2),
            CreateMap(product, attrs.Bandwidth, false, 3),
        };
    }

    #endregion

    #region Misc Maps

    private List<WebProductAttributeMap> CreateMiscMaps(WebProduct product, AttributeHelper attrs)
    {
        return new List<WebProductAttributeMap>
        {
            CreateMap(product, attrs.Duration, false, 1),
        };
    }

    #endregion

    #region Helper

    private WebProductAttributeMap CreateMap(WebProduct product, WebProductAttribute attribute, bool isRequired, int order)
    {
        return new WebProductAttributeMap
        {
            WebProductId = product.Id,
            AttributeId = attribute.Id,
            IsRequired = isRequired,
            DisplayOrder = order,
            CreatedDate = DateTime.Now
        };
    }

    #endregion
}

/// <summary>
/// کلاس کمکی برای دسترسی راحت به ویژگی‌ها
/// </summary>
public class AttributeHelper
{
    private readonly List<WebProductAttribute> _attributes;

    public AttributeHelper(List<WebProductAttribute> attributes)
    {
        _attributes = attributes;
    }

    // ویژگی‌های مشترک
    public WebProductAttribute Duration => Get("Duration");

    // ویژگی‌های سخت‌افزاری
    public WebProductAttribute DiskSpace => Get("Disk Space");
    public WebProductAttribute DiskType => Get("Disk Type");
    public WebProductAttribute Bandwidth => Get("Monthly Bandwidth");
    public WebProductAttribute Ram => Get("RAM");
    public WebProductAttribute CpuCores => Get("CPU Cores");
    public WebProductAttribute ProcessorType => Get("Processor Type");
    public WebProductAttribute OperatingSystem => Get("Operating System");
    public WebProductAttribute ControlPanel => Get("Control Panel");
    public WebProductAttribute Websites => Get("Number of Websites");
    public WebProductAttribute Emails => Get("Email Accounts");
    public WebProductAttribute Databases => Get("Databases");
    public WebProductAttribute Location => Get("Datacenter Location");
    public WebProductAttribute DedicatedIp => Get("Dedicated IPs");

    // ویژگی‌های دامین
    public WebProductAttribute DomainExtension => Get("Domain Extension");

    // ویژگی‌های SSL
    public WebProductAttribute SslType => Get("SSL Type");
    public WebProductAttribute SslBrand => Get("SSL Brand");

    // ویژگی‌های CDN
    public WebProductAttribute CdnTraffic => Get("Monthly CDN Traffic");

    // ویژگی‌های VPN
    public WebProductAttribute VpnUsers => Get("Concurrent Users");
    public WebProductAttribute VpnProtocol => Get("VPN Protocol");

    // ویژگی‌های آنتی ویروس
    public WebProductAttribute Devices => Get("Number of Devices");
    public WebProductAttribute AntivirusBrand => Get("Antivirus Brand");

    // ویژگی‌های لایسنس
    public WebProductAttribute LicenseType => Get("License Type");
    public WebProductAttribute Software => Get("Software");

    // ویژگی‌های اضافی
    public WebProductAttribute Raid => Get("RAID Type");
    public WebProductAttribute NetworkPort => Get("Network Port");
    public WebProductAttribute Backup => Get("Backup");

    private WebProductAttribute Get(string nameEn) => _attributes.First(a => a.NameEn == nameEn);
}
