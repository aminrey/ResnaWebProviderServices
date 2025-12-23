using ResnaWebServices.CommonLayer.Entities;

namespace ResnaWebServices.DataLayer.Entities;

/// <summary>
/// محدوده اعمال تخفیف
/// </summary>
public class WebDiscountScope : BaseEntity
{
    /// <summary>
    /// شناسه تخفیف
    /// </summary>
    public int DiscountId { get; set; }

    /// <summary>
    /// شناسه نوع محدوده
    /// </summary>
    public int ScopeTypeId { get; set; }

    /// <summary>
    /// شناسه موجودیت (محصول، دسته یا آیتم محصول)
    /// null = همه محصولات
    /// </summary>
    public int? EntityId { get; set; }

    /// <summary>
    /// تخفیف
    /// </summary>
    public virtual WebDiscount Discount { get; set; } = null!;

    /// <summary>
    /// نوع محدوده
    /// </summary>
    public virtual WebDiscountScopeType ScopeType { get; set; } = null!;
}
