using ResnaWebServices.CommonLayer.Entities;

namespace ResnaWebServices.DataLayer.Entities.Ticketing;

/// <summary>
/// پیام‌های داخل تیکت
/// </summary>
public class WebTicketMessage : BaseEntity
{
    /// <summary>
    /// شناسه تیکت
    /// </summary>
    public int TicketId { get; set; }

    /// <summary>
    /// شناسه کاربر فرستنده
    /// </summary>
    public int SenderId { get; set; }

    /// <summary>
    /// متن پیام
    /// </summary>
    public string Content { get; set; } = null!;

    /// <summary>
    /// متن پیام به صورت HTML (برای ذخیره فرمت)
    /// </summary>
    public string? ContentHtml { get; set; }

    /// <summary>
    /// نوع پیام
    /// </summary>
    public TicketMessageType MessageType { get; set; } = TicketMessageType.Reply;

    /// <summary>
    /// آیا پیام از طرف پشتیبانی است؟
    /// </summary>
    public bool IsStaffReply { get; set; } = false;

    /// <summary>
    /// آیا یادداشت داخلی است؟ (فقط برای ادمین‌ها قابل مشاهده)
    /// </summary>
    public bool IsInternalNote { get; set; } = false;

    /// <summary>
    /// آیا توسط مشتری خوانده شده؟
    /// </summary>
    public bool IsReadByCustomer { get; set; } = false;

    /// <summary>
    /// تاریخ خوانده شدن توسط مشتری
    /// </summary>
    public DateTime? ReadByCustomerDate { get; set; }

    /// <summary>
    /// آیا توسط پشتیبانی خوانده شده؟
    /// </summary>
    public bool IsReadByStaff { get; set; } = false;

    /// <summary>
    /// تاریخ خوانده شدن توسط پشتیبانی
    /// </summary>
    public DateTime? ReadByStaffDate { get; set; }

    /// <summary>
    /// آدرس IP فرستنده
    /// </summary>
    public string? SenderIp { get; set; }

    #region روابط

    /// <summary>
    /// تیکت
    /// </summary>
    public virtual WebTicket Ticket { get; set; } = null!;

    /// <summary>
    /// کاربر فرستنده
    /// </summary>
    public virtual User Sender { get; set; } = null!;

    /// <summary>
    /// فایل‌های ضمیمه این پیام
    /// </summary>
    public virtual ICollection<WebTicketAttachment> Attachments { get; set; } = new List<WebTicketAttachment>();

    #endregion
}

/// <summary>
/// نوع پیام تیکت
/// </summary>
public enum TicketMessageType
{
    /// <summary>
    /// پیام اولیه (متن تیکت)
    /// </summary>
    Initial = 0,

    /// <summary>
    /// پاسخ معمولی
    /// </summary>
    Reply = 1,

    /// <summary>
    /// یادداشت داخلی (فقط برای ادمین)
    /// </summary>
    InternalNote = 2,

    /// <summary>
    /// پیام سیستمی (تغییر وضعیت، ارجاع و...)
    /// </summary>
    System = 3
}
