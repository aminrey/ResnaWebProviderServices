namespace ResnaWebServices.CommonLayer.Enums;

/// <summary>
/// نوع پشتیبان‌گیری
/// </summary>
public enum BackupType
{
    /// <summary>
    /// پشتیبان‌گیری کامل (دیتابیس + پوشه‌ها)
    /// </summary>
    Full = 1,

    /// <summary>
    /// فقط دیتابیس
    /// </summary>
    DatabaseOnly = 2,

    /// <summary>
    /// فقط پوشه‌ها
    /// </summary>
    FoldersOnly = 3
}

/// <summary>
/// وضعیت پشتیبان‌گیری
/// </summary>
public enum BackupStatus
{
    /// <summary>
    /// در انتظار
    /// </summary>
    Pending = 1,

    /// <summary>
    /// در حال اجرا
    /// </summary>
    Running = 2,

    /// <summary>
    /// موفق
    /// </summary>
    Success = 3,

    /// <summary>
    /// ناموفق
    /// </summary>
    Failed = 4,

    /// <summary>
    /// لغو شده
    /// </summary>
    Cancelled = 5
}

/// <summary>
/// سطح فشرده‌سازی
/// </summary>
public enum CompressionLevel
{
    /// <summary>
    /// بدون فشرده‌سازی
    /// </summary>
    None = 0,

    /// <summary>
    /// سریع (فشرده‌سازی کم)
    /// </summary>
    Fast = 1,

    /// <summary>
    /// متعادل
    /// </summary>
    Optimal = 2,

    /// <summary>
    /// حداکثر فشرده‌سازی
    /// </summary>
    Maximum = 3
}

/// <summary>
/// نوع ارسال پشتیبان
/// </summary>
public enum BackupTransferType
{
    /// <summary>
    /// بدون ارسال
    /// </summary>
    None = 0,

    /// <summary>
    /// FTP
    /// </summary>
    FTP = 1,

    /// <summary>
    /// SFTP
    /// </summary>
    SFTP = 2
}

/// <summary>
/// واحد زمانی برای زمان‌بندی
/// </summary>
public enum ScheduleIntervalUnit
{
    /// <summary>
    /// دقیقه
    /// </summary>
    Minutes = 1,

    /// <summary>
    /// ساعت
    /// </summary>
    Hours = 2,

    /// <summary>
    /// روز
    /// </summary>
    Days = 3
}

/// <summary>
/// فرکانس زمان‌بندی
/// </summary>
public enum BackupFrequency
{
    /// <summary>
    /// روزانه
    /// </summary>
    Daily = 1,

    /// <summary>
    /// هفتگی
    /// </summary>
    Weekly = 2,

    /// <summary>
    /// ماهانه
    /// </summary>
    Monthly = 3
}
