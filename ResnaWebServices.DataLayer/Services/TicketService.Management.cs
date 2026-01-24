using Microsoft.AspNetCore.Http;
using ResnaWebServices.CommonLayer.Enums;
using ResnaWebServices.DataLayer.Entities.Ticketing;
using ResnaWebServices.DataLayer.ViewModels;

namespace ResnaWebServices.DataLayer.Services;

/// <summary>
/// بخش سوم سرویس تیکتینگ - ارجاع، وضعیت و فایل
/// </summary>
public partial class TicketService
{
    #region ارجاع و تخصیص

    /// <summary>
    /// ارجاع تیکت به بخش دیگر
    /// </summary>
    public async Task<TicketViewModel> AssignTicketAsync(int adminUserId, AssignTicketDto dto)
    {
        var ticket = await _unitOfWork.Tickets.GetByIdAsync(dto.TicketId);
        if (ticket == null)
            throw new InvalidOperationException("تیکت یافت نشد.");

        // ثبت تاریخچه
        var history = new WebTicketAssignmentHistory
        {
            TicketId = dto.TicketId,
            FromDepartment = ticket.CurrentDepartment,
            ToDepartment = dto.ToDepartment,
            FromUserId = ticket.AssignedToUserId,
            ToUserId = dto.ToUserId,
            AssignedByUserId = adminUserId,
            ActionType = AssignmentActionType.Transfer,
            Comments = dto.Comments
        };

        await _unitOfWork.TicketAssignmentHistory.AddAsync(history);

        // به‌روزرسانی تیکت
        ticket.CurrentDepartment = dto.ToDepartment;
        ticket.AssignedToUserId = dto.ToUserId;
        ticket.LastAssignmentDate = DateTime.Now;
        ticket.ModifiedDate = DateTime.Now;

        // تغییر وضعیت به "منتظر بررسی داخلی"
        var waitingStatus = await _unitOfWork.TicketStatuses.GetByKeyAsync(TicketStatusKeys.WaitingForInternal);
        if (waitingStatus != null)
        {
            var currentStatus = await _unitOfWork.TicketStatuses.GetByIdAsync(ticket.StatusId);
            if (currentStatus != null && !currentStatus.IsFinal)
            {
                ticket.StatusId = waitingStatus.Id;
            }
        }

        _unitOfWork.Tickets.Update(ticket);
        await _unitOfWork.SaveChangesAsync();

        // افزودن پیام سیستمی
        var departmentName = GetDepartmentName(dto.ToDepartment);
        var systemMessage = new WebTicketMessage
        {
            TicketId = dto.TicketId,
            SenderId = adminUserId,
            Content = $"تیکت به بخش «{departmentName}» ارجاع داده شد." + (string.IsNullOrEmpty(dto.Comments) ? "" : $"\nتوضیحات: {dto.Comments}"),
            MessageType = TicketMessageType.System,
            IsStaffReply = true,
            IsInternalNote = true // پیام سیستمی فقط برای ادمین
        };

        await _unitOfWork.TicketMessages.AddAsync(systemMessage);
        await _unitOfWork.SaveChangesAsync();

        // TODO: ارسال اعلان به بخش جدید

        var result = await _unitOfWork.Tickets.GetWithDetailsAsync(ticket.Id);
        return MapToViewModel(result!, true);
    }

    /// <summary>
    /// تخصیص تیکت به کاربر خاص
    /// </summary>
    public async Task<TicketViewModel> AssignToUserAsync(int adminUserId, int ticketId, int toUserId, string? comments = null)
    {
        var ticket = await _unitOfWork.Tickets.GetByIdAsync(ticketId);
        if (ticket == null)
            throw new InvalidOperationException("تیکت یافت نشد.");

        // ثبت تاریخچه
        var history = new WebTicketAssignmentHistory
        {
            TicketId = ticketId,
            FromDepartment = ticket.CurrentDepartment,
            ToDepartment = ticket.CurrentDepartment, // بخش تغییر نمی‌کند
            FromUserId = ticket.AssignedToUserId,
            ToUserId = toUserId,
            AssignedByUserId = adminUserId,
            ActionType = AssignmentActionType.AssignToUser,
            Comments = comments
        };

        await _unitOfWork.TicketAssignmentHistory.AddAsync(history);

        // به‌روزرسانی تیکت
        ticket.AssignedToUserId = toUserId;
        ticket.LastAssignmentDate = DateTime.Now;
        ticket.ModifiedDate = DateTime.Now;

        _unitOfWork.Tickets.Update(ticket);
        await _unitOfWork.SaveChangesAsync();

        // TODO: ارسال اعلان به کاربر مسئول

        var result = await _unitOfWork.Tickets.GetWithDetailsAsync(ticket.Id);
        return MapToViewModel(result!, true);
    }

