namespace ResnaWebServices.CommonLayer.Enums;

/// <summary>
/// وضعیت تأیید هر مرحله از سفارش
/// </summary>
public enum ApprovalStatus
{
    /// <summary>
    /// در انتظار بررسی
    /// </summary>
    Pending = 1,

    /// <summary>
    /// تأیید شده
    /// </summary>
    Approved = 2,

    /// <summary>
    /// رد شده
    /// </summary>
    Rejected = 3,

    /// <summary>
    /// رد شده (قابل اصلاح)
    /// </summary>
    Skip = 4
}
