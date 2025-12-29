using ResnaWebServices.CommonLayer.Entities;

namespace ResnaWebServices.DataLayer.Entities;

/// <summary>
/// موجودیت درگاه پرداخت
/// </summary>
public class WebPaymentGateway : BaseEntity
{
    /// <summary>
    /// نام درگاه
    /// </summary>
    public required string Name { get; set; }

    /// <summary>
    /// نام نمایشی فارسی
    /// </summary>
    public required string DisplayName { get; set; }

    /// <summary>
    /// کلید یکتا (ZarinPal, Mellat, PayPing, ...)
    /// </summary>
    public required string Key { get; set; }

    /// <summary>
    /// شناسه پذیرنده (Merchant ID)
    /// </summary>
    public string? MerchantId { get; set; }

    /// <summary>
    /// آدرس API درگاه
    /// </summary>
    public string? ApiUrl { get; set; }

    /// <summary>
    /// آدرس Callback
    /// </summary>
    public string? CallbackUrl { get; set; }

    /// <summary>
    /// تنظیمات اضافی (JSON)
    /// </summary>
    public string? Settings { get; set; }

    /// <summary>
    /// توضیحات
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// مسیر لوگو
    /// </summary>
    public string? LogoPath { get; set; }

    /// <summary>
    /// آیا فعال است
    /// </summary>
    public bool IsActive { get; set; } = true;

    /// <summary>
    /// آیا درگاه پیش‌فرض است
    /// </summary>
    public bool IsDefault { get; set; }

    /// <summary>
    /// آیا حالت تست است
    /// </summary>
    public bool IsTestMode { get; set; }

    /// <summary>
    /// ترتیب نمایش
    /// </summary>
    public int DisplayOrder { get; set; }

    /// <summary>
    /// حداقل مبلغ قابل پرداخت
    /// </summary>
    public decimal? MinAmount { get; set; }

    /// <summary>
    /// حداکثر مبلغ قابل پرداخت
    /// </summary>
    public decimal? MaxAmount { get; set; }

    #region روابط

    /// <summary>
    /// پرداخت‌های این درگاه
    /// </summary>
    public virtual ICollection<WebPayment> Payments { get; set; } = new List<WebPayment>();

    #endregion
}

/// <summary>
/// کلیدهای درگاه‌های پرداخت
/// </summary>
public static class PaymentGatewayKeys
{
    public const string ZarinPal = "ZarinPal";
    public const string Mellat = "Mellat";
    public const string Saman = "Saman";
    public const string PayPing = "PayPing";
    public const string IdPay = "IdPay";
    public const string NextPay = "NextPay";
}
