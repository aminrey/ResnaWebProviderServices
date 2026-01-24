using ResnaWebServices.CommonLayer.Enums;
using ResnaWebServices.DataLayer.Entities.Ticketing;
using System.ComponentModel.DataAnnotations;

namespace ResnaWebServices.DataLayer.ViewModels;

#region ویومدل‌های اصلی تیکت

/// <summary>
/// ویومدل تیکت برای نمایش جزئیات
/// </summary>
public class TicketViewModel
{
    public int Id { get; set; }
    public string TicketNumber { get; set; } = null!;
    public string Subject { get; set; } = null!;

    // کاربر
    public int UserId { get; set; }
    public string? UserFullName { get; set; }
    public string? UserEmail { get; set; }

    // وضعیت و اولویت
    public int StatusId { get; set; }
    public string? StatusKey { get; set; }
    public string? StatusName { get; set; }
    public string? StatusColor { get; set; }
    public string? StatusIcon { get; set; }

    public int PriorityId { get; set; }
    public string? PriorityKey { get; set; }
    public string? PriorityName { get; set; }
    public string? PriorityColor { get; set; }

    // دسته‌بندی
    public int? CategoryId { get; set; }
    public string? CategoryName { get; set; }

    // اتصال به موجودیت‌ها
    public int? OrderId { get; set; }
    public string? OrderNumber { get; set; }
    public int? ServiceId { get; set; }
    public string? ServiceNumber { get; set; }
    public int? ProductItemId { get; set; }
    public string? ProductItemTitle { get; set; }

    // ارجاع
    public OrderApprovalSteps CurrentDepartment { get; set; }
    public string? CurrentDepartmentName { get; set; }
    public int? AssignedToUserId { get; set; }
    public string? AssignedToUserName { get; set; }

    // تاریخ‌ها
    public DateTime CreatedDate { get; set; }
    public DateTime? LastReplyDate { get; set; }
    public DateTime? LastCustomerReplyDate { get; set; }
    public DateTime? ClosedDate { get; set; }
    public string? ClosedByUserName { get; set; }

    // SLA
    public DateTime? FirstResponseDueDate { get; set; }
    public DateTime? ResolutionDueDate { get; set; }
    public bool IsFirstResponseSlaBreached { get; set; }
    public bool IsResolutionSlaBreached { get; set; }

    // آمار
    public int MessageCount { get; set; }
    public int AttachmentCount { get; set; }
    public bool HasAttachment { get; set; }

    // پیام‌ها
    public List<TicketMessageViewModel> Messages { get; set; } = new();

    // تاریخچه ارجاع (فقط برای ادمین)
    public List<TicketAssignmentHistoryViewModel> AssignmentHistory { get; set; } = new();

    #region نمایشی

    public string CreatedDateDisplay => CreatedDate.ToString("yyyy/MM/dd HH:mm");
    public string? LastReplyDateDisplay => LastReplyDate?.ToString("yyyy/MM/dd HH:mm");
    public string? ClosedDateDisplay => ClosedDate?.ToString("yyyy/MM/dd HH:mm");

    public string TimeSinceCreated => GetTimeDifference(CreatedDate);
    public string? TimeSinceLastReply => LastReplyDate.HasValue ? GetTimeDifference(LastReplyDate.Value) : null;

    private static string GetTimeDifference(DateTime date)
    {
        var diff = DateTime.Now - date;
        if (diff.TotalMinutes < 60) return $"{(int)diff.TotalMinutes} دقیقه پیش";
        if (diff.TotalHours < 24) return $"{(int)diff.TotalHours} ساعت پیش";
        if (diff.TotalDays < 30) return $"{(int)diff.TotalDays} روز پیش";
        return date.ToString("yyyy/MM/dd");
    }

    #endregion
}

/// <summary>
/// ویومدل لیست تیکت‌ها
/// </summary>
public class TicketListViewModel
{
    public int Id { get; set; }
    public string TicketNumber { get; set; } = null!;
    public string Subject { get; set; } = null!;
    public string? UserFullName { get; set; }
    public string? StatusName { get; set; }
    public string? StatusColor { get; set; }
    public string? StatusIcon { get; set; }
    public string? PriorityName { get; set; }
    public string? PriorityColor { get; set; }
    public string? CategoryName { get; set; }
    public string? CurrentDepartmentName { get; set; }
    public string? AssignedToUserName { get; set; }
    public DateTime CreatedDate { get; set; }
    public DateTime? LastReplyDate { get; set; }
    public int MessageCount { get; set; }
    public bool HasAttachment { get; set; }
    public bool IsFirstResponseSlaBreached { get; set; }
    public bool IsResolutionSlaBreached { get; set; }

