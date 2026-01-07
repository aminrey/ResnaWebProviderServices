namespace ResnaWebServices.CommonLayer.Enums;

/// <summary>
/// حالت فعال‌سازی سرویس پس از پرداخت
/// </summary>
public enum ServiceActivationMode
{
    /// <summary>
    /// دستی - نیاز به تأیید ادمین دارد
    /// </summary>
    Manual = 1,

    /// <summary>
    /// خودکار - بعد از پرداخت (با تأخیر مشخص شده) خودکار فعال می‌شود
    /// </summary>
    Auto = 2
}