    /// <summary>
    /// آزادسازی تیکت
    /// </summary>
    public async Task<TicketViewModel> UnassignTicketAsync(int adminUserId, int ticketId, string? comments = null)
    {
        var ticket = await _unitOfWork.Tickets.GetByIdAsync(ticketId);
        if (ticket == null)
            throw new InvalidOperationException("تیکت یافت نشد.");

        // ثبت تاریخچه
        var history = new WebTicketAssignmentHistory
        {
            TicketId = ticketId,
            FromDepartment = ticket.CurrentDepartment,
            ToDepartment = ticket.CurrentDepartment,
            FromUserId = ticket.AssignedToUserId,
            ToUserId = null,
            AssignedByUserId = adminUserId,
            ActionType = AssignmentActionType.Unassign,
            Comments = comments
        };

        await _unitOfWork.TicketAssignmentHistory.AddAsync(history);

        // به‌روزرسانی تیکت
        ticket.AssignedToUserId = null;
        ticket.LastAssignmentDate = DateTime.Now;
        ticket.ModifiedDate = DateTime.Now;

        _unitOfWork.Tickets.Update(ticket);
        await _unitOfWork.SaveChangesAsync();

        var result = await _unitOfWork.Tickets.GetWithDetailsAsync(ticket.Id);
        return MapToViewModel(result!, true);
    }

    #endregion

    #region تغییر وضعیت

    /// <summary>
    /// تغییر وضعیت تیکت
    /// </summary>
    public async Task<TicketViewModel> ChangeStatusAsync(int adminUserId, ChangeTicketStatusDto dto)
    {
        var ticket = await _unitOfWork.Tickets.GetByIdAsync(dto.TicketId);
        if (ticket == null)
            throw new InvalidOperationException("تیکت یافت نشد.");

        var newStatus = await _unitOfWork.TicketStatuses.GetByIdAsync(dto.NewStatusId);
        if (newStatus == null)
            throw new InvalidOperationException("وضعیت انتخاب شده معتبر نیست.");

        var oldStatusId = ticket.StatusId;

        // به‌روزرسانی وضعیت
        ticket.StatusId = dto.NewStatusId;
        ticket.ModifiedDate = DateTime.Now;

        if (newStatus.IsFinal)
        {
            ticket.ClosedDate = DateTime.Now;
            ticket.ClosedByUserId = adminUserId;
        }

        _unitOfWork.Tickets.Update(ticket);

        // افزودن پیام سیستمی
        var systemMessage = new WebTicketMessage
        {
            TicketId = dto.TicketId,
            SenderId = adminUserId,
            Content = $"وضعیت تیکت به «{newStatus.DisplayName}» تغییر یافت." + (string.IsNullOrEmpty(dto.Comments) ? "" : $"\nتوضیحات: {dto.Comments}"),
            MessageType = TicketMessageType.System,
            IsStaffReply = true,
            IsInternalNote = false // این پیام برای مشتری هم نمایش داده شود
        };

        await _unitOfWork.TicketMessages.AddAsync(systemMessage);
        ticket.MessageCount++;
        
        await _unitOfWork.SaveChangesAsync();

        // TODO: ارسال اعلان به مشتری

        var result = await _unitOfWork.Tickets.GetWithDetailsAsync(ticket.Id);
        return MapToViewModel(result!, true);
    }

    /// <summary>
    /// بستن تیکت
    /// </summary>
    public async Task<TicketViewModel> CloseTicketAsync(int userId, int ticketId, string? comments = null)
    {
        var closedStatus = await _unitOfWork.TicketStatuses.GetByKeyAsync(TicketStatusKeys.Closed);
        if (closedStatus == null)
            throw new InvalidOperationException("وضعیت Closed یافت نشد.");

        return await ChangeStatusAsync(userId, new ChangeTicketStatusDto
        {
            TicketId = ticketId,
            NewStatusId = closedStatus.Id,
            Comments = comments ?? "تیکت بسته شد."
        });
    }

