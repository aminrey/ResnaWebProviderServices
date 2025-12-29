using ResnaWebServices.CommonLayer.Entities;

namespace ResnaWebServices.DataLayer.Entities;

/// <summary>
/// موجودیت آیتم سفارش
/// </summary>
public class WebOrderItem : BaseEntity
{
    /// <summary>
    /// شناسه سفارش
    /// </summary>
    public int OrderId { get; set; }

    /// <summary>
    /// شناسه آیتم محصول
    /// </summary>
    public int ProductItemId { get; set; }

    /// <summary>
    /// عنوان محصول (ذخیره شده برای تاریخچه)
    /// </summary>
    public required string ProductTitle { get; set; }

    /// <summary>
    /// عنوان انگلیسی محصول
    /// </summary>
    public string? ProductTitleEn { get; set; }

    /// <summary>
    /// SKU محصول
    /// </summary>
    public string? ProductSKU { get; set; }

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
    /// قیمت کل قبل از تخفیف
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
    /// تاریخ شروع سرویس
    /// </summary>
    public DateTime? ServiceStartDate { get; set; }

    /// <summary>
    /// تاریخ پایان سرویس
    /// </summary>
    public DateTime? ServiceEndDate { get; set; }

    /// <summary>
    /// توضیحات
    /// </summary>
    public string? Notes { get; set; }

    #region روابط

    /// <summary>
    /// سفارش
    /// </summary>
    public virtual WebOrder? Order { get; set; }

    /// <summary>
    /// آیتم محصول
    /// </summary>
    public virtual WebProductItem? ProductItem { get; set; }

    #endregion
}
