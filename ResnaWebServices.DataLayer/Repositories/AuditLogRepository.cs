using Microsoft.EntityFrameworkCore;
using ResnaWebServices.CommonLayer.Enums;
using ResnaWebServices.DataLayer.Context;
using ResnaWebServices.DataLayer.Entities;
using ResnaWebServices.DataLayer.Interfaces;

namespace ResnaWebServices.DataLayer.Repositories;

/// <summary>
/// ریپازیتوری لاگ‌های سیستم
/// </summary>
public class AuditLogRepository : GenericRepository<AuditLog>, IAuditLogRepository
{
    public AuditLogRepository(ApplicationDbContext context) : base(context)
    {
    }

    /// <summary>
    /// دریافت لاگ‌های یک کاربر خاص
    /// </summary>
    public async Task<List<AuditLog>> GetByUserIdAsync(int userId)
    {
        return await _dbSet
            .Where(l => l.UserId == userId)
            .OrderByDescending(l => l.CreatedDate)
            .ToListAsync();
    }

    /// <summary>
    /// دریافت لاگ‌های بر اساس نوع
    /// </summary>
    public async Task<List<AuditLog>> GetByLogTypeAsync(LogType logType)
    {
        return await _dbSet
            .Where(l => l.LogType == logType)
            .OrderByDescending(l => l.CreatedDate)
            .ToListAsync();
    }

    /// <summary>
    /// دریافت لاگ‌های بر اساس بازه زمانی
    /// </summary>
    public async Task<List<AuditLog>> GetByDateRangeAsync(DateTime startDate, DateTime endDate)
    {
        return await _dbSet
            .Where(l => l.CreatedDate >= startDate && l.CreatedDate <= endDate)
            .OrderByDescending(l => l.CreatedDate)
            .Include(l => l.User)
            .ToListAsync();
    }

    /// <summary>
    /// دریافت لاگ‌های یک کاربر در بازه زمانی
    /// </summary>
    public async Task<List<AuditLog>> GetByUserAndDateRangeAsync(int userId, DateTime startDate, DateTime endDate)
    {
        return await _dbSet
            .Where(l => l.UserId == userId && l.CreatedDate >= startDate && l.CreatedDate <= endDate)
            .OrderByDescending(l => l.CreatedDate)
            .ToListAsync();
    }

    /// <summary>
    /// دریافت لاگ‌های خطا
    /// </summary>
    public async Task<List<AuditLog>> GetErrorLogsAsync()
    {
        return await _dbSet
            .Where(l => l.LogType == LogType.Error || l.LogLevel == LogLevel.Error || l.LogLevel == LogLevel.Critical)
            .OrderByDescending(l => l.CreatedDate)
            .Include(l => l.User)
            .ToListAsync();
    }

    /// <summary>
    /// دریافت لاگ‌های یک Entity خاص
    /// </summary>
    public async Task<List<AuditLog>> GetByEntityAsync(string entityName, int entityId)
    {
        return await _dbSet
            .Where(l => l.EntityName == entityName && l.EntityId == entityId)
            .OrderByDescending(l => l.CreatedDate)
            .Include(l => l.User)
            .ToListAsync();
    }

    /// <summary>
    /// حذف لاگ‌های قدیمی‌تر از تاریخ مشخص
    /// </summary>
    public async Task<int> DeleteOlderThanAsync(DateTime date)
    {
        var logsToDelete = await _dbSet
            .Where(l => l.CreatedDate < date)
            .ToListAsync();

        _dbSet.RemoveRange(logsToDelete);
        return await _context.SaveChangesAsync();
    }

    /// <summary>
    /// حذف لاگ‌های اضافی (نگه‌داشتن تعداد مشخص)
    /// </summary>
    public async Task<int> DeleteOldestAsync(int keepCount)
    {
        var totalCount = await _dbSet.CountAsync();
        
        if (totalCount <= keepCount)
            return 0;

        var deleteCount = totalCount - keepCount;

        var logsToDelete = await _dbSet
            .OrderBy(l => l.CreatedDate)
            .Take(deleteCount)
            .ToListAsync();

        _dbSet.RemoveRange(logsToDelete);
        return await _context.SaveChangesAsync();
    }

    /// <summary>
    /// تعداد لاگ‌های یک کاربر
    /// </summary>
    public async Task<int> CountByUserIdAsync(int userId)
    {
        return await _dbSet.CountAsync(l => l.UserId == userId);
    }

    /// <summary>
    /// جستجو در لاگ‌ها
    /// </summary>
    public async Task<List<AuditLog>> SearchAsync(string searchTerm)
    {
        return await _dbSet
            .Where(l => 
                l.Username!.Contains(searchTerm) ||
                l.Description!.Contains(searchTerm) ||
                l.EntityName!.Contains(searchTerm) ||
                l.IpAddress!.Contains(searchTerm))
            .OrderByDescending(l => l.CreatedDate)
            .Include(l => l.User)
            .ToListAsync();
    }
}
