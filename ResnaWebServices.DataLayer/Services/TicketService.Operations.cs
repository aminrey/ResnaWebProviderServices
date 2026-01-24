using Microsoft.AspNetCore.Http;
using ResnaWebServices.CommonLayer.Enums;
using ResnaWebServices.DataLayer.Entities.Ticketing;
using ResnaWebServices.DataLayer.ViewModels;

namespace ResnaWebServices.DataLayer.Services;

/// <summary>
/// بخش دوم سرویس تیکتینگ - عملیات تیکت و پیام
/// </summary>
public partial class TicketService
{
    #region تیکت

    /// <summary>
    /// ایجاد تیکت جدید
    /// </summary>
    public async Task<TicketViewModel> CreateTicketAsync(int userId, CreateTicketDto dto, string? ipAddress = null)
    {
        // بررسی محدودیت تعداد تیکت باز
        var settings = await _unitOfWork.TicketSettings.GetAllSettingsAsync();
        var openCount = await _unitOfWork.Tickets.CountOpenTicketsAsync(userId);
        if (openCount >= settings.MaxOpenTicketsPerUser)
        {
            throw new InvalidOperationException($"شما حداکثر {settings.MaxOpenTicketsPerUser} تیکت باز می‌توانید داشته باشید.");
        }

        // دریافت وضعیت اولیه (Open)
        var openStatus = await _unitOfWork.TicketStatuses.GetByKeyAsync(TicketStatusKeys.Open);
        if (openStatus == null)
            throw new InvalidOperationException("وضعیت Open یافت نشد. لطفاً Seed Data را اجرا کنید.");

        // دریافت اولویت
        var priority = await _unitOfWork.TicketPriorities.GetByIdAsync(dto.PriorityId);
        if (priority == null)
            throw new InvalidOperationException("اولویت انتخاب شده معتبر نیست.");

        // تولید شماره تیکت
        var ticketNumber = await _unitOfWork.Tickets.GenerateTicketNumberAsync();

        // ایجاد تیکت
        var ticket = new WebTicket
        {
            TicketNumber = ticketNumber,
            Subject = dto.Subject,
            UserId = userId,
            StatusId = openStatus.Id,
            PriorityId = dto.PriorityId,
            CategoryId = dto.CategoryId,
            OrderId = dto.OrderId,
            ServiceId = dto.ServiceId,
            ProductItemId = dto.ProductItemId,
            CurrentDepartment = OrderApprovalSteps.None, // پشتیبانی عمومی
            CustomerIp = ipAddress,
            MessageCount = 1
        };

        // محاسبه SLA (اگر تنظیم شده)
        // TODO: پیاده‌سازی SLA در آینده
        if (priority.FirstResponseDueHours.HasValue)
        {
            ticket.FirstResponseDueDate = DateTime.Now.AddHours(priority.FirstResponseDueHours.Value);
        }
        if (priority.ResolutionDueHours.HasValue)
        {
            ticket.ResolutionDueDate = DateTime.Now.AddHours(priority.ResolutionDueHours.Value);
        }

        await _unitOfWork.Tickets.AddAsync(ticket);
        await _unitOfWork.SaveChangesAsync();

        // ایجاد پیام اولیه
        var message = new WebTicketMessage
        {
            TicketId = ticket.Id,
            SenderId = userId,
            Content = dto.Content,
            MessageType = TicketMessageType.Initial,
            IsStaffReply = false,
            SenderIp = ipAddress
        };

        await _unitOfWork.TicketMessages.AddAsync(message);

        // ثبت تاریخچه ایجاد
        var history = new WebTicketAssignmentHistory
        {
            TicketId = ticket.Id,
            FromDepartment = OrderApprovalSteps.None,
            ToDepartment = OrderApprovalSteps.None,
            AssignedByUserId = userId,
            ActionType = AssignmentActionType.Created,
            Comments = "ایجاد تیکت"
        };

        await _unitOfWork.TicketAssignmentHistory.AddAsync(history);
        await _unitOfWork.SaveChangesAsync();

        // TODO: ارسال اعلان به پشتیبانی

        // دریافت و برگرداندن تیکت کامل
        var result = await _unitOfWork.Tickets.GetWithDetailsAsync(ticket.Id);
        return MapToViewModel(result!);
    }

    /// <summary>
    /// دریافت تیکت با شناسه
    /// </summary>
    public async Task<TicketViewModel?> GetTicketAsync(int ticketId, bool includeInternalNotes = false)
    {
        var ticket = await _unitOfWork.Tickets.GetWithDetailsAsync(ticketId);
        if (ticket == null) return null;

        return MapToViewModel(ticket, includeInternalNotes);
    }

    /// <summary>
    /// دریافت تیکت با شماره
    /// </summary>
    public async Task<TicketViewModel?> GetTicketByNumberAsync(string ticketNumber, bool includeInternalNotes = false)
    {
        var ticket = await _unitOfWork.Tickets.GetByNumberAsync(ticketNumber);
        if (ticket == null) return null;

        // دریافت جزئیات کامل
        var fullTicket = await _unitOfWork.Tickets.GetWithDetailsAsync(ticket.Id);
        return MapToViewModel(fullTicket!, includeInternalNotes);
    }

    /// <summary>
    /// دریافت تیکت‌های کاربر
    /// </summary>
    public async Task<List<TicketListViewModel>> GetUserTicketsAsync(int userId)
    {
        var tickets = await _unitOfWork.Tickets.GetUserTicketsAsync(userId);
        return tickets.Select(MapToListViewModel).ToList();
    }