    /// <summary>
    /// بازگشایی تیکت
    /// </summary>
    public async Task<TicketViewModel> ReopenTicketAsync(int userId, int ticketId, string? comments = null)
    {
        var reopenedStatus = await _unitOfWork.TicketStatuses.GetByKeyAsync(TicketStatusKeys.Reopened);
        if (reopenedStatus == null)
            throw new InvalidOperationException("وضعیت Reopened یافت نشد.");

        var ticket = await _unitOfWork.Tickets.GetByIdAsync(ticketId);
        if (ticket == null)
            throw new InvalidOperationException("تیکت یافت نشد.");

        // پاک کردن تاریخ بسته شدن
        ticket.ClosedDate = null;
        ticket.ClosedByUserId = null;

        return await ChangeStatusAsync(userId, new ChangeTicketStatusDto
        {
            TicketId = ticketId,
            NewStatusId = reopenedStatus.Id,
            Comments = comments ?? "تیکت مجدداً باز شد."
        });
    }

    #endregion

    #region فایل

    /// <summary>
    /// آپلود فایل ضمیمه
    /// </summary>
    public async Task<TicketAttachmentViewModel> UploadAttachmentAsync(int userId, int messageId, IFormFile file)
    {
        // دریافت تنظیمات
        var settings = await _unitOfWork.TicketSettings.GetAllSettingsAsync();

        // اعتبارسنجی حجم فایل
        var maxSizeBytes = settings.MaxFileSizeMB * 1024 * 1024;
        if (file.Length > maxSizeBytes)
            throw new InvalidOperationException($"حجم فایل نباید بیشتر از {settings.MaxFileSizeMB} مگابایت باشد.");

        // اعتبارسنجی پسوند
        var extension = Path.GetExtension(file.FileName).ToLower().TrimStart('.');
        var allowedExtensions = settings.AllowedExtensions.Split(',').Select(e => e.Trim().ToLower()).ToList();
        if (!allowedExtensions.Contains(extension))
            throw new InvalidOperationException($"پسوند فایل {extension} مجاز نیست. پسوندهای مجاز: {settings.AllowedExtensions}");

        // دریافت پیام
        var message = await _unitOfWork.TicketMessages.GetByIdAsync(messageId);
        if (message == null)
            throw new InvalidOperationException("پیام یافت نشد.");

        // بررسی تعداد فایل‌ها
        var existingCount = (await _unitOfWork.TicketAttachments.GetMessageAttachmentsAsync(messageId)).Count();
        if (existingCount >= settings.MaxFilesPerMessage)
            throw new InvalidOperationException($"حداکثر {settings.MaxFilesPerMessage} فایل می‌توان به هر پیام ضمیمه کرد.");

        // تولید نام فایل
        var storedFileName = $"{Guid.NewGuid()}.{extension}";
        var relativePath = Path.Combine(settings.UploadPath, DateTime.Now.ToString("yyyy/MM"));
        var fullPath = Path.Combine(_environment.ContentRootPath, "wwwroot", relativePath);

        // ایجاد پوشه
        if (!Directory.Exists(fullPath))
            Directory.CreateDirectory(fullPath);

        // ذخیره فایل
        var filePath = Path.Combine(fullPath, storedFileName);
        using (var stream = new FileStream(filePath, FileMode.Create))
        {
            await file.CopyToAsync(stream);
        }

        // تشخیص تصویر
        var imageExtensions = new[] { "jpg", "jpeg", "png", "gif", "bmp", "webp" };
        var isImage = imageExtensions.Contains(extension);

        // ایجاد رکورد
        var attachment = new WebTicketAttachment
        {
            MessageId = messageId,
            OriginalFileName = file.FileName,
            StoredFileName = storedFileName,
            FilePath = Path.Combine(relativePath, storedFileName).Replace("\\", "/"),
            FileExtension = extension,
            ContentType = file.ContentType,
            FileSize = file.Length,
            UploadedByUserId = userId,
            IsImage = isImage
        };

        await _unitOfWork.TicketAttachments.AddAsync(attachment);

        // به‌روزرسانی آمار تیکت
        var ticket = await _unitOfWork.Tickets.GetByIdAsync(message.TicketId);
        if (ticket != null)
        {
            ticket.AttachmentCount++;
            ticket.HasAttachment = true;
            _unitOfWork.Tickets.Update(ticket);
        }

        await _unitOfWork.SaveChangesAsync();

        return new TicketAttachmentViewModel
        {
            Id = attachment.Id,
            OriginalFileName = attachment.OriginalFileName,
            FileExtension = attachment.FileExtension,
            FileSize = attachment.FileSize,
            ContentType = attachment.ContentType,
            IsImage = attachment.IsImage,
            DownloadCount = 0
        };
    }

