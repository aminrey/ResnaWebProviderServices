using ResnaWebServices.CommonLayer.Entities;

namespace ResnaWebServices.DataLayer.Entities.Ticketing;

/// <summary>
/// تنظیمات سیستم تیکتینگ
/// این تنظیمات در AdminArea قابل مدیریت است
/// </summary>
public class WebTicketSettings : BaseEntity
{
    /// <summary>
    /// کلید تنظیم
    /// </summary>
    public string Key { get; set; } = null!;

    /// <summary>
    /// مقدار تنظیم
    /// </summary>
    public string Value { get; set; } = null!;

    /// <summary>
    /// نام نمایشی فارسی
    /// </summary>
    public string DisplayName { get; set; } = null!;

    /// <summary>
    /// توضیحات
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// نوع مقدار (Number, Text, Boolean, Json)
    /// </summary>
    public string ValueType { get; set; } = "Text";

    /// <summary>
    /// گروه تنظیمات
    /// </summary>
    public string? Group { get; set; }

    /// <summary>
    /// ترتیب نمایش
    /// </summary>
    public int DisplayOrder { get; set; }
}

/// <summary>
/// کلیدهای تنظیمات تیکت
/// </summary>
public static class TicketSettingsKeys
{
    /// <summary>
    /// حداکثر حجم فایل به مگابایت
    /// </summary>
    public const string MaxFileSizeMB = "Ticket.MaxFileSizeMB";

    /// <summary>
    /// پسوندهای مجاز فایل (comma separated)
    /// </summary>
    public const string AllowedFileExtensions = "Ticket.AllowedFileExtensions";

    /// <summary>
    /// حداکثر تعداد فایل در هر پیام
    /// </summary>
    public const string MaxFilesPerMessage = "Ticket.MaxFilesPerMessage";

    /// <summary>
    /// حداکثر تعداد تیکت باز برای هر کاربر
    /// </summary>
    public const string MaxOpenTicketsPerUser = "Ticket.MaxOpenTicketsPerUser";

    /// <summary>
    /// آیا ارسال تیکت برای مهمان مجاز است؟
    /// </summary>
    public const string AllowGuestTickets = "Ticket.AllowGuestTickets";

    /// <summary>
    /// مسیر ذخیره فایل‌ها
    /// </summary>
    public const string UploadPath = "Ticket.UploadPath";
}
