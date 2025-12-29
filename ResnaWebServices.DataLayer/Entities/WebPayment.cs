using ResnaWebServices.CommonLayer.Entities;

namespace ResnaWebServices.DataLayer.Entities;

/// <summary>
/// موجودیت پرداخت
/// </summary>
public class WebPayment : BaseEntity
{
    /// <summary>
    /// شماره پیگیری (یکتا)
    /// </summary>
    public required string TrackingCode { get; set; }

    /// <summary>
    /// شناسه سفارش
    /// </summary>
    public int OrderId { get; set; }

    /// <summary>
    /// شناسه درگاه پرداخت
    /// </summary>
    public int GatewayId { get; set; }

    /// <summary>
    /// شناسه وضعیت پرداخت
    /// </summary>
    public int StatusId { get; set; }

    /// <summary>
    /// مبلغ پرداخت
    /// </summary>
    public decimal Amount { get; set; }

    /// <summary>
    /// واحد پول
    /// </summary>
    public string Currency { get; set; } = "تومان";

    /// <summary>
    /// شناسه تراکنش درگاه (Authority)
    /// </summary>
    public string? GatewayTransactionId { get; set; }

    /// <summary>
    /// شماره مرجع بانکی (RefId)
    /// </summary>
    public string? ReferenceId { get; set; }

    /// <summary>
    /// شماره کارت پرداخت کننده (ماسک شده)
    /// </summary>
    public string? CardNumber { get; set; }

    /// <summary>
    /// کد پاسخ درگاه
    /// </summary>
    public string? GatewayResponseCode { get; set; }

    /// <summary>
    /// پیام پاسخ درگاه
    /// </summary>
    public string? GatewayResponseMessage { get; set; }

    /// <summary>
    /// تاریخ درخواست پرداخت
    /// </summary>
    public DateTime RequestDate { get; set; } = DateTime.Now;

    /// <summary>
    /// تاریخ پاسخ درگاه
    /// </summary>
    public DateTime? ResponseDate { get; set; }

    /// <summary>
    /// تاریخ تأیید پرداخت
    /// </summary>
    public DateTime? VerifiedDate { get; set; }

    /// <summary>
    /// آدرس IP پرداخت کننده
    /// </summary>
    public string? IpAddress { get; set; }

    /// <summary>
    /// User Agent پرداخت کننده
    /// </summary>
    public string? UserAgent { get; set; }

    /// <summary>
    /// داده‌های اضافی (JSON)
    /// </summary>
    public string? ExtraData { get; set; }

    /// <summary>
    /// توضیحات
    /// </summary>
    public string? Description { get; set; }

    #region روابط

    /// <summary>
    /// سفارش
    /// </summary>
    public virtual WebOrder? Order { get; set; }

    /// <summary>
    /// درگاه پرداخت
    /// </summary>
    public virtual WebPaymentGateway? Gateway { get; set; }

    /// <summary>
    /// وضعیت پرداخت
    /// </summary>
    public virtual WebPaymentStatus? Status { get; set; }

    #endregion
}
