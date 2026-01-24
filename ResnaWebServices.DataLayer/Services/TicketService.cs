using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Hosting;
using ResnaWebServices.CommonLayer.Enums;
using ResnaWebServices.DataLayer.Entities.Ticketing;
using ResnaWebServices.DataLayer.Interfaces;
using ResnaWebServices.DataLayer.ViewModels;

namespace ResnaWebServices.DataLayer.Services;



/// <summary>
/// اینترفیس سرویس تیکتینگ
/// </summary>
public interface ITicketService
{
    #region تیکت

    /// <summary>
    /// ایجاد تیکت جدید
    /// </summary>
    Task<TicketViewModel> CreateTicketAsync(int userId, CreateTicketDto dto, string? ipAddress = null);

    /// <summary>
    /// دریافت تیکت با شناسه
    /// </summary>
    Task<TicketViewModel?> GetTicketAsync(int ticketId, bool includeInternalNotes = false);

    /// <summary>
    /// دریافت تیکت با شماره
    /// </summary>
    Task<TicketViewModel?> GetTicketByNumberAsync(string ticketNumber, bool includeInternalNotes = false);

    /// <summary>
    /// دریافت تیکت‌های کاربر
    /// </summary>
    Task<List<TicketListViewModel>> GetUserTicketsAsync(int userId);

    /// <summary>
    /// جستجو و فیلتر تیکت‌ها (AdminArea)
    /// </summary>
    Task<PagedTicketResult> SearchTicketsAsync(TicketFilterDto filter);

    /// <summary>
    /// دریافت تیکت‌های یک بخش
    /// </summary>
    Task<List<TicketListViewModel>> GetDepartmentTicketsAsync(OrderApprovalSteps department);

    /// <summary>
    /// شمارش تیکت‌های یک بخش
    /// </summary>
    Task<int> CountDepartmentTicketsAsync(OrderApprovalSteps department);

    /// <summary>
    /// بررسی مالکیت تیکت
    /// </summary>
    Task<bool> IsTicketOwnerAsync(int ticketId, int userId);

    #endregion

    #region پیام

    /// <summary>
    /// افزودن پیام به تیکت
    /// </summary>
    Task<TicketMessageViewModel> AddMessageAsync(int userId, AddTicketMessageDto dto, bool isStaffReply = false, string? ipAddress = null);

    /// <summary>
    /// افزودن یادداشت داخلی (فقط ادمین)
    /// </summary>
    Task<TicketMessageViewModel> AddInternalNoteAsync(int adminUserId, int ticketId, string content);

    #endregion

    #region ارجاع و تخصیص

    /// <summary>
    /// ارجاع تیکت به بخش دیگر
    /// </summary>
    Task<TicketViewModel> AssignTicketAsync(int adminUserId, AssignTicketDto dto);

    /// <summary>
    /// تخصیص تیکت به کاربر خاص
    /// </summary>
    Task<TicketViewModel> AssignToUserAsync(int adminUserId, int ticketId, int toUserId, string? comments = null);

    /// <summary>
    /// آزادسازی تیکت
    /// </summary>
    Task<TicketViewModel> UnassignTicketAsync(int adminUserId, int ticketId, string? comments = null);

    #endregion

    #region تغییر وضعیت

    /// <summary>
    /// تغییر وضعیت تیکت
    /// </summary>
    Task<TicketViewModel> ChangeStatusAsync(int adminUserId, ChangeTicketStatusDto dto);

    /// <summary>
    /// بستن تیکت
    /// </summary>
    Task<TicketViewModel> CloseTicketAsync(int userId, int ticketId, string? comments = null);

    /// <summary>
    /// بازگشایی تیکت
    /// </summary>
    Task<TicketViewModel> ReopenTicketAsync(int userId, int ticketId, string? comments = null);

    #endregion

    #region فایل

    /// <summary>
    /// آپلود فایل ضمیمه
    /// </summary>
    Task<TicketAttachmentViewModel> UploadAttachmentAsync(int userId, int messageId, IFormFile file);

    /// <summary>
    /// دریافت فایل برای دانلود
    /// </summary>
    Task<(byte[] Content, string FileName, string ContentType)?> GetAttachmentForDownloadAsync(int attachmentId, int userId, bool isAdmin = false);

