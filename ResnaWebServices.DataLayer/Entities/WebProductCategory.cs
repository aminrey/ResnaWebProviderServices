using ResnaWebServices.CommonLayer.Entities;

namespace ResnaWebServices.DataLayer.Entities;

/// <summary>
/// دسته‌بندی محصولات
/// </summary>
public class WebProductCategory : BaseEntity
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
    /// Slug برای URL
    /// </summary>
    public required string Slug { get; set; }

    /// <summary>
    /// شناسه دسته والد (برای سلسله‌مراتب)
    /// </summary>
    public int? ParentId { get; set; }

    /// <summary>
    /// توضیحات فارسی
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// توضیحات انگلیسی
    /// </summary>
    public string? DescriptionEn { get; set; }

    /// <summary>
    /// مسیر تصویر
    /// </summary>
    public string? ImagePath { get; set; }

    /// <summary>
    /// کلاس آیکون (مثلاً fa fa-server)
    /// </summary>
    public string? IconClass { get; set; }

    /// <summary>
    /// رنگ آیکون (مثلاً text-primary)
    /// </summary>
    public string? ColorClass { get; set; }

    /// <summary>
    /// ترتیب نمایش
    /// </summary>
    public int DisplayOrder { get; set; }

    /// <summary>
    /// آیا فعال است؟
    /// </summary>
    public bool IsActive { get; set; } = true;

    /// <summary>
    /// دسته والد
    /// </summary>
    public virtual WebProductCategory? Parent { get; set; }

    /// <summary>
    /// زیردسته‌ها
    /// </summary>
    public virtual ICollection<WebProductCategory> Children { get; set; } = new List<WebProductCategory>();

    /// <summary>
    /// محصولات این دسته
    /// </summary>
    public virtual ICollection<WebProduct> Products { get; set; } = new List<WebProduct>();

    /// <summary>
    /// تخفیف‌های پلکانی این دسته
    /// </summary>
    public virtual ICollection<WebPricingTier> PricingTiers { get; set; } = new List<WebPricingTier>();
}