    // اتصالات
    public int? OrderId { get; set; }
    public int? ServiceId { get; set; }

    public string CreatedDateDisplay => CreatedDate.ToString("yyyy/MM/dd HH:mm");
    public string? LastReplyDateDisplay => LastReplyDate?.ToString("yyyy/MM/dd HH:mm");
}

#endregion

#region ویومدل‌های پیام

/// <summary>
/// ویومدل پیام تیکت
/// </summary>
public class TicketMessageViewModel
{
    public int Id { get; set; }
    public int TicketId { get; set; }
    public int SenderId { get; set; }
    public string? SenderName { get; set; }
    public string? SenderEmail { get; set; }
    public string? SenderAvatar { get; set; }
    public string Content { get; set; } = null!;
    public string? ContentHtml { get; set; }
    public TicketMessageType MessageType { get; set; }
    public bool IsStaffReply { get; set; }
    public bool IsInternalNote { get; set; }
    public DateTime CreatedDate { get; set; }

    public List<TicketAttachmentViewModel> Attachments { get; set; } = new();

    public string CreatedDateDisplay => CreatedDate.ToString("yyyy/MM/dd HH:mm");
    public string MessageTypeDisplay => MessageType switch
    {
        TicketMessageType.Initial => "پیام اولیه",
        TicketMessageType.Reply => "پاسخ",
        TicketMessageType.InternalNote => "یادداشت داخلی",
        TicketMessageType.System => "پیام سیستمی",
        _ => "پاسخ"
    };
}

/// <summary>
/// ویومدل فایل ضمیمه
/// </summary>
public class TicketAttachmentViewModel
{
    public int Id { get; set; }
    public string OriginalFileName { get; set; } = null!;
    public string FileExtension { get; set; } = null!;
    public long FileSize { get; set; }
    public string? ContentType { get; set; }
    public bool IsImage { get; set; }
    public int DownloadCount { get; set; }

    public string FileSizeDisplay
    {
        get
        {
            if (FileSize < 1024) return $"{FileSize} B";
            if (FileSize < 1024 * 1024) return $"{FileSize / 1024:N0} KB";
            return $"{FileSize / (1024 * 1024):N2} MB";
        }
    }

    public string FileIconClass => FileExtension.ToLower() switch
    {
        "pdf" => "fa-file-pdf text-danger",
        "doc" or "docx" => "fa-file-word text-primary",
        "xls" or "xlsx" => "fa-file-excel text-success",
        "zip" or "rar" or "7z" => "fa-file-archive text-warning",
        "jpg" or "jpeg" or "png" or "gif" or "bmp" => "fa-file-image text-info",
        "txt" => "fa-file-alt text-secondary",
        _ => "fa-file text-muted"
    };
}

#endregion

#region ویومدل تاریخچه ارجاع

/// <summary>
/// ویومدل تاریخچه ارجاع
/// </summary>
public class TicketAssignmentHistoryViewModel
{
    public int Id { get; set; }
    public string? FromDepartmentName { get; set; }
    public string? ToDepartmentName { get; set; }
    public string? FromUserName { get; set; }
    public string? ToUserName { get; set; }
    public string? AssignedByUserName { get; set; }
    public string? Comments { get; set; }
    public AssignmentActionType ActionType { get; set; }
    public DateTime CreatedDate { get; set; }

    public string CreatedDateDisplay => CreatedDate.ToString("yyyy/MM/dd HH:mm");
    public string ActionTypeDisplay => ActionType switch
    {
        AssignmentActionType.Created => "ایجاد تیکت",
        AssignmentActionType.Transfer => "انتقال به بخش",
        AssignmentActionType.AssignToUser => "تخصیص به کاربر",
        AssignmentActionType.Unassign => "آزادسازی",
        AssignmentActionType.Escalate => "اسکالیشن",
        _ => "نامشخص"
    };
}

#endregion

#region ویومدل‌های Lookup

/// <summary>
/// ویومدل وضعیت تیکت
/// </summary>
public class TicketStatusViewModel
{
    public int Id { get; set; }
    public string Key { get; set; } = null!;
    public string DisplayName { get; set; } = null!;
    public string? IconClass { get; set; }
    public string? ColorClass { get; set; }
    public bool IsFinal { get; set; }
}

