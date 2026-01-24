using Microsoft.EntityFrameworkCore;
using ResnaWebServices.CommonLayer.Enums;
using ResnaWebServices.DataLayer.Context;
using ResnaWebServices.DataLayer.Entities.Ticketing;
using ResnaWebServices.DataLayer.Interfaces;
using ResnaWebServices.DataLayer.ViewModels;

namespace ResnaWebServices.DataLayer.Repositories;

#region ریپازیتوری وضعیت تیکت

/// <summary>
/// ریپازیتوری وضعیت تیکت
/// </summary>
public class WebTicketStatusRepository : GenericRepository<WebTicketStatus>, IWebTicketStatusRepository
{
    public WebTicketStatusRepository(ApplicationDbContext context) : base(context)
    {
    }

    /// <summary>
    /// دریافت وضعیت با کلید
    /// </summary>
    public async Task<WebTicketStatus?> GetByKeyAsync(string key)
    {
        return await _dbSet.FirstOrDefaultAsync(x => x.Key == key && !x.IsDeleted);
    }

    /// <summary>
    /// دریافت همه وضعیت‌های فعال
    /// </summary>
    public async Task<IEnumerable<WebTicketStatus>> GetActiveStatusesAsync()
    {
        return await _dbSet
            .Where(x => x.IsActive && !x.IsDeleted)
            .OrderBy(x => x.DisplayOrder)
            .ToListAsync();
    }
}

#endregion

#region ریپازیتوری اولویت تیکت

/// <summary>
/// ریپازیتوری اولویت تیکت
/// </summary>
public class WebTicketPriorityRepository : GenericRepository<WebTicketPriority>, IWebTicketPriorityRepository
{
    public WebTicketPriorityRepository(ApplicationDbContext context) : base(context)
    {
    }

    /// <summary>
    /// دریافت اولویت با کلید
    /// </summary>
    public async Task<WebTicketPriority?> GetByKeyAsync(string key)
    {
        return await _dbSet.FirstOrDefaultAsync(x => x.Key == key && !x.IsDeleted);
    }

    /// <summary>
    /// دریافت همه اولویت‌های فعال
    /// </summary>
    public async Task<IEnumerable<WebTicketPriority>> GetActivePrioritiesAsync()
    {
        return await _dbSet
            .Where(x => x.IsActive && !x.IsDeleted)
            .OrderBy(x => x.DisplayOrder)
            .ToListAsync();
    }
}

#endregion

#region ریپازیتوری دسته‌بندی تیکت

/// <summary>
/// ریپازیتوری دسته‌بندی تیکت
/// </summary>
public class WebTicketCategoryRepository : GenericRepository<WebTicketCategory>, IWebTicketCategoryRepository
{
    public WebTicketCategoryRepository(ApplicationDbContext context) : base(context)
    {
    }

    /// <summary>
    /// دریافت دسته‌بندی‌های فعال
    /// </summary>
    public async Task<IEnumerable<WebTicketCategory>> GetActiveCategoriesAsync()
    {
        return await _dbSet
            .Where(x => x.IsActive && !x.IsDeleted)
            .OrderBy(x => x.DisplayOrder)
            .ToListAsync();
    }

    /// <summary>
    /// دریافت دسته‌بندی‌های اصلی (بدون والد)
    /// </summary>
    public async Task<IEnumerable<WebTicketCategory>> GetRootCategoriesAsync()
    {
        return await _dbSet
            .Where(x => x.ParentId == null && x.IsActive && !x.IsDeleted)
            .OrderBy(x => x.DisplayOrder)
            .ToListAsync();
    }

    /// <summary>
    /// دریافت زیردسته‌ها
    /// </summary>
    public async Task<IEnumerable<WebTicketCategory>> GetChildCategoriesAsync(int parentId)
    {
        return await _dbSet
            .Where(x => x.ParentId == parentId && x.IsActive && !x.IsDeleted)
            .OrderBy(x => x.DisplayOrder)
            .ToListAsync();
    }
}

#endregion

#region ریپازیتوری تنظیمات تیکت

/// <summary>
/// ریپازیتوری تنظیمات تیکت
/// </summary>
public class WebTicketSettingsRepository : GenericRepository<WebTicketSettings>, IWebTicketSettingsRepository
{
    public WebTicketSettingsRepository(ApplicationDbContext context) : base(context)
    {
    }

    /// <summary>
    /// دریافت تنظیم با کلید
    /// </summary>
    public async Task<WebTicketSettings?> GetByKeyAsync(string key)
    {
        return await _dbSet.FirstOrDefaultAsync(x => x.Key == key && !x.IsDeleted);
    }

    /// <summary>
    /// دریافت مقدار تنظیم با کلید
    /// </summary>
    public async Task<string?> GetValueAsync(string key)
    {
        var setting = await GetByKeyAsync(key);
        return setting?.Value;
    }

    /// <summary>
    /// ذخیره تنظیم
    /// </summary>
    public async Task SetValueAsync(string key, string value)
    {
        var setting = await GetByKeyAsync(key);
        if (setting != null)
        {
            setting.Value = value;
            setting.ModifiedDate = DateTime.Now;
            Update(setting);
        }
        else
        {
            // اگر تنظیم وجود نداشت، ایجاد کن
            await AddAsync(new WebTicketSettings
            {
                Key = key,
                Value = value,
                DisplayName = key,
                ValueType = "Text"
            });
        }
    }

