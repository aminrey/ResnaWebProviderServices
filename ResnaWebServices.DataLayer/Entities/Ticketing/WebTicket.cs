using ResnaWebServices.CommonLayer.Entities;
using ResnaWebServices.CommonLayer.Enums;

namespace ResnaWebServices.DataLayer.Entities.Ticketing;

/// <summary>
/// تیکت اصلی
/// </summary>
public class WebTicket : BaseEntity
{
    /// <summary>
    /// شماره تیکت یکتا (مثل: TKT-14040125-0001)
    /// </summary>
    public string TicketNumber { get; set; } = null!;

    /// <summary>
    /// عنوان تیکت
    /// </summary>
    public string Subject { get; set; } = null!;

    /// <summary>
    /// شناسه کاربر (ایجادکننده تیکت)
    /// </summary>
    public int UserId { get; set; }

    /// <summary>
    /// شناسه وضعیت
    /// </summary>
    public int StatusId { get; set; }

    /// <summary>
    /// شناسه اولویت
    /// </summary>
    public int PriorityId { get; set; }

    /// <summary>
    /// شناسه دسته‌بندی
    /// </summary>
    public int? CategoryId { get; set; }

    #region اتصال به موجودیت‌های سیستم

    /// <summary>
    /// شناسه سفارش مرتبط (اختیاری)
    /// </summary>
    public int? OrderId { get; set; }

    /// <summary>
    /// شناسه سرویس مرتبط (اختیاری)
    /// </summary>
    public int? ServiceId { get; set; }

    /// <summary>
    /// شناسه آیتم محصول مرتبط (اختیاری)
    /// </summary>
    public int? ProductItemId { get; set; }

    #endregion

    #region ارجاع و تخصیص

    /// <summary>
    /// بخش/دپارتمان فعلی
    /// از OrderApprovalSteps استفاده می‌شود (0 = عمومی/پشتیبانی)
    /// </summary>
    public OrderApprovalSteps CurrentDepartment { get; set; } = OrderApprovalSteps.None;

    /// <summary>
    /// شناسه کاربر مسئول فعلی (nullable = تخصیص نشده)
    /// </summary>
    public int? AssignedToUserId { get; set; }

    /// <summary>
    /// تاریخ آخرین ارجاع
    /// </summary>
    public DateTime? LastAssignmentDate { get; set; }

    #endregion

    #region تاریخ‌ها

    /// <summary>
    /// تاریخ آخرین پاسخ (از طرف پشتیبانی)
    /// </summary>
    public DateTime? LastReplyDate { get; set; }

    /// <summary>
    /// تاریخ آخرین پیام مشتری
    /// </summary>
    public DateTime? LastCustomerReplyDate { get; set; }

    /// <summary>
    /// تاریخ بسته شدن
    /// </summary>
    public DateTime? ClosedDate { get; set; }

    /// <summary>
    /// شناسه کاربر بسته‌کننده
    /// </summary>
    public int? ClosedByUserId { get; set; }

    #endregion

    #region SLA

    /// <summary>
    /// تاریخ سررسید اولین پاسخ
    /// TODO: پیاده‌سازی SLA در آینده
    /// </summary>
    public DateTime? FirstResponseDueDate { get; set; }

    /// <summary>
    /// تاریخ سررسید حل مشکل
    /// TODO: پیاده‌سازی SLA در آینده
    /// </summary>
    public DateTime? ResolutionDueDate { get; set; }

    /// <summary>
    /// آیا SLA اولین پاسخ نقض شده؟
    /// </summary>
    public bool IsFirstResponseSlaBreached { get; set; } = false;

    /// <summary>
    /// آیا SLA حل مشکل نقض شده؟
    /// </summary>
    public bool IsResolutionSlaBreached { get; set; } = false;

    #endregion

    #region آمار

    /// <summary>
    /// تعداد پیام‌ها
    /// </summary>
    public int MessageCount { get; set; } = 0;

    /// <summary>
    /// تعداد فایل‌های ضمیمه
    /// </summary>
    public int AttachmentCount { get; set; } = 0;

    /// <summary>
    /// آیا فایل ضمیمه دارد؟
    /// </summary>
    public bool HasAttachment { get; set; } = false;

    #endregion

    #region IP و متادیتا

    /// <summary>
    /// آدرس IP ایجادکننده
    /// </summary>
    public string? CustomerIp { get; set; }

    /// <summary>
    /// User Agent مرورگر
    /// </summary>
    public string? UserAgent { get; set; }

    #endregion

    #region روابط

    /// <summary>
    /// کاربر ایجادکننده
    /// </summary>
    public virtual User User { get; set; } = null!;

    /// <summary>
    /// وضعیت تیکت
    /// </summary>
    public virtual WebTicketStatus Status { get; set; } = null!;

    /// <summary>
    /// اولویت تیکت
    /// </summary>
    public virtual WebTicketPriority Priority { get; set; } = null!;

    /// <summary>
    /// دسته‌بندی تیکت
    /// </summary>
    public virtual WebTicketCategory? Category { get; set; }

    /// <summary>
    /// سفارش مرتبط
    /// </summary>
    public virtual WebOrder? Order { get; set; }

    /// <summary>
    /// سرویس مرتبط
    /// </summary>
    public virtual WebService? Service { get; set; }

    /// <summary>
    /// آیتم محصول مرتبط
    /// </summary>
    public virtual WebProductItem? ProductItem { get; set; }

    /// <summary>
    /// کاربر مسئول
    /// </summary>
    public virtual User? AssignedToUser { get; set; }

    /// <summary>
    /// کاربر بسته‌کننده
    /// </summary>
    public virtual User? ClosedByUser { get; set; }

    /// <summary>
    /// پیام‌های تیکت
    /// </summary>
    public virtual ICollection<WebTicketMessage> Messages { get; set; } = new List<WebTicketMessage>();

    /// <summary>
    /// تاریخچه ارجاع
    /// </summary>
    public virtual ICollection<WebTicketAssignmentHistory> AssignmentHistory { get; set; } = new List<WebTicketAssignmentHistory>();

    #endregion
}
