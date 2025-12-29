using ResnaWebServices.CommonLayer.Entities;

namespace ResnaWebServices.DataLayer.Entities;

/// <summary>
/// موجودیت سبد خرید
/// </summary>
public class WebCart : BaseEntity
{
    /// <summary>
    /// شناسه کاربر
    /// </summary>
    public int UserId { get; set; }

    /// <summary>
    /// شناسه کد تخفیف اعمال شده
    /// </summary>
    public int? DiscountId { get; set; }

    /// <summary>
    /// کد تخفیف وارد شده
    /// </summary>
    public string? DiscountCode { get; set; }

    /// <summary>
    /// مبلغ تخفیف کد تخفیف
    /// </summary>
    public decimal DiscountAmount { get; set; }

    /// <summary>
    /// جمع کل قبل از تخفیف
    /// </summary>
    public decimal SubTotal { get; set; }

    /// <summary>
    /// جمع کل تخفیف‌های پلکانی
    /// </summary>
    public decimal TierDiscountTotal { get; set; }

    /// <summary>
    /// جمع کل نهایی
    /// </summary>
    public decimal Total { get; set; }

    /// <summary>
    /// آیا سبد فعال است
    /// </summary>
    public bool IsActive { get; set; } = true;

    /// <summary>
    /// توضیحات
    /// </summary>
    public string? Notes { get; set; }

    #region روابط

    /// <summary>
    /// کاربر صاحب سبد
    /// </summary>
    public virtual User? User { get; set; }

    /// <summary>
    /// کد تخفیف
    /// </summary>
    public virtual WebDiscount? Discount { get; set; }

    /// <summary>
    /// آیتم‌های سبد خرید
    /// </summary>
    public virtual ICollection<WebCartItem> Items { get; set; } = new List<WebCartItem>();

    #endregion
}
