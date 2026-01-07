using ResnaWebServices.CommonLayer.Entities;
using ResnaWebServices.CommonLayer.Enums;

namespace ResnaWebServices.DataLayer.Entities;

/// <summary>
/// موجودیت تأیید مراحل سفارش
/// هر رکورد نشان‌دهنده وضعیت یک مرحله از تأیید سفارش است
/// </summary>
public class WebOrderApproval : BaseEntity
{
    /// <summary>
    /// شناسه سفارش
    /// </summary>
    public int OrderId { get; set; }

    /// <summary>
    /// مرحله تأیید
    /// </summary>
    public OrderApprovalSteps Step { get; set; }

    /// <summary>
    /// وضعیت تأیید
    /// </summary>
    public ApprovalStatus Status { get; set; } = ApprovalStatus.Pending;

    /// <summary>
    /// ترتیب اجرا (برای نمایش به ترتیب)
    /// </summary>
    public int StepOrder { get; set; }

    /// <summary>
    /// شناسه کاربر انجام‌دهنده
    /// </summary>
    public int? ActionByUserId { get; set; }

    /// <summary>
    /// تاریخ انجام
    /// </summary>
    public DateTime? ActionDate { get; set; }

    /// <summary>
    /// توضیحات / دلیل رد
    /// </summary>
    public string? Comments { get; set; }

    /// <summary>
    /// مهلت انجام (ساعت)
    /// </summary>
    public int? DueDateHours { get; set; }

    /// <summary>
    /// تاریخ سررسید
    /// </summary>
    public DateTime? DueDate { get; set; }

    /// <summary>
    /// آیا یادآوری ارسال شده؟
    /// </summary>
    public bool ReminderSent { get; set; } = false;

    #region روابط

    /// <summary>
    /// سفارش مربوطه
    /// </summary>
    public virtual WebOrder Order { get; set; } = null!;

    /// <summary>
    /// کاربر انجام‌دهنده
    /// </summary>
    public virtual User? ActionByUser { get; set; }

    #endregion
}
