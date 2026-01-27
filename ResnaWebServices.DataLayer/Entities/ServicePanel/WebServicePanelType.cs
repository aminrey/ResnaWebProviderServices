using ResnaWebServices.CommonLayer.Entities;

namespace ResnaWebServices.DataLayer.Entities;

/// <summary>
/// نوع پنل سرویس (WHM، Plesk، Proxmox و ...)
/// </summary>
public class WebServicePanelType : BaseEntity
{
    /// <summary>
    /// کلید یکتا (WHM, Plesk, Proxmox, DirectAdmin, DomainIR, DomainINT, WHMCS, Manual)
    /// </summary>
    public required string Key { get; set; }

    /// <summary>
    /// نام نمایشی
    /// </summary>
    public required string Name { get; set; }

    /// <summary>
    /// نام انگلیسی
    /// </summary>
    public string? NameEn { get; set; }

    /// <summary>
    /// توضیحات
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// آیکون (FontAwesome class)
    /// </summary>
    public string? IconClass { get; set; }

    /// <summary>
    /// رنگ نمایشی (CSS class)
    /// </summary>
    public string? ColorClass { get; set; }

    /// <summary>
    /// آیا نیاز به API دارد؟
    /// </summary>
    public bool RequiresApi { get; set; } = true;

    /// <summary>
    /// آیا از ظرفیت پشتیبانی می‌کند؟
    /// </summary>
    public bool SupportsCapacity { get; set; } = true;

    /// <summary>
    /// ترتیب نمایش
    /// </summary>
    public int DisplayOrder { get; set; }

    /// <summary>
    /// آیا فعال است؟
    /// </summary>
    public bool IsActive { get; set; } = true;

    #region روابط

    /// <summary>
    /// پنل سرویس‌های این نوع
    /// </summary>
    public virtual ICollection<WebServicePanel> ServicePanels { get; set; } = new List<WebServicePanel>();

    #endregion
}

/// <summary>
/// کلیدهای انواع پنل سرویس
/// </summary>
public static class ServicePanelTypeKeys
{
    /// <summary>
    /// cPanel/WHM - برای هاست اشتراکی
    /// </summary>
    public const string WHM = "WHM";

    /// <summary>
    /// Plesk Panel - برای هاست اشتراکی
    /// </summary>
    public const string Plesk = "Plesk";

    /// <summary>
    /// DirectAdmin - برای هاست اشتراکی
    /// </summary>
    public const string DirectAdmin = "DirectAdmin";

    /// <summary>
    /// Proxmox VE - برای سرور مجازی
    /// </summary>
    public const string Proxmox = "Proxmox";

    /// <summary>
    /// VMware vSphere - برای سرور مجازی
    /// </summary>
    public const string VMware = "VMware";

    /// <summary>
    /// ثبت دامنه داخلی
    /// </summary>
    public const string DomainIR = "DomainIR";

    /// <summary>
    /// ثبت دامنه بین‌المللی
    /// </summary>
    public const string DomainINT = "DomainINT";

    /// <summary>
    /// WHMCS - برای سیستم‌های موجود
    /// </summary>
    public const string WHMCS = "WHMCS";

    /// <summary>
    /// دستی - بدون API
    /// </summary>
    public const string Manual = "Manual";
}
