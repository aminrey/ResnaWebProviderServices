using ResnaWebServices.CommonLayer.Entities;

namespace ResnaWebServices.DataLayer.Entities;

/// <summary>
/// مپینگ محصول به CloudProvider (کدام محصول روی کدام Provider قابل ارائه است)
/// </summary>
public class WebProductItemCloudProvider : BaseEntity
{
    /// <summary>
    /// شناسه آیتم محصول
    /// </summary>
    public int ProductItemId { get; set; }

    /// <summary>
    /// شناسه CloudProvider
    /// </summary>
    public int CloudProviderId { get; set; }

    /// <summary>
    /// نام پکیج در پنل خارجی (برای WHM/cPanel)
    /// </summary>
    public string? PackageName { get; set; }

    /// <summary>
    /// شناسه پلن در پنل خارجی
    /// </summary>
    public string? PlanId { get; set; }

    /// <summary>
    /// شناسه تمپلیت (برای VPS)
    /// </summary>
    public string? TemplateId { get; set; }

    /// <summary>
    /// نام تمپلیت
    /// </summary>
    public string? TemplateName { get; set; }

    /// <summary>
    /// شناسه نود پیش‌فرض (برای Proxmox)
    /// </summary>
    public int? DefaultNodeId { get; set; }

    /// <summary>
    /// مشخصات RAM (مگابایت) - برای VPS
    /// </summary>
    public int? RamMB { get; set; }

    /// <summary>
    /// مشخصات CPU (هسته) - برای VPS
    /// </summary>
    public int? CpuCores { get; set; }

    /// <summary>
    /// مشخصات دیسک (گیگابایت) - برای VPS
    /// </summary>
    public int? DiskGB { get; set; }

    /// <summary>
    /// پهنای باند (گیگابایت) - برای VPS
    /// </summary>
    public int? BandwidthGB { get; set; }

    /// <summary>
    /// اولویت این مپینگ
    /// </summary>
    public int Priority { get; set; } = 0;

    /// <summary>
    /// آیا فعال است؟
    /// </summary>
    public bool IsActive { get; set; } = true;

    /// <summary>
    /// اطلاعات اضافی (JSON)
    /// </summary>
    public string? ExtraData { get; set; }

    #region روابط

    /// <summary>
    /// آیتم محصول
    /// </summary>
    public virtual WebProductItem ProductItem { get; set; } = null!;

    /// <summary>
    /// CloudProvider
    /// </summary>
    public virtual WebCloudProvider CloudProvider { get; set; } = null!;

    /// <summary>
    /// نود پیش‌فرض
    /// </summary>
    public virtual WebCloudProviderNode? DefaultNode { get; set; }

    #endregion
}
