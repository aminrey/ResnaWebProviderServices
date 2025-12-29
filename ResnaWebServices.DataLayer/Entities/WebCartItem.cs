using ResnaWebServices.CommonLayer.Entities;

namespace ResnaWebServices.DataLayer.Entities;

/// <summary>
/// موجودیت آیتم سبد خرید
/// </summary>
public class WebCartItem : BaseEntity
{
    /// <summary>
    /// شناسه سبد خرید
    /// </summary>
    public int CartId { get; set; }

    /// <summary>
    /// شناسه آیتم محصول
    /// </summary>
    public int ProductItemId { get; set; }

    /// <summary>
    /// تعداد
    /// </summary>
    public int Quantity { get; set; } = 1;

    /// <summary>
    /// مدت زمان (ماه) - برای محصولات اشتراکی
    /// </summary>
    public int DurationMonths { get; set; } = 1;

    /// <summary>
    /// قیمت پایه واحد (ماهانه)
    /// </summary>
    public decimal UnitPrice { get; set; }

    /// <summary>
    /// قیمت کل قبل از تخفیف (UnitPrice × DurationMonths × Quantity)
    /// </summary>
    public decimal SubTotal { get; set; }

    /// <summary>
    /// درصد تخفیف پلکانی
    /// </summary>
    public decimal TierDiscountPercent { get; set; }

    /// <summary>
    /// مبلغ تخفیف پلکانی
    /// </summary>
    public decimal TierDiscountAmount { get; set; }

    /// <summary>
    /// قیمت نهایی آیتم
    /// </summary>
    public decimal Total { get; set; }

    /// <summary>
    /// توضیحات
    /// </summary>
    public string? Notes { get; set; }

    #region روابط

    /// <summary>
    /// سبد خرید
    /// </summary>
    public virtual WebCart? Cart { get; set; }

    /// <summary>
    /// آیتم محصول
    /// </summary>
    public virtual WebProductItem? ProductItem { get; set; }

    #endregion
}