    /// <summary>
    /// دریافت همه تنظیمات
    /// </summary>
    public async Task<TicketSettingsViewModel> GetAllSettingsAsync()
    {
        var settings = await _dbSet.Where(x => !x.IsDeleted).ToListAsync();
        var result = new TicketSettingsViewModel();

        foreach (var setting in settings)
        {
            switch (setting.Key)
            {
                case TicketSettingsKeys.MaxFileSizeMB:
                    if (int.TryParse(setting.Value, out var maxSize))
                        result.MaxFileSizeMB = maxSize;
                    break;
                case TicketSettingsKeys.AllowedFileExtensions:
                    result.AllowedExtensions = setting.Value;
                    break;
                case TicketSettingsKeys.MaxFilesPerMessage:
                    if (int.TryParse(setting.Value, out var maxFiles))
                        result.MaxFilesPerMessage = maxFiles;
                    break;
                case TicketSettingsKeys.MaxOpenTicketsPerUser:
                    if (int.TryParse(setting.Value, out var maxTickets))
                        result.MaxOpenTicketsPerUser = maxTickets;
                    break;
                case TicketSettingsKeys.UploadPath:
                    result.UploadPath = setting.Value;
                    break;
            }
        }

        return result;
    }
}

#endregion

#region ریپازیتوری پیام تیکت

/// <summary>
/// ریپازیتوری پیام تیکت
/// </summary>
public class WebTicketMessageRepository : GenericRepository<WebTicketMessage>, IWebTicketMessageRepository
{
    public WebTicketMessageRepository(ApplicationDbContext context) : base(context)
    {
    }

    /// <summary>
    /// دریافت پیام‌های تیکت
    /// </summary>
    public async Task<IEnumerable<WebTicketMessage>> GetTicketMessagesAsync(int ticketId, bool includeInternalNotes = false)
    {
        var query = _dbSet
            .Include(m => m.Sender)
            .Include(m => m.Attachments)
            .Where(m => m.TicketId == ticketId && !m.IsDeleted);

        // اگر یادداشت‌های داخلی نباید نمایش داده شود
        if (!includeInternalNotes)
        {
            query = query.Where(m => !m.IsInternalNote);
        }

        return await query
            .OrderBy(m => m.CreatedDate)
            .ToListAsync();
    }

    /// <summary>
    /// دریافت پیام با فایل‌ها
    /// </summary>
    public async Task<WebTicketMessage?> GetWithAttachmentsAsync(int messageId)
    {
        return await _dbSet
            .Include(m => m.Attachments)
            .Include(m => m.Sender)
            .FirstOrDefaultAsync(m => m.Id == messageId && !m.IsDeleted);
    }

    /// <summary>
    /// شمارش پیام‌های تیکت
    /// </summary>
    public async Task<int> CountTicketMessagesAsync(int ticketId)
    {
        return await _dbSet.CountAsync(m => m.TicketId == ticketId && !m.IsDeleted);
    }
}

#endregion

#region ریپازیتوری فایل ضمیمه

/// <summary>
/// ریپازیتوری فایل ضمیمه تیکت
/// </summary>
public class WebTicketAttachmentRepository : GenericRepository<WebTicketAttachment>, IWebTicketAttachmentRepository
{
    public WebTicketAttachmentRepository(ApplicationDbContext context) : base(context)
    {
    }

    /// <summary>
    /// دریافت فایل‌های یک پیام
    /// </summary>
    public async Task<IEnumerable<WebTicketAttachment>> GetMessageAttachmentsAsync(int messageId)
    {
        return await _dbSet
            .Where(a => a.MessageId == messageId && !a.IsDeleted)
            .ToListAsync();
    }

    /// <summary>
    /// دریافت فایل‌های یک تیکت
    /// </summary>
    public async Task<IEnumerable<WebTicketAttachment>> GetTicketAttachmentsAsync(int ticketId)
    {
        return await _dbSet
            .Include(a => a.Message)
            .Where(a => a.Message.TicketId == ticketId && !a.IsDeleted)
            .ToListAsync();
    }

    /// <summary>
    /// افزایش شمارنده دانلود
    /// </summary>
    public async Task IncrementDownloadCountAsync(int attachmentId)
    {
        var attachment = await GetByIdAsync(attachmentId);
        if (attachment != null)
        {
            attachment.DownloadCount++;
            attachment.LastDownloadDate = DateTime.Now;
            Update(attachment);
        }
    }
}

#endregion

#region ریپازیتوری تاریخچه ارجاع

/// <summary>
/// ریپازیتوری تاریخچه ارجاع تیکت
/// </summary>
public class WebTicketAssignmentHistoryRepository : GenericRepository<WebTicketAssignmentHistory>, IWebTicketAssignmentHistoryRepository
{
    public WebTicketAssignmentHistoryRepository(ApplicationDbContext context) : base(context)
    {
    }

    /// <summary>
    /// دریافت تاریخچه ارجاع تیکت
    /// </summary>
    public async Task<IEnumerable<WebTicketAssignmentHistory>> GetTicketHistoryAsync(int ticketId)
    {
        return await _dbSet
            .Include(h => h.FromUser)
            .Include(h => h.ToUser)
            .Include(h => h.AssignedByUser)
            .Where(h => h.TicketId == ticketId && !h.IsDeleted)
            .OrderByDescending(h => h.CreatedDate)
            .ToListAsync();
    }
}

#endregion
