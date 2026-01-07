using ResnaWebServices.CommonLayer.Entities;

namespace ResnaWebServices.DataLayer.Entities;

/// <summary>
/// موجودیت سفارش
/// </summary>
public class WebOrder : BaseEntity
{
    /// <summary>
    /// شماره سفارش (یکتا)
    /// </summary>
    public required string OrderNumber { get; set; }

    /// <summary>
    /// شناسه کاربر
    /// </summary>
    public int UserId { get; set; }

    /// <summary>
    /// شناسه وضعیت سفارش
    /// </summary>
    public int StatusId { get; set; }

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
    /// جمع کل نهایی (مبلغ قابل پرداخت)
    /// </summary>
    public decimal Total { get; set; }

    /// <summary>
    /// مبلغ پرداخت شده
    /// </summary>
    public decimal PaidAmount { get; set; }

    /// <summary>
    /// واحد پول
    /// </summary>
    public string Currency { get; set; } = "تومان";

    /// <summary>
    /// تاریخ پرداخت
    /// </summary>
    public DateTime? PaidDate { get; set; }

    /// <summary>
    /// تاریخ تأیید توسط ادمین
    /// </summary>
    public DateTime? ConfirmedDate { get; set; }

    /// <summary>
    /// شناسه ادمین تأیید کننده
    /// </summary>
    public int? ConfirmedByUserId { get; set; }

    /// <summary>
    /// تاریخ فعال‌سازی
    /// </summary>
    public DateTime? ActivatedDate { get; set; }

    /// <summary>
    /// تاریخ انقضا
    /// </summary>
    public DateTime? ExpiryDate { get; set; }

    /// <summary>
    /// تاریخ لغو
    /// </summary>
    public DateTime? CancelledDate { get; set; }

    /// <summary>
    /// دلیل لغو
    /// </summary>
    public string? CancellationReason { get; set; }

    /// <summary>
    /// آدرس IP مشتری
    /// </summary>
    public string? CustomerIp { get; set; }

    /// <summary>
    /// توضیحات مشتری
    /// </summary>
    public string? CustomerNotes { get; set; }

    /// <summary>
    /// توضیحات ادمین
    /// </summary>
    public string? AdminNotes { get; set; }

    /// <summary>
    /// آیا تأیید خودکار بوده است؟
    /// </summary>
    public bool IsAutoConfirmed { get; set; } = false;

    /// <summary>
    /// تاریخ زمان‌بندی شده برای فعال‌سازی خودکار
    /// </summary>
    public DateTime? ScheduledActivationDate { get; set; }

    #region روابط

    /// <summary>
    /// کاربر صاحب سفارش
    /// </summary>
    public virtual User? User { get; set; }

    /// <summary>
    /// وضعیت سفارش
    /// </summary>
    public virtual WebOrderStatus? Status { get; set; }

    /// <summary>
    /// کد تخفیف
    /// </summary>
    public virtual WebDiscount? Discount { get; set; }

    /// <summary>
    /// ادمین تأیید کننده
    /// </summary>
    public virtual User? ConfirmedByUser { get; set; }

    /// <summary>
    /// آیتم‌های سفارش
    /// </summary>
    public virtual ICollection<WebOrderItem> Items { get; set; } = new List<WebOrderItem>();

    /// <summary>
    /// پرداخت‌های سفارش
    /// </summary>
    public virtual ICollection<WebPayment> Payments { get; set; } = new List<WebPayment>();

    /// <summary>
    /// مراحل تأیید سفارش
    /// </summary>
    public virtual ICollection<WebOrderApproval> Approvals { get; set; } = new List<WebOrderApproval>();

    #endregion
}
