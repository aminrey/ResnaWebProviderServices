using ResnaWebServices.CommonLayer.Entities;

namespace ResnaWebServices.DataLayer.Entities;

/// <summary>
/// تصاویر محصولات
/// </summary>
public class WebProductImage : BaseEntity
{
    /// <summary>
    /// شناسه محصول پایه (nullable)
    /// </summary>
    public int? ProductId { get; set; }

    /// <summary>
    /// شناسه آیتم محصول (nullable)
    /// </summary>
    public int? ProductItemId { get; set; }

    /// <summary>
    /// مسیر عکس
    /// </summary>
    public required string ImagePath { get; set; }

    /// <summary>
    /// عنوان عکس
    /// </summary>
    public string? ImageTitle { get; set; }

    /// <summary>
    /// آیا عکس اصلی است؟
    /// </summary>
    public bool IsPrimary { get; set; }

    /// <summary>
    /// ترتیب نمایش
    /// </summary>
    public int DisplayOrder { get; set; }

    /// <summary>
    /// محصول پایه
    /// </summary>
    public virtual WebProduct? Product { get; set; }

    /// <summary>
    /// آیتم محصول
    /// </summary>
    public virtual WebProductItem? ProductItem { get; set; }
}
