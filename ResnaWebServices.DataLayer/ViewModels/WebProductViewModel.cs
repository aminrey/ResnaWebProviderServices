using ResnaWebServices.CommonLayer.Enums;
using ResnaWebServices.CommonLayer.PublicClasses;

namespace ResnaWebServices.DataLayer.ViewModels;

/// <summary>
/// ViewModel برای نمایش محصول پایه
/// </summary>
public class WebProductViewModel
{
    public int Id { get; set; }

    /// <summary>
    /// نوع محصول
    /// </summary>
    public ProductType ProductType { get; set; }

    /// <summary>
    /// نام فارسی نوع محصول
    /// </summary>
    public string ProductTypeName => ProductType switch
    {
        ProductType.Hosting => "هاست",
        ProductType.DedicatedServer => "سرور اختصاصی",
        ProductType.VirtualServer => "سرور مجازی",
        ProductType.Domain => "دامین",
        ProductType.CDN => "CDN",
        ProductType.SSL => "SSL",
        ProductType.CloudServices => "خدمات ابری",
        ProductType.Antivirus => "آنتی ویروس",
        ProductType.VPN => "VPN",
        ProductType.License => "لایسنس",
        ProductType.Miscellaneous => "متفرقه",
        _ => "نامشخص"
    };

    /// <summary>
    /// آیکون نوع محصول
    /// </summary>
    public string ProductTypeIcon => ProductType switch
    {
        ProductType.Hosting => "fa-server",
        ProductType.DedicatedServer => "fa-database",
        ProductType.VirtualServer => "fa-cloud",
        ProductType.Domain => "fa-globe",
        ProductType.CDN => "fa-network-wired",
        ProductType.SSL => "fa-shield-alt",
        ProductType.CloudServices => "fa-cloud-upload-alt",
        ProductType.Antivirus => "fa-virus-slash",
        ProductType.VPN => "fa-user-shield",
        ProductType.License => "fa-key",
        ProductType.Miscellaneous => "fa-ellipsis-h",
        _ => "fa-box"
    };

    /// <summary>
    /// رنگ بج نوع محصول
    /// </summary>
    public string ProductTypeBadgeClass => ProductType switch
    {
        ProductType.Hosting => "bg-primary",
        ProductType.DedicatedServer => "bg-danger",
        ProductType.VirtualServer => "bg-info",
        ProductType.Domain => "bg-success",
        ProductType.CDN => "bg-warning",
        ProductType.SSL => "bg-secondary",
        ProductType.CloudServices => "bg-dark",
        ProductType.Antivirus => "bg-purple",
        ProductType.VPN => "bg-teal",
        ProductType.License => "bg-orange",
        ProductType.Miscellaneous => "bg-gray",
        _ => "bg-light"
    };

    public required string Title { get; set; }
    public required string TitleEn { get; set; }
    public required string Slug { get; set; }
    public string? Description { get; set; }
    public string? DescriptionEn { get; set; }
    public string? ImagePath { get; set; }
    public bool IsActive { get; set; }
    public int DisplayOrder { get; set; }
    public DateTime CreatedDate { get; set; }
    public DateTime? ModifiedDate { get; set; }

    /// <summary>
    /// تعداد آیتم‌های این محصول
    /// </summary>
    public int ItemsCount { get; set; }

    /// <summary>
    /// تعداد ویژگی‌های تعریف شده
    /// </summary>
    public int AttributesCount { get; set; }

    /// <summary>
    /// وضعیت فارسی
    /// </summary>
    public string StatusText => IsActive ? "فعال" : "غیرفعال";

    /// <summary>
    /// تاریخ فارسی
    /// </summary>
    public string CreatedDatePersian => CreatedDate.ToPersianDate();
}
