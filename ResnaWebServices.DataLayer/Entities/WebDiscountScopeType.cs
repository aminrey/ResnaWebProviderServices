using ResnaWebServices.CommonLayer.Entities;

namespace ResnaWebServices.DataLayer.Entities;

/// <summary>
/// نوع محدوده اعمال تخفیف
/// </summary>
public class WebDiscountScopeType : BaseEntity
{
    /// <summary>
    /// نام فارسی
    /// </summary>
    public required string Name { get; set; }

    /// <summary>
    /// نام انگلیسی
    /// </summary>
    public required string NameEn { get; set; }

    /// <summary>
    /// کلید یکتا برای استفاده در کد
    /// </summary>
    public required string Key { get; set; }

    /// <summary>
    /// توضیحات
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// آیا فعال است؟
    /// </summary>
    public bool IsActive { get; set; } = true;

    /// <summary>
    /// محدوده‌های تخفیف با این نوع
    /// </summary>
    public virtual ICollection<WebDiscountScope> DiscountScopes { get; set; } = new List<WebDiscountScope>();
}