    #endregion

    #region Lookup

    /// <summary>
    /// دریافت لیست وضعیت‌ها
    /// </summary>
    Task<List<TicketStatusViewModel>> GetStatusesAsync();

    /// <summary>
    /// دریافت لیست اولویت‌ها
    /// </summary>
    Task<List<TicketPriorityViewModel>> GetPrioritiesAsync();

    /// <summary>
    /// دریافت لیست دسته‌بندی‌ها
    /// </summary>
    Task<List<TicketCategoryViewModel>> GetCategoriesAsync();

    /// <summary>
    /// دریافت تنظیمات
    /// </summary>
    Task<TicketSettingsViewModel> GetSettingsAsync();

    #endregion
}

/// <summary>
/// سرویس تیکتینگ
/// </summary>
public partial class TicketService : ITicketService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly IHostEnvironment _environment;

    public TicketService(IUnitOfWork unitOfWork, IMapper mapper, IHostEnvironment environment)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _environment = environment;
    }

    #region متدهای کمکی

    /// <summary>
    /// نام فارسی بخش/دپارتمان
    /// </summary>
    private static string GetDepartmentName(OrderApprovalSteps department)
    {
        return department switch
        {
            OrderApprovalSteps.None => "پشتیبانی عمومی",
            OrderApprovalSteps.Accounting => "حسابداری",
            OrderApprovalSteps.DocumentReview => "بررسی مدارک",
            OrderApprovalSteps.TechnicalManager => "مدیر فنی",
            OrderApprovalSteps.Delivery => "تحویل",
            OrderApprovalSteps.Supervisor => "ناظر",
            _ => "نامشخص"
        };
    }

    /// <summary>
    /// تبدیل تیکت به ویومدل
    /// </summary>
    private TicketViewModel MapToViewModel(WebTicket ticket, bool includeInternalNotes = false)
    {
        var vm = new TicketViewModel
        {
            Id = ticket.Id,
            TicketNumber = ticket.TicketNumber,
            Subject = ticket.Subject,
            UserId = ticket.UserId,
            UserFullName = ticket.User != null ? $"{ticket.User.FirstName} {ticket.User.LastName}" : null,
            UserEmail = ticket.User?.Email,
            StatusId = ticket.StatusId,
            StatusKey = ticket.Status?.Key,
            StatusName = ticket.Status?.DisplayName,
            StatusColor = ticket.Status?.ColorClass,
            StatusIcon = ticket.Status?.IconClass,
            PriorityId = ticket.PriorityId,
            PriorityKey = ticket.Priority?.Key,
            PriorityName = ticket.Priority?.DisplayName,
            PriorityColor = ticket.Priority?.ColorClass,
            CategoryId = ticket.CategoryId,
            CategoryName = ticket.Category?.Name,
            OrderId = ticket.OrderId,
            OrderNumber = ticket.Order?.OrderNumber,
            ServiceId = ticket.ServiceId,
            ServiceNumber = ticket.Service?.ServiceNumber,
            ProductItemId = ticket.ProductItemId,
            ProductItemTitle = ticket.ProductItem?.Title,
            CurrentDepartment = ticket.CurrentDepartment,
            CurrentDepartmentName = GetDepartmentName(ticket.CurrentDepartment),
            AssignedToUserId = ticket.AssignedToUserId,
            AssignedToUserName = ticket.AssignedToUser != null ? $"{ticket.AssignedToUser.FirstName} {ticket.AssignedToUser.LastName}" : null,
            CreatedDate = ticket.CreatedDate,
            LastReplyDate = ticket.LastReplyDate,
            LastCustomerReplyDate = ticket.LastCustomerReplyDate,
            ClosedDate = ticket.ClosedDate,
            ClosedByUserName = ticket.ClosedByUser != null ? $"{ticket.ClosedByUser.FirstName} {ticket.ClosedByUser.LastName}" : null,
            FirstResponseDueDate = ticket.FirstResponseDueDate,
            ResolutionDueDate = ticket.ResolutionDueDate,
            IsFirstResponseSlaBreached = ticket.IsFirstResponseSlaBreached,
            IsResolutionSlaBreached = ticket.IsResolutionSlaBreached,
            MessageCount = ticket.MessageCount,
            AttachmentCount = ticket.AttachmentCount,
            HasAttachment = ticket.HasAttachment
        };

        // پیام‌ها
        if (ticket.Messages != null)
        {
            var messages = includeInternalNotes
                ? ticket.Messages.OrderBy(m => m.CreatedDate)
                : ticket.Messages.Where(m => !m.IsInternalNote).OrderBy(m => m.CreatedDate);

            vm.Messages = messages.Select(m => new TicketMessageViewModel
            {
                Id = m.Id,
                TicketId = m.TicketId,
                SenderId = m.SenderId,
                SenderName = m.Sender != null ? $"{m.Sender.FirstName} {m.Sender.LastName}" : null,
                SenderEmail = m.Sender?.Email,
                Content = m.Content,
                ContentHtml = m.ContentHtml,
                MessageType = m.MessageType,
                IsStaffReply = m.IsStaffReply,
                IsInternalNote = m.IsInternalNote,
                CreatedDate = m.CreatedDate,
                Attachments = m.Attachments?.Select(a => new TicketAttachmentViewModel
                {
                    Id = a.Id,
                    OriginalFileName = a.OriginalFileName,
                    FileExtension = a.FileExtension,
                    FileSize = a.FileSize,
                    ContentType = a.ContentType,
                    IsImage = a.IsImage,
                    DownloadCount = a.DownloadCount
                }).ToList() ?? new List<TicketAttachmentViewModel>()
            }).ToList();
        }

        // تاریخچه ارجاع (فقط برای ادمین)
        if (includeInternalNotes && ticket.AssignmentHistory != null)
        {
            vm.AssignmentHistory = ticket.AssignmentHistory
                .OrderByDescending(h => h.CreatedDate)
                .Select(h => new TicketAssignmentHistoryViewModel
                {
                    Id = h.Id,
                    FromDepartmentName = GetDepartmentName(h.FromDepartment),
                    ToDepartmentName = GetDepartmentName(h.ToDepartment),
                    FromUserName = h.FromUser != null ? $"{h.FromUser.FirstName} {h.FromUser.LastName}" : null,
                    ToUserName = h.ToUser != null ? $"{h.ToUser.FirstName} {h.ToUser.LastName}" : null,
                    AssignedByUserName = h.AssignedByUser != null ? $"{h.AssignedByUser.FirstName} {h.AssignedByUser.LastName}" : null,
                    Comments = h.Comments,
                    ActionType = h.ActionType,
                    CreatedDate = h.CreatedDate
                }).ToList();
        }

        return vm;
    }

    /// <summary>
    /// تبدیل تیکت به ویومدل لیست
    /// </summary>
    private TicketListViewModel MapToListViewModel(WebTicket ticket)
    {
        return new TicketListViewModel
        {
            Id = ticket.Id,
            TicketNumber = ticket.TicketNumber,
            Subject = ticket.Subject,
            UserFullName = ticket.User != null ? $"{ticket.User.FirstName} {ticket.User.LastName}" : null,
            StatusName = ticket.Status?.DisplayName,
            StatusColor = ticket.Status?.ColorClass,
            StatusIcon = ticket.Status?.IconClass,
            PriorityName = ticket.Priority?.DisplayName,
            PriorityColor = ticket.Priority?.ColorClass,
            CategoryName = ticket.Category?.Name,
            CurrentDepartmentName = GetDepartmentName(ticket.CurrentDepartment),
            AssignedToUserName = ticket.AssignedToUser != null ? $"{ticket.AssignedToUser.FirstName} {ticket.AssignedToUser.LastName}" : null,
            CreatedDate = ticket.CreatedDate,
            LastReplyDate = ticket.LastReplyDate,
            MessageCount = ticket.MessageCount,
            HasAttachment = ticket.HasAttachment,
            IsFirstResponseSlaBreached = ticket.IsFirstResponseSlaBreached,
            IsResolutionSlaBreached = ticket.IsResolutionSlaBreached,
            OrderId = ticket.OrderId,
            ServiceId = ticket.ServiceId
        };
    }

    #endregion
}
