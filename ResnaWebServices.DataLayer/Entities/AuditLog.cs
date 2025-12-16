using ResnaWebServices.CommonLayer.Entities;
using ResnaWebServices.CommonLayer.Enums;

namespace ResnaWebServices.DataLayer.Entities;

/// <summary>
/// جدول لاگ فعالیت‌های کاربران
/// </summary>
public class AuditLog : BaseEntity
{
    /// <summary>
    /// شناسه کاربر انجام‌دهنده عملیات
    /// </summary>
    public int? UserId { get; set; }

    /// <summary>
    /// نام کاربری (برای مواقعی که کاربر حذف شده)
    /// </summary>
    public string? Username { get; set; }

    /// <summary>
    /// نوع عملیات
    /// </summary>
    public LogType LogType { get; set; }

    /// <summary>
    /// سطح اهمیت لاگ
    /// </summary>
    public LogLevel LogLevel { get; set; }

    /// <summary>
    /// نام Entity یا Table تحت تأثیر
    /// </summary>
    public string? EntityName { get; set; }

    /// <summary>
    /// شناسه رکورد تحت تأثیر
    /// </summary>
    public int? EntityId { get; set; }

    /// <summary>
    /// مقادیر قبل از تغییر (JSON)
    /// </summary>
    public string? OldValues { get; set; }

    /// <summary>
    /// مقادیر بعد از تغییر (JSON)
    /// </summary>
    public string? NewValues { get; set; }

    /// <summary>
    /// آدرس IP کاربر
    /// </summary>
    public string? IpAddress { get; set; }

    /// <summary>
    /// User Agent (Browser)
    /// </summary>
    public string? UserAgent { get; set; }

    /// <summary>
    /// URL درخواست شده
    /// </summary>
    public string? RequestUrl { get; set; }

    /// <summary>
    /// متد HTTP (GET, POST, PUT, DELETE)
    /// </summary>
    public string? HttpMethod { get; set; }

    /// <summary>
    /// پیام توضیحی
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// جزئیات خطا (در صورت وجود)
    /// </summary>
    public string? ErrorDetails { get; set; }

    /// <summary>
    /// مدت زمان اجرای درخواست (میلی‌ثانیه)
    /// </summary>
    public long? Duration { get; set; }

    /// <summary>
    /// رابطه با جدول کاربران
    /// </summary>
    public User? User { get; set; }
}
