using ResnaWebServices.CommonLayer.Entities;

namespace ResnaWebServices.DataLayer.Entities;

/// <summary>
/// نوع Job
/// </summary>
public enum ProvisioningJobType
{
    /// <summary>
    /// ساخت سرویس
    /// </summary>
    Provision = 1,

    /// <summary>
    /// تعلیق
    /// </summary>
    Suspend = 2,

    /// <summary>
    /// رفع تعلیق
    /// </summary>
    Unsuspend = 3,

    /// <summary>
    /// حذف
    /// </summary>
    Terminate = 4,

    /// <summary>
    /// همگام‌سازی
    /// </summary>
    Sync = 5,

    /// <summary>
    /// تغییر پکیج
    /// </summary>
    ChangePackage = 6,

    /// <summary>
    /// تغییر رمز عبور
    /// </summary>
    ChangePassword = 7,

    /// <summary>
    /// ری‌استارت (برای VPS)
    /// </summary>
    Restart = 8
}

/// <summary>
/// وضعیت Job
/// </summary>
public enum ProvisioningJobStatus
{
    /// <summary>
    /// در صف
    /// </summary>
    Queued = 1,

    /// <summary>
    /// در حال پردازش
    /// </summary>
    Processing = 2,

    /// <summary>
    /// تکمیل شده
    /// </summary>
    Completed = 3,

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
/// Job های Provisioning (صف عملیات برای Hangfire)
/// </summary>
public class WebProvisioningJob : BaseEntity
{
    /// <summary>
    /// شناسه سرویس
    /// </summary>
    public int ServiceId { get; set; }

    /// <summary>
    /// نوع Job
    /// </summary>
    public ProvisioningJobType JobType { get; set; }

    /// <summary>
    /// وضعیت Job
    /// </summary>
    public ProvisioningJobStatus Status { get; set; } = ProvisioningJobStatus.Queued;

    /// <summary>
    /// اولویت (1 = بالا، 10 = پایین)
    /// </summary>
    public int Priority { get; set; } = 5;

    /// <summary>
    /// زمان‌بندی شده برای
    /// </summary>
    public DateTime? ScheduledAt { get; set; }

    /// <summary>
    /// زمان شروع پردازش
    /// </summary>
    public DateTime? StartedAt { get; set; }

    /// <summary>
    /// زمان پایان
    /// </summary>
    public DateTime? CompletedAt { get; set; }

    /// <summary>
    /// تعداد تلاش
    /// </summary>
    public int RetryCount { get; set; }

    /// <summary>
    /// حداکثر تعداد تلاش
    /// </summary>
    public int MaxRetries { get; set; } = 3;

    /// <summary>
    /// پیام خطا
    /// </summary>
    public string? ErrorMessage { get; set; }

    /// <summary>
    /// نتیجه (JSON)
    /// </summary>
    public string? ResultData { get; set; }

    /// <summary>
    /// پارامترهای ورودی (JSON)
    /// </summary>
    public string? InputData { get; set; }

    /// <summary>
    /// شناسه Job در Hangfire
    /// </summary>
    public string? HangfireJobId { get; set; }

    /// <summary>
    /// شناسه کاربر ایجادکننده (null = سیستم)
    /// </summary>
    public int? CreatedByUserId { get; set; }

    #region روابط

    /// <summary>
    /// سرویس مربوطه
    /// </summary>
    public virtual WebService Service { get; set; } = null!;

    /// <summary>
    /// کاربر ایجادکننده
    /// </summary>
    public virtual User? CreatedByUser { get; set; }

    #endregion
}
