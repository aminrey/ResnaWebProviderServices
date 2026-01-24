using ResnaWebServices.CommonLayer.Enums;
using ResnaWebServices.DataLayer.Entities.Ticketing;
using ResnaWebServices.DataLayer.ViewModels;

namespace ResnaWebServices.DataLayer.Interfaces;

#region وضعیت تیکت

/// <summary>
/// اینترفیس ریپازیتوری وضعیت تیکت
/// </summary>
public interface IWebTicketStatusRepository : IGenericRepository<WebTicketStatus>
{
    /// <summary>
    /// دریافت وضعیت با کلید
    /// </summary>
    Task<WebTicketStatus?> GetByKeyAsync(string key);

    /// <summary>
    /// دریافت همه وضعیت‌های فعال
    /// </summary>
    Task<IEnumerable<WebTicketStatus>> GetActiveStatusesAsync();
}

#endregion

#region اولویت تیکت

/// <summary>
/// اینترفیس ریپازیتوری اولویت تیکت
/// </summary>
public interface IWebTicketPriorityRepository : IGenericRepository<WebTicketPriority>
{
    /// <summary>
    /// دریافت اولویت با کلید
    /// </summary>
    Task<WebTicketPriority?> GetByKeyAsync(string key);

    /// <summary>
    /// دریافت همه اولویت‌های فعال
    /// </summary>
    Task<IEnumerable<WebTicketPriority>> GetActivePrioritiesAsync();
}

#endregion

#region دسته‌بندی تیکت

/// <summary>
/// اینترفیس ریپازیتوری دسته‌بندی تیکت
/// </summary>
public interface IWebTicketCategoryRepository : IGenericRepository<WebTicketCategory>
{
    /// <summary>
    /// دریافت دسته‌بندی‌های فعال
    /// </summary>
    Task<IEnumerable<WebTicketCategory>> GetActiveCategoriesAsync();

    /// <summary>
    /// دریافت دسته‌بندی‌های اصلی (بدون والد)
    /// </summary>
    Task<IEnumerable<WebTicketCategory>> GetRootCategoriesAsync();

    /// <summary>
    /// دریافت زیردسته‌ها
    /// </summary>
    Task<IEnumerable<WebTicketCategory>> GetChildCategoriesAsync(int parentId);
}

#endregion

#region تنظیمات تیکت

/// <summary>
/// اینترفیس ریپازیتوری تنظیمات تیکت
/// </summary>
public interface IWebTicketSettingsRepository : IGenericRepository<WebTicketSettings>
{
    /// <summary>
    /// دریافت تنظیم با کلید
    /// </summary>
    Task<WebTicketSettings?> GetByKeyAsync(string key);

    /// <summary>
    /// دریافت مقدار تنظیم با کلید
    /// </summary>
    Task<string?> GetValueAsync(string key);

    /// <summary>
    /// ذخیره تنظیم
    /// </summary>
    Task SetValueAsync(string key, string value);

    /// <summary>
    /// دریافت همه تنظیمات
    /// </summary>
    Task<TicketSettingsViewModel> GetAllSettingsAsync();
}

#endregion

#region تیکت

/// <summary>
/// اینترفیس ریپازیتوری تیکت
/// </summary>
public interface IWebTicketRepository : IGenericRepository<WebTicket>
{
    /// <summary>
    /// دریافت تیکت با شماره
    /// </summary>
    Task<WebTicket?> GetByNumberAsync(string ticketNumber);

    /// <summary>
    /// دریافت تیکت با جزئیات کامل
    /// </summary>
    Task<WebTicket?> GetWithDetailsAsync(int id);

    /// <summary>
    /// دریافت تیکت‌های کاربر
    /// </summary>
    Task<IEnumerable<WebTicket>> GetUserTicketsAsync(int userId);

    /// <summary>
    /// دریافت تیکت‌های یک بخش
    /// </summary>
    Task<IEnumerable<WebTicket>> GetDepartmentTicketsAsync(OrderApprovalSteps department);

    /// <summary>
    /// دریافت تیکت‌های تخصیص داده شده به کاربر
    /// </summary>
    Task<IEnumerable<WebTicket>> GetAssignedTicketsAsync(int userId);

    /// <summary>
    /// جستجو و فیلتر تیکت‌ها با صفحه‌بندی
    /// </summary>
    Task<(IEnumerable<WebTicket> Items, int TotalCount)> SearchTicketsAsync(TicketFilterDto filter);

    /// <summary>
    /// شمارش تیکت‌های باز کاربر
    /// </summary>
    Task<int> CountOpenTicketsAsync(int userId);

    /// <summary>
    /// شمارش تیکت‌های یک بخش
    /// </summary>
    Task<int> CountDepartmentTicketsAsync(OrderApprovalSteps department);

    /// <summary>
    /// تولید شماره تیکت جدید
    /// </summary>
    Task<string> GenerateTicketNumberAsync();

    /// <summary>
    /// بررسی مالکیت تیکت
    /// </summary>
    Task<bool> IsTicketOwnerAsync(int ticketId, int userId);
}

#endregion

#region پیام تیکت

/// <summary>
/// اینترفیس ریپازیتوری پیام تیکت
/// </summary>
public interface IWebTicketMessageRepository : IGenericRepository<WebTicketMessage>
{
    /// <summary>
    /// دریافت پیام‌های تیکت
    /// </summary>
    Task<IEnumerable<WebTicketMessage>> GetTicketMessagesAsync(int ticketId, bool includeInternalNotes = false);

    /// <summary>
    /// دریافت پیام با فایل‌ها
    /// </summary>
    Task<WebTicketMessage?> GetWithAttachmentsAsync(int messageId);

    /// <summary>
    /// شمارش پیام‌های تیکت
    /// </summary>
    Task<int> CountTicketMessagesAsync(int ticketId);
}

#endregion

#region فایل ضمیمه

/// <summary>
/// اینترفیس ریپازیتوری فایل ضمیمه تیکت
/// </summary>
public interface IWebTicketAttachmentRepository : IGenericRepository<WebTicketAttachment>
{
    /// <summary>
    /// دریافت فایل‌های یک پیام
    /// </summary>
    Task<IEnumerable<WebTicketAttachment>> GetMessageAttachmentsAsync(int messageId);

    /// <summary>
    /// دریافت فایل‌های یک تیکت
    /// </summary>
    Task<IEnumerable<WebTicketAttachment>> GetTicketAttachmentsAsync(int ticketId);

    /// <summary>
    /// افزایش شمارنده دانلود
    /// </summary>
    Task IncrementDownloadCountAsync(int attachmentId);
}

#endregion

#region تاریخچه ارجاع

/// <summary>
/// اینترفیس ریپازیتوری تاریخچه ارجاع تیکت
/// </summary>
public interface IWebTicketAssignmentHistoryRepository : IGenericRepository<WebTicketAssignmentHistory>
{
    /// <summary>
    /// دریافت تاریخچه ارجاع تیکت
    /// </summary>
    Task<IEnumerable<WebTicketAssignmentHistory>> GetTicketHistoryAsync(int ticketId);
}

#endregion
