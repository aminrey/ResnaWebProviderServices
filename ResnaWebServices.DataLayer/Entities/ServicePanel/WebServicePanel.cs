using ResnaWebServices.CommonLayer.Entities;

namespace ResnaWebServices.DataLayer.Entities;

/// <summary>
/// پنل سرویس (نمونه سرور/پنل - هر سرور WHM یا Proxmox یک رکورد)
/// </summary>
public class WebServicePanel : BaseEntity
{
    /// <summary>
    /// شناسه نوع پنل سرویس
    /// </summary>
    public int TypeId { get; set; }

    /// <summary>
    /// نام یکتا (WHM-IR-1, Proxmox-DE-1)
    /// </summary>
    public required string Name { get; set; }

    /// <summary>
    /// نام نمایشی
    /// </summary>
    public required string DisplayName { get; set; }

    /// <summary>
    /// توضیحات
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// آدرس سرور (hostname یا IP)
    /// </summary>
    public string? Host { get; set; }

    /// <summary>
    /// پورت اتصال
    /// </summary>
    public int Port { get; set; } = 2087;

    /// <summary>
    /// استفاده از SSL
    /// </summary>
    public bool UseSsl { get; set; } = true;

    /// <summary>
    /// URL پایه API (در صورت متفاوت بودن)
    /// </summary>
    public string? ApiBaseUrl { get; set; }

    #region ورود مستقیم مشتری

    /// <summary>
    /// الگوی URL ورود مستقیم مشتری (حاوی {username} و {token})
    /// مثال: https://panel.example.com/login?user={username}&token={token}
    /// </summary>
    public string? CustomerDirectLoginUrlTemplate { get; set; }

    /// <summary>
    /// آیا ورود مستقیم فعال است؟
    /// </summary>
    public bool EnableDirectLogin { get; set; } = false;

    /// <summary>
    /// URL پنل مشتری (برای ورود معمولی با نام کاربری و رمز)
    /// </summary>
    public string? CustomerPanelUrl { get; set; }

    #endregion

    #region ظرفیت

    /// <summary>
    /// حداکثر ظرفیت (تعداد سرویس)
    /// </summary>
    public int MaxCapacity { get; set; }

    /// <summary>
    /// ظرفیت استفاده شده
    /// </summary>
    public int UsedCapacity { get; set; }

    /// <summary>
    /// ظرفیت رزرو شده (در حال Provision)
    /// </summary>
    public int ReservedCapacity { get; set; }

    /// <summary>
    /// ظرفیت در دسترس (محاسباتی)
    /// </summary>
    public int AvailableCapacity => MaxCapacity - UsedCapacity - ReservedCapacity;

    /// <summary>
    /// آیا ظرفیت دارد؟
    /// </summary>
    public bool HasCapacity => AvailableCapacity > 0;

    /// <summary>
    /// درصد استفاده از ظرفیت
    /// </summary>
    public decimal UsagePercent => MaxCapacity > 0 ? Math.Round((decimal)UsedCapacity / MaxCapacity * 100, 2) : 0;

    /// <summary>
    /// آستانه هشدار ظرفیت (درصد)
    /// </summary>
    public int CapacityWarningThreshold { get; set; } = 80;

    #endregion

    #region تنظیمات

    /// <summary>
    /// اولویت (عدد بزرگتر = اولویت بالاتر)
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

    /// <summary>
    /// آیا پیش‌فرض است؟
    /// </summary>
    public bool IsDefault { get; set; } = false;

    #endregion

    #region وضعیت سلامت

    /// <summary>
    /// آخرین بررسی سلامت
    /// </summary>
    public DateTime? LastHealthCheck { get; set; }

    /// <summary>
    /// آیا سالم است؟
    /// </summary>
    public bool IsHealthy { get; set; } = true;

    /// <summary>
    /// آخرین پیام خطا
    /// </summary>
    public string? LastError { get; set; }

    /// <summary>
    /// تعداد خطاهای متوالی
    /// </summary>
    public int ConsecutiveFailures { get; set; }

    #endregion

    #region متادیتا

    /// <summary>
    /// اطلاعات اضافی (JSON)
    /// </summary>
    public string? Metadata { get; set; }

    /// <summary>
    /// یادداشت‌های ادمین
    /// </summary>
    public string? AdminNotes { get; set; }

    #endregion

    #region روابط

    /// <summary>
    /// نوع پنل سرویس
    /// </summary>
    public virtual WebServicePanelType Type { get; set; } = null!;

    /// <summary>
    /// اطلاعات احراز هویت
    /// </summary>
    public virtual WebServicePanelCredential? Credential { get; set; }

    /// <summary>
    /// نودهای این Panel (برای Proxmox)
    /// </summary>
    public virtual ICollection<WebServicePanelNode> Nodes { get; set; } = new List<WebServicePanelNode>();

    /// <summary>
    /// مپینگ محصولات
    /// </summary>
    public virtual ICollection<WebProductItemServicePanel> ProductMappings { get; set; } = new List<WebProductItemServicePanel>();

    /// <summary>
    /// سرویس‌های روی این Panel
    /// </summary>
    public virtual ICollection<WebService> Services { get; set; } = new List<WebService>();

    #endregion
}