    /// <summary>
    /// دریافت فایل برای دانلود
    /// </summary>
    public async Task<(byte[] Content, string FileName, string ContentType)?> GetAttachmentForDownloadAsync(int attachmentId, int userId, bool isAdmin = false)
    {
        var attachment = await _unitOfWork.TicketAttachments.GetByIdAsync(attachmentId);
        if (attachment == null)
            return null;

        // بررسی دسترسی
        var message = await _unitOfWork.TicketMessages.GetByIdAsync(attachment.MessageId);
        if (message == null)
            return null;

        var ticket = await _unitOfWork.Tickets.GetByIdAsync(message.TicketId);
        if (ticket == null)
            return null;

        // اگر ادمین نیست، فقط مالک تیکت می‌تواند دانلود کند
        if (!isAdmin && ticket.UserId != userId)
            return null;

        // فایل‌های یادداشت داخلی فقط برای ادمین
        if (message.IsInternalNote && !isAdmin)
            return null;

        // خواندن فایل
        var filePath = Path.Combine(_environment.ContentRootPath, "wwwroot", attachment.FilePath);
        if (!File.Exists(filePath))
            return null;

        var content = await File.ReadAllBytesAsync(filePath);

        // افزایش شمارنده
        await _unitOfWork.TicketAttachments.IncrementDownloadCountAsync(attachmentId);
        await _unitOfWork.SaveChangesAsync();

        return (content, attachment.OriginalFileName, attachment.ContentType ?? "application/octet-stream");
    }

    #endregion

    #region Lookup

    /// <summary>
    /// دریافت لیست وضعیت‌ها
    /// </summary>
    public async Task<List<TicketStatusViewModel>> GetStatusesAsync()
    {
        var statuses = await _unitOfWork.TicketStatuses.GetActiveStatusesAsync();
        return statuses.Select(s => new TicketStatusViewModel
        {
            Id = s.Id,
            Key = s.Key,
            DisplayName = s.DisplayName,
            IconClass = s.IconClass,
            ColorClass = s.ColorClass,
            IsFinal = s.IsFinal
        }).ToList();
    }

    /// <summary>
    /// دریافت لیست اولویت‌ها
    /// </summary>
    public async Task<List<TicketPriorityViewModel>> GetPrioritiesAsync()
    {
        var priorities = await _unitOfWork.TicketPriorities.GetActivePrioritiesAsync();
        return priorities.Select(p => new TicketPriorityViewModel
        {
            Id = p.Id,
            Key = p.Key,
            DisplayName = p.DisplayName,
            IconClass = p.IconClass,
            ColorClass = p.ColorClass,
            SortValue = p.SortValue
        }).ToList();
    }

    /// <summary>
    /// دریافت لیست دسته‌بندی‌ها
    /// </summary>
    public async Task<List<TicketCategoryViewModel>> GetCategoriesAsync()
    {
        var categories = await _unitOfWork.TicketCategories.GetActiveCategoriesAsync();
        return categories.Select(c => new TicketCategoryViewModel
        {
            Id = c.Id,
            Name = c.Name,
            NameEn = c.NameEn,
            IconClass = c.IconClass,
            ParentId = c.ParentId
        }).ToList();
    }

    /// <summary>
    /// دریافت تنظیمات
    /// </summary>
    public async Task<TicketSettingsViewModel> GetSettingsAsync()
    {
        return await _unitOfWork.TicketSettings.GetAllSettingsAsync();
    }

    #endregion
}