    /// <summary>
    /// جستجو و فیلتر تیکت‌ها (AdminArea)
    /// </summary>
    public async Task<PagedTicketResult> SearchTicketsAsync(TicketFilterDto filter)
    {
        var (items, totalCount) = await _unitOfWork.Tickets.SearchTicketsAsync(filter);

        return new PagedTicketResult
        {
            Items = items.Select(MapToListViewModel).ToList(),
            TotalCount = totalCount,
            Page = filter.Page,
            PageSize = filter.PageSize
        };
    }

    /// <summary>
    /// دریافت تیکت‌های یک بخش
    /// </summary>
    public async Task<List<TicketListViewModel>> GetDepartmentTicketsAsync(OrderApprovalSteps department)
    {
        var tickets = await _unitOfWork.Tickets.GetDepartmentTicketsAsync(department);
        return tickets.Select(MapToListViewModel).ToList();
    }

    /// <summary>
    /// شمارش تیکت‌های یک بخش
    /// </summary>
    public async Task<int> CountDepartmentTicketsAsync(OrderApprovalSteps department)
    {
        return await _unitOfWork.Tickets.CountDepartmentTicketsAsync(department);
    }

    /// <summary>
    /// بررسی مالکیت تیکت
    /// </summary>
    public async Task<bool> IsTicketOwnerAsync(int ticketId, int userId)
    {
        return await _unitOfWork.Tickets.IsTicketOwnerAsync(ticketId, userId);
    }

    #endregion

    #region پیام

    /// <summary>
    /// افزودن پیام به تیکت
    /// </summary>
    public async Task<TicketMessageViewModel> AddMessageAsync(int userId, AddTicketMessageDto dto, bool isStaffReply = false, string? ipAddress = null)
    {
        var ticket = await _unitOfWork.Tickets.GetByIdAsync(dto.TicketId);
        if (ticket == null)
            throw new InvalidOperationException("تیکت یافت نشد.");

        // بررسی دسترسی (مالک یا پشتیبانی)
        if (!isStaffReply && ticket.UserId != userId)
            throw new UnauthorizedAccessException("شما مجاز به پاسخ در این تیکت نیستید.");

        // بررسی وضعیت تیکت (اگر بسته است، بازگشایی شود)
        var status = await _unitOfWork.TicketStatuses.GetByIdAsync(ticket.StatusId);
        if (status?.IsFinal == true)
        {
            // بازگشایی تیکت
            var reopenedStatus = await _unitOfWork.TicketStatuses.GetByKeyAsync(TicketStatusKeys.Reopened);
            if (reopenedStatus != null)
            {
                ticket.StatusId = reopenedStatus.Id;
                ticket.ClosedDate = null;
                ticket.ClosedByUserId = null;
            }
        }

        // ایجاد پیام
        var message = new WebTicketMessage
        {
            TicketId = dto.TicketId,
            SenderId = userId,
            Content = dto.Content,
            MessageType = dto.IsInternalNote ? TicketMessageType.InternalNote : TicketMessageType.Reply,
            IsStaffReply = isStaffReply,
            IsInternalNote = dto.IsInternalNote,
            SenderIp = ipAddress
        };

        await _unitOfWork.TicketMessages.AddAsync(message);

        // به‌روزرسانی آمار تیکت
        ticket.MessageCount++;
        ticket.ModifiedDate = DateTime.Now;

        if (isStaffReply && !dto.IsInternalNote)
        {
            ticket.LastReplyDate = DateTime.Now;

            // تغییر وضعیت به "منتظر پاسخ مشتری"
            var waitingStatus = await _unitOfWork.TicketStatuses.GetByKeyAsync(TicketStatusKeys.WaitingForCustomer);
            if (waitingStatus != null && !status!.IsFinal)
            {
                ticket.StatusId = waitingStatus.Id;
            }
        }
        else if (!isStaffReply)
        {
            ticket.LastCustomerReplyDate = DateTime.Now;

            // تغییر وضعیت به "در حال بررسی" اگر منتظر پاسخ مشتری بود
            if (status?.Key == TicketStatusKeys.WaitingForCustomer)
            {
                var inProgressStatus = await _unitOfWork.TicketStatuses.GetByKeyAsync(TicketStatusKeys.InProgress);
                if (inProgressStatus != null)
                {
                    ticket.StatusId = inProgressStatus.Id;
                }
            }
        }

        _unitOfWork.Tickets.Update(ticket);
        await _unitOfWork.SaveChangesAsync();

        // TODO: ارسال اعلان

        // دریافت پیام کامل
        var result = await _unitOfWork.TicketMessages.GetWithAttachmentsAsync(message.Id);
        return new TicketMessageViewModel
        {
            Id = result!.Id,
            TicketId = result.TicketId,
            SenderId = result.SenderId,
            SenderName = result.Sender != null ? $"{result.Sender.FirstName} {result.Sender.LastName}" : null,
            Content = result.Content,
            MessageType = result.MessageType,
            IsStaffReply = result.IsStaffReply,
            IsInternalNote = result.IsInternalNote,
            CreatedDate = result.CreatedDate,
            Attachments = new List<TicketAttachmentViewModel>()
        };
    }

    /// <summary>
    /// افزودن یادداشت داخلی (فقط ادمین)
    /// </summary>
    public async Task<TicketMessageViewModel> AddInternalNoteAsync(int adminUserId, int ticketId, string content)
    {
        return await AddMessageAsync(adminUserId, new AddTicketMessageDto
        {
            TicketId = ticketId,
            Content = content,
            IsInternalNote = true
        }, isStaffReply: true);
    }

    #endregion
}
