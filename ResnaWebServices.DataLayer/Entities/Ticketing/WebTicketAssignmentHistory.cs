using ResnaWebServices.CommonLayer.Entities;
using ResnaWebServices.CommonLayer.Enums;

namespace ResnaWebServices.DataLayer.Entities.Ticketing;

/// <summary>
/// تاریخچه ارجاع و تخصیص تیکت
/// </summary>
public class WebTicketAssignmentHistory : BaseEntity
{
    /// <summary>
    /// شناسه تیکت
    /// </summary>
    public int TicketId { get; set; }

    /// <summary>
    /// بخش قبلی
    /// </summary>
    public OrderApprovalSteps FromDepartment { get; set; }

    /// <summary>
    /// بخش جدید
    /// </summary>
    public OrderApprovalSteps ToDepartment { get; set; }

    /// <summary>
    /// شناسه کاربر مسئول قبلی (nullable)
    /// </summary>
    public int? FromUserId { get; set; }

    /// <summary>
    /// شناسه کاربر مسئول جدید (nullable)
    /// </summary>
    public int? ToUserId { get; set; }

    /// <summary>
    /// شناسه کاربر انجام‌دهنده ارجاع
    /// </summary>
    public int AssignedByUserId { get; set; }

    /// <summary>
    /// توضیحات / دلیل ارجاع
    /// </summary>
    public string? Comments { get; set; }

    /// <summary>
    /// نوع عملیات
    /// </summary>
    public AssignmentActionType ActionType { get; set; } = AssignmentActionType.Transfer;

    #region روابط

    /// <summary>
    /// تیکت
    /// </summary>
    public virtual WebTicket Ticket { get; set; } = null!;

    /// <summary>
    /// کاربر مسئول قبلی
    /// </summary>
    public virtual User? FromUser { get; set; }

    /// <summary>
    /// کاربر مسئول جدید
    /// </summary>
    public virtual User? ToUser { get; set; }

    /// <summary>
    /// کاربر انجام‌دهنده ارجاع
    /// </summary>
    public virtual User AssignedByUser { get; set; } = null!;

    #endregion
}

/// <summary>
/// نوع عملیات ارجاع
/// </summary>
public enum AssignmentActionType
{
    /// <summary>
    /// ایجاد تیکت (تخصیص اولیه)
    /// </summary>
    Created = 0,

    /// <summary>
    /// انتقال به بخش دیگر
    /// </summary>
    Transfer = 1,

    /// <summary>
    /// تخصیص به کاربر خاص
    /// </summary>
    AssignToUser = 2,

    /// <summary>
    /// آزادسازی (حذف تخصیص)
    /// </summary>
    Unassign = 3,

    /// <summary>
    /// اسکالیشن (افزایش سطح)
    /// </summary>
    Escalate = 4
}
