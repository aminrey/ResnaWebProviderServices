using ResnaWebServices.CommonLayer.Entities;

namespace ResnaWebServices.DataLayer.Entities;

/// <summary>
/// نود داخلی CloudProvider (برای Proxmox و پنل‌های چند نودی)
/// </summary>
public class WebCloudProviderNode : BaseEntity
{
    /// <summary>
    /// شناسه CloudProvider
    /// </summary>
    public int CloudProviderId { get; set; }

    /// <summary>
    /// نام نود
    /// </summary>
    public required string Name { get; set; }

    /// <summary>
    /// نام نمایشی
    /// </summary>
    public string? DisplayName { get; set; }

    /// <summary>
    /// توضیحات
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// شناسه نود در پنل خارجی
    /// </summary>
    public string? ExternalNodeId { get; set; }

    #region مشخصات سخت‌افزاری

    /// <summary>
    /// کل RAM (مگابایت)
    /// </summary>
    public int TotalRamMB { get; set; }

    /// <summary>
    /// RAM استفاده شده (مگابایت)
    /// </summary>
    public int UsedRamMB { get; set; }

    /// <summary>
    /// کل CPU (هسته)
    /// </summary>
    public int TotalCpuCores { get; set; }

    /// <summary>
    /// CPU استفاده شده (هسته)
    /// </summary>
    public int UsedCpuCores { get; set; }

    /// <summary>
    /// کل فضای ذخیره‌سازی (گیگابایت)
    /// </summary>
    public int TotalStorageGB { get; set; }

    /// <summary>
    /// فضای استفاده شده (گیگابایت)
    /// </summary>
    public int UsedStorageGB { get; set; }

    #endregion

    #region ظرفیت

    /// <summary>
    /// حداکثر تعداد VM/Container
    /// </summary>
    public int MaxCapacity { get; set; }

    /// <summary>
    /// تعداد استفاده شده
    /// </summary>
    public int UsedCapacity { get; set; }

    /// <summary>
    /// ظرفیت در دسترس
    /// </summary>
    public int AvailableCapacity => MaxCapacity - UsedCapacity;

    #endregion

    #region تنظیمات

    /// <summary>
    /// اولویت
    /// </summary>
    public int Priority { get; set; } = 0;

    /// <summary>
    /// آیا فعال است؟
    /// </summary>
    public bool IsActive { get; set; } = true;

    /// <summary>
    /// آیا اجازه انتخاب خودکار دارد؟
    /// </summary>
    public bool AllowAutoAssign { get; set; } = true;

    #endregion

    #region وضعیت

    /// <summary>
    /// آخرین همگام‌سازی
    /// </summary>
    public DateTime? LastSyncDate { get; set; }

    /// <summary>
    /// آیا آنلاین است؟
    /// </summary>
    public bool IsOnline { get; set; } = true;

    #endregion

    #region روابط

    /// <summary>
    /// CloudProvider والد
    /// </summary>
    public virtual WebCloudProvider CloudProvider { get; set; } = null!;

    /// <summary>
    /// سرویس‌های روی این نود
    /// </summary>
    public virtual ICollection<WebService> Services { get; set; } = new List<WebService>();

    #endregion
}
