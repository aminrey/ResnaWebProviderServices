using ResnaWebServices.CommonLayer.Entities;
using ResnaWebServices.CommonLayer.Enums;

namespace ResnaWebServices.DataLayer.Entities;

/// <summary>
/// موجودیت محصول پایه
/// </summary>
public class WebProduct : BaseEntity
{
    /// <summary>
    /// نوع محصول (هاست، سرور مجازی، دامین و ...)
    /// </summary>
    public ProductType ProductType { get; set; }

    /// <summary>
    /// شناسه دسته‌بندی
    /// </summary>
    public int? CategoryId { get; set; }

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
    /// مسیر عکس اصلی
    /// </summary>
    public string? ImagePath { get; set; }

    /// <summary>
    /// آیا فعال است؟
    /// </summary>
    public bool IsActive { get; set; } = true;

    /// <summary>
    /// ترتیب نمایش (برای Drag & Drop)
    /// </summary>
    public int DisplayOrder { get; set; }

    /// <summary>
    /// آیتم‌های محصول
    /// </summary>
    public virtual ICollection<WebProductItem> ProductItems { get; set; } = new List<WebProductItem>();

    /// <summary>
    /// نقشه ویژگی‌ها
    /// </summary>
    public virtual ICollection<WebProductAttributeMap> AttributeMaps { get; set; } = new List<WebProductAttributeMap>();

    /// <summary>
    /// تصاویر محصول
    /// </summary>
    public virtual ICollection<WebProductImage> Images { get; set; } = new List<WebProductImage>();

    /// <summary>
    /// دسته‌بندی محصول
    /// </summary>
    public virtual WebProductCategory? Category { get; set; }

    /// <summary>
    /// تخفیف‌های پلکانی این محصول
    /// </summary>
    public virtual ICollection<WebPricingTier> PricingTiers { get; set; } = new List<WebPricingTier>();
}
