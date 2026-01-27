using ResnaWebServices.CommonLayer.Entities;
using ResnaWebServices.CommonLayer.Enums;

namespace ResnaWebServices.DataLayer.Entities;

/// <summary>
/// موجودیت آیتم محصول (محصول نهایی با ویژگی‌ها)
/// </summary>
public class WebProductItem : BaseEntity
{
    /// <summary>
    /// شناسه محصول پایه
    /// </summary>
    public int WebProductId { get; set; }

    /// <summary>
    /// عنوان فارسی
    /// </summary>
    public required string Title { get; set; }

    /// <summary>
    /// عنوان انگلیسی
    /// </summary>
    public required string TitleEn { get; set; }

    /// <summary>
    /// Slug برای URL
    /// </summary>
    public required string Slug { get; set; }

    /// <summary>
    /// توضیحات فارسی
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// توضیحات انگلیسی
    /// </summary>
    public string? DescriptionEn { get; set; }

    /// <summary>
    /// کد محصول (SKU)
    /// </summary>
    public string? SKU { get; set; }

    /// <summary>
    /// موجودی
    /// </summary>
    public int Stock { get; set; }

    /// <summary>
    /// قیمت پایه (قبل از تخفیف پلکانی)
    /// </summary>
    public decimal? BasePrice { get; set; }

    /// <summary>
    /// درصد تخفیف پلکانی اعمال شده
    /// </summary>
    public decimal? TierDiscountPercent { get; set; }

    /// <summary>
    /// مبلغ تخفیف پلکانی اعمال شده
    /// </summary>
    public decimal? TierDiscountAmount { get; set; }

    /// <summary>
    /// مدت زمان اشتراک (ماه) - برای سازگاری با سیستم قبلی
    /// </summary>
    public int DurationMonths { get; set; } = 1;

    /// <summary>
    /// مدت زمان سرویس به روز
    /// </summary>
    public int ServiceDurationDays { get; set; } = 30;

    /// <summary>
    /// حالت فعال‌سازی سرویس (دستی/خودکار)
    /// </summary>
    public ServiceActivationMode ActivationMode { get; set; } = ServiceActivationMode.Manual;

    /// <summary>
    /// تأخیر فعال‌سازی خودکار (دقیقه) - 0 یعنی فوری
    /// فقط در حالت Auto استفاده می‌شود
    /// </summary>
    public int AutoActivationDelayMinutes { get; set; } = 0;

    /// <summary>
    /// مراحل تأیید مورد نیاز برای حالت دستی (Flags)
    /// فقط در حالت Manual استفاده می‌شود
    /// </summary>
    public OrderApprovalSteps RequiredApprovalSteps { get; set; } = OrderApprovalSteps.None;

    /// <summary>
    /// قیمت نهایی (بعد از تخفیف پلکانی)
    /// </summary>
    public decimal? Price { get; set; }

    /// <summary>
    /// واحد پول
    /// </summary>
    public string? Currency { get; set; }

    /// <summary>
    /// مسیر عکس اصلی
    /// </summary>
    public string? ImagePath { get; set; }

    /// <summary>
    /// آیا فعال است؟
    /// </summary>
    public bool IsActive { get; set; } = true;

    /// <summary>
    /// آیا محصول ویژه است؟
    /// </summary>
    public bool IsFeatured { get; set; }

    /// <summary>
    /// ترتیب نمایش
    /// </summary>
    public int DisplayOrder { get; set; }

    /// <summary>
    /// محصول پایه
    /// </summary>
    public virtual WebProduct WebProduct { get; set; } = null!;

    /// <summary>
    /// مقادیر ویژگی‌های این آیتم
    /// </summary>
    public virtual ICollection<WebProductItemAttributeValue> AttributeValues { get; set; } = new List<WebProductItemAttributeValue>();

    /// <summary>
    /// تصاویر این آیتم
    /// </summary>
    public virtual ICollection<WebProductImage> Images { get; set; } = new List<WebProductImage>();

    /// <summary>
    /// مپینگ‌های پنل سرویس (کدام پنل‌ها می‌توانند این محصول را ارائه دهند)
    /// </summary>
    public virtual ICollection<WebProductItemServicePanel> ServicePanelMappings { get; set; } = new List<WebProductItemServicePanel>();
}
