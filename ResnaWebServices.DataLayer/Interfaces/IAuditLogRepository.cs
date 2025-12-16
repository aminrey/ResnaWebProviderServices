using ResnaWebServices.CommonLayer.Enums;
using ResnaWebServices.DataLayer.Entities;

namespace ResnaWebServices.DataLayer.Interfaces;

/// <summary>
/// اینترفیس ریپازیتوری لاگ‌ها
/// </summary>
public interface IAuditLogRepository : IGenericRepository<AuditLog>
{
    /// <summary>
    /// دریافت لاگ‌های یک کاربر خاص
    /// </summary>
    Task<List<AuditLog>> GetByUserIdAsync(int userId);

    /// <summary>
    /// دریافت لاگ‌های بر اساس نوع
    /// </summary>
    Task<List<AuditLog>> GetByLogTypeAsync(LogType logType);

    /// <summary>
    /// دریافت لاگ‌های بر اساس بازه زمانی
    /// </summary>
    Task<List<AuditLog>> GetByDateRangeAsync(DateTime startDate, DateTime endDate);

    /// <summary>
    /// دریافت لاگ‌های یک کاربر در بازه زمانی
    /// </summary>
    Task<List<AuditLog>> GetByUserAndDateRangeAsync(int userId, DateTime startDate, DateTime endDate);

    /// <summary>
    /// دریافت لاگ‌های خطا
    /// </summary>
    Task<List<AuditLog>> GetErrorLogsAsync();

    /// <summary>
    /// دریافت لاگ‌های یک Entity خاص
    /// </summary>
    Task<List<AuditLog>> GetByEntityAsync(string entityName, int entityId);

    /// <summary>
    /// حذف لاگ‌های قدیمی‌تر از تاریخ مشخص
    /// </summary>
    Task<int> DeleteOlderThanAsync(DateTime date);

    /// <summary>
    /// حذف لاگ‌های اضافی (نگه‌داشتن تعداد مشخص)
    /// </summary>
    Task<int> DeleteOldestAsync(int keepCount);

    /// <summary>
    /// تعداد لاگ‌های یک کاربر
    /// </summary>
    Task<int> CountByUserIdAsync(int userId);

    /// <summary>
    /// جستجو در لاگ‌ها
    /// </summary>
    Task<List<AuditLog>> SearchAsync(string searchTerm);
}