/// <summary>
/// ویومدل اولویت تیکت
/// </summary>
public class TicketPriorityViewModel
{
    public int Id { get; set; }
    public string Key { get; set; } = null!;
    public string DisplayName { get; set; } = null!;
    public string? IconClass { get; set; }
    public string? ColorClass { get; set; }
    public int SortValue { get; set; }
}

/// <summary>
/// ویومدل دسته‌بندی تیکت
/// </summary>
public class TicketCategoryViewModel
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public string? NameEn { get; set; }
    public string? IconClass { get; set; }
    public int? ParentId { get; set; }
    public string? ParentName { get; set; }
    public int TicketCount { get; set; }
}

/// <summary>
/// ویومدل تنظیمات تیکت
/// </summary>
public class TicketSettingsViewModel
{
    public int MaxFileSizeMB { get; set; } = 10;
    public string AllowedExtensions { get; set; } = "jpg,jpeg,png,gif,pdf,doc,docx,xls,xlsx,zip,rar,txt";
    public int MaxFilesPerMessage { get; set; } = 5;
    public int MaxOpenTicketsPerUser { get; set; } = 10;
    public string UploadPath { get; set; } = "uploads/tickets";
}

#endregion

#region DTOها

/// <summary>
/// DTO ایجاد تیکت
/// </summary>
public class CreateTicketDto
{
    [Required(ErrorMessage = "عنوان تیکت الزامی است")]
    [StringLength(200, ErrorMessage = "عنوان نمی‌تواند بیش از 200 کاراکتر باشد")]
    public string Subject { get; set; } = null!;

    [Required(ErrorMessage = "متن پیام الزامی است")]
    public string Content { get; set; } = null!;

    [Required(ErrorMessage = "اولویت الزامی است")]
    public int PriorityId { get; set; }

    public int? CategoryId { get; set; }

    // اتصال به موجودیت‌ها (اختیاری)
    public int? OrderId { get; set; }
    public int? ServiceId { get; set; }
    public int? ProductItemId { get; set; }
}

/// <summary>
/// DTO افزودن پیام
/// </summary>
public class AddTicketMessageDto
{
    public int TicketId { get; set; }

    [Required(ErrorMessage = "متن پیام الزامی است")]
    public string Content { get; set; } = null!;

    /// <summary>
    /// آیا یادداشت داخلی است؟ (فقط ادمین)
    /// </summary>
    public bool IsInternalNote { get; set; } = false;
}

/// <summary>
/// DTO ارجاع تیکت
/// </summary>
public class AssignTicketDto
{
    public int TicketId { get; set; }

    /// <summary>
    /// بخش مقصد
    /// </summary>
    public OrderApprovalSteps ToDepartment { get; set; }

    /// <summary>
    /// شناسه کاربر مقصد (اختیاری)
    /// </summary>
    public int? ToUserId { get; set; }

    /// <summary>
    /// توضیحات
    /// </summary>
    public string? Comments { get; set; }
}

/// <summary>
/// DTO تغییر وضعیت تیکت
/// </summary>
public class ChangeTicketStatusDto
{
    public int TicketId { get; set; }
    public int NewStatusId { get; set; }
    public string? Comments { get; set; }
}

/// <summary>
/// DTO فیلتر لیست تیکت (AdminArea)
/// </summary>
public class TicketFilterDto
{
    public int? StatusId { get; set; }
    public int? PriorityId { get; set; }
    public int? CategoryId { get; set; }
    public OrderApprovalSteps? Department { get; set; }
    public int? AssignedToUserId { get; set; }
    public bool? HasAttachment { get; set; }
    public bool? IsSlaBreached { get; set; }
    public DateTime? FromDate { get; set; }
    public DateTime? ToDate { get; set; }
    public string? SearchText { get; set; }

    // صفحه‌بندی
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 20;

    // مرتب‌سازی
    public string SortBy { get; set; } = "CreatedDate";
    public bool SortDescending { get; set; } = true;
}

/// <summary>
/// نتیجه صفحه‌بندی شده
/// </summary>
public class PagedTicketResult
{
    public List<TicketListViewModel> Items { get; set; } = new();
    public int TotalCount { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }
    public int TotalPages => (int)Math.Ceiling((double)TotalCount / PageSize);
    public bool HasPreviousPage => Page > 1;
    public bool HasNextPage => Page < TotalPages;
}

#endregion
