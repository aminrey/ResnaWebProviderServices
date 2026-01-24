using ResnaWebServices.CommonLayer.Entities;

namespace ResnaWebServices.DataLayer.Entities.Ticketing;

/// <summary>
/// فایل‌های ضمیمه تیکت
/// </summary>
public class WebTicketAttachment : BaseEntity
{
    /// <summary>
    /// شناسه پیام (هر فایل به یک پیام متصل است)
    /// </summary>
    public int MessageId { get; set; }

    /// <summary>
    /// نام اصلی فایل
    /// </summary>
    public string OriginalFileName { get; set; } = null!;

    /// <summary>
    /// نام فایل ذخیره شده (با GUID)
    /// </summary>
    public string StoredFileName { get; set; } = null!;

    /// <summary>
    /// مسیر نسبی فایل
    /// </summary>
    public string FilePath { get; set; } = null!;

    /// <summary>
    /// پسوند فایل (بدون نقطه)
    /// </summary>
    public string FileExtension { get; set; } = null!;

    /// <summary>
    /// نوع MIME فایل
    /// </summary>
    public string? ContentType { get; set; }

    /// <summary>
    /// حجم فایل به بایت
    /// </summary>
    public long FileSize { get; set; }

    /// <summary>
    /// حجم فایل به مگابایت (محاسباتی)
    /// </summary>
    public decimal FileSizeMB => Math.Round((decimal)FileSize / (1024 * 1024), 2);

    /// <summary>
    /// شناسه کاربر آپلودکننده
    /// </summary>
    public int UploadedByUserId { get; set; }

    /// <summary>
    /// تعداد دانلود
    /// </summary>
    public int DownloadCount { get; set; } = 0;

    /// <summary>
    /// آخرین تاریخ دانلود
    /// </summary>
    public DateTime? LastDownloadDate { get; set; }

    /// <summary>
    /// آیا فایل تصویر است؟
    /// </summary>
    public bool IsImage { get; set; } = false;

    #region روابط

    /// <summary>
    /// پیام مربوطه
    /// </summary>
    public virtual WebTicketMessage Message { get; set; } = null!;

    /// <summary>
    /// کاربر آپلودکننده
    /// </summary>
    public virtual User UploadedByUser { get; set; } = null!;

    #endregion
}
