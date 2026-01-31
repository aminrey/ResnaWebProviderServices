using Microsoft.EntityFrameworkCore;
using ResnaWebServices.CommonLayer.Enums;
using ResnaWebServices.DataLayer.Context;
using ResnaWebServices.DataLayer.Entities.Backup;
using ResnaWebServices.DataLayer.Interfaces;

namespace ResnaWebServices.DataLayer.Repositories;

#region WebBackupFolderRepository

/// <summary>
/// ریپازیتوری پوشه‌های پشتیبان‌گیری
/// </summary>
public class WebBackupFolderRepository : GenericRepository<WebBackupFolder>, IWebBackupFolderRepository
{
    public WebBackupFolderRepository(ApplicationDbContext context) : base(context)
    {
    }

    /// <summary>
    /// دریافت پوشه‌های فعال
    /// </summary>
    public async Task<IEnumerable<WebBackupFolder>> GetActiveFoldersAsync()
    {
        return await _dbSet
            .Where(f => !f.IsDeleted && f.IsActive)
            .OrderBy(f => f.DisplayOrder)
            .ToListAsync();
    }

    /// <summary>
    /// دریافت پوشه‌ها با ترتیب نمایش
    /// </summary>
    public async Task<IEnumerable<WebBackupFolder>> GetAllOrderedAsync()
    {
        return await _dbSet
            .Where(f => !f.IsDeleted)
            .OrderBy(f => f.DisplayOrder)
            .ToListAsync();
    }
}

#endregion

#region WebBackupSettingsRepository

/// <summary>
/// ریپازیتوری تنظیمات پشتیبان‌گیری
/// </summary>
public class WebBackupSettingsRepository : GenericRepository<WebBackupSettings>, IWebBackupSettingsRepository
{
    public WebBackupSettingsRepository(ApplicationDbContext context) : base(context)
    {
    }

    /// <summary>
    /// دریافت تنظیمات
    /// </summary>
    public async Task<WebBackupSettings?> GetSettingsAsync()
    {
        return await _dbSet.FirstOrDefaultAsync(s => !s.IsDeleted);
    }

    /// <summary>
    /// دریافت یا ایجاد تنظیمات پیش‌فرض
    /// </summary>
    public async Task<WebBackupSettings> GetOrCreateSettingsAsync()
    {
        var settings = await GetSettingsAsync();
        if (settings == null)
        {
            settings = new WebBackupSettings
            {
                BackupStoragePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Backups"),
                MaxBackupRetentionCount = 10,
                MaxPartSizeMB = 0,
                IsBackupLockEnabled = true,
                IsBackupRunning = false
            };
            await AddAsync(settings);
            await _context.SaveChangesAsync();
        }
        return settings;
    }

    /// <summary>
    /// بررسی قفل همزمانی
    /// </summary>
    public async Task<bool> IsBackupRunningAsync()
    {
        var settings = await GetSettingsAsync();
        return settings?.IsBackupRunning ?? false;
    }

    /// <summary>
    /// تنظیم قفل
    /// </summary>
    public async Task SetBackupLockAsync(int backupId)
    {
        var settings = await GetOrCreateSettingsAsync();
        settings.IsBackupRunning = true;
        settings.CurrentRunningBackupId = backupId;
        Update(settings);
        await _context.SaveChangesAsync();
    }

    /// <summary>
    /// آزادسازی قفل
    /// </summary>
    public async Task ReleaseBackupLockAsync()
    {
        var settings = await GetSettingsAsync();
        if (settings != null)
        {
            settings.IsBackupRunning = false;
            settings.CurrentRunningBackupId = null;
            Update(settings);
            await _context.SaveChangesAsync();
        }
    }
}

#endregion

#region WebBackupScheduleRepository

/// <summary>
/// ریپازیتوری زمان‌بندی پشتیبان‌گیری
/// </summary>
public class WebBackupScheduleRepository : GenericRepository<WebBackupSchedule>, IWebBackupScheduleRepository
{
    public WebBackupScheduleRepository(ApplicationDbContext context) : base(context)
    {
    }

    /// <summary>
    /// دریافت زمان‌بندی‌های فعال
    /// </summary>
    public async Task<IEnumerable<WebBackupSchedule>> GetActiveSchedulesAsync()
    {
        return await _dbSet
            .Where(s => !s.IsDeleted && s.IsActive)
            .OrderBy(s => s.DisplayOrder)
            .ToListAsync();
    }

    /// <summary>
    /// دریافت زمان‌بندی‌ها با ترتیب نمایش
    /// </summary>
    public async Task<IEnumerable<WebBackupSchedule>> GetAllOrderedAsync()
    {
        return await _dbSet
            .Where(s => !s.IsDeleted)
            .OrderBy(s => s.DisplayOrder)
            .ToListAsync();
    }

    /// <summary>
    /// دریافت زمان‌بندی‌هایی که باید اجرا شوند
    /// </summary>
    public async Task<IEnumerable<WebBackupSchedule>> GetDueSchedulesAsync()
    {
        var now = DateTime.Now;
        return await _dbSet
            .Where(s => !s.IsDeleted && s.IsActive &&
                       (s.NextRunTime == null || s.NextRunTime <= now))
            .OrderBy(s => s.NextRunTime)
            .ToListAsync();
    }

    /// <summary>
    /// بررسی تعداد زمان‌بندی‌ها (حداکثر 10)
    /// </summary>
    public async Task<bool> CanAddNewScheduleAsync()
    {
        var count = await _dbSet.CountAsync(s => !s.IsDeleted);
        return count < 10;
    }

    /// <summary>
    /// به‌روزرسانی زمان اجرای بعدی
    /// </summary>
    public async Task UpdateNextRunTimeAsync(int scheduleId)
    {
        var schedule = await GetByIdAsync(scheduleId);
        if (schedule != null)
        {
            schedule.LastRunTime = DateTime.Now;

            // محاسبه زمان بعدی
            var interval = schedule.IntervalUnit switch
            {
                ScheduleIntervalUnit.Minutes => TimeSpan.FromMinutes(schedule.IntervalValue),
                ScheduleIntervalUnit.Hours => TimeSpan.FromHours(schedule.IntervalValue),
                ScheduleIntervalUnit.Days => TimeSpan.FromDays(schedule.IntervalValue),
                _ => TimeSpan.FromHours(schedule.IntervalValue)
            };

            schedule.NextRunTime = DateTime.Now.Add(interval);
            Update(schedule);
            await _context.SaveChangesAsync();
        }
    }
}

#endregion

#region WebBackupHistoryRepository

/// <summary>
/// ریپازیتوری تاریخچه پشتیبان‌گیری
/// </summary>
public class WebBackupHistoryRepository : GenericRepository<WebBackupHistory>, IWebBackupHistoryRepository
{
    public WebBackupHistoryRepository(ApplicationDbContext context) : base(context)
    {
    }

    /// <summary>
    /// دریافت Queryable برای فیلتر و صفحه‌بندی
    /// </summary>
    public IQueryable<WebBackupHistory> GetQueryable()
    {
        return _dbSet.AsQueryable();
    }

    /// <summary>
    /// دریافت تاریخچه با جزئیات
    /// </summary>
    public async Task<WebBackupHistory?> GetByIdWithDetailsAsync(int id)
    {
        return await _dbSet
            .Include(h => h.Schedule)
            .Include(h => h.CreatedByUser)
            .FirstOrDefaultAsync(h => h.Id == id && !h.IsDeleted);
    }

    /// <summary>
    /// دریافت آخرین پشتیبان‌گیری موفق
    /// </summary>
    public async Task<WebBackupHistory?> GetLastSuccessfulBackupAsync()
    {
        return await _dbSet
            .Where(h => !h.IsDeleted && h.Status == BackupStatus.Success)
            .OrderByDescending(h => h.EndTime)
            .FirstOrDefaultAsync();
    }

    /// <summary>
    /// دریافت پشتیبان‌گیری در حال اجرا
    /// </summary>
    public async Task<WebBackupHistory?> GetRunningBackupAsync()
    {
        return await _dbSet
            .Where(h => !h.IsDeleted && h.Status == BackupStatus.Running)
            .FirstOrDefaultAsync();
    }

    /// <summary>
    /// دریافت آخرین پشتیبان‌ها
    /// </summary>
    public async Task<IEnumerable<WebBackupHistory>> GetRecentBackupsAsync(int count = 10)
    {
        return await _dbSet
            .Include(h => h.Schedule)
            .Include(h => h.CreatedByUser)
            .Where(h => !h.IsDeleted)
            .OrderByDescending(h => h.CreatedDate)
            .Take(count)
            .ToListAsync();
    }

    /// <summary>
    /// دریافت پشتیبان‌های یک زمان‌بندی
    /// </summary>
    public async Task<IEnumerable<WebBackupHistory>> GetByScheduleIdAsync(int scheduleId)
    {
        return await _dbSet
            .Where(h => !h.IsDeleted && h.ScheduleId == scheduleId)
            .OrderByDescending(h => h.CreatedDate)
            .ToListAsync();
    }

    /// <summary>
    /// دریافت پشتیبان‌های قدیمی برای حذف
    /// </summary>
    public async Task<IEnumerable<WebBackupHistory>> GetOldBackupsToDeleteAsync(int retentionCount)
    {
        var successfulBackups = await _dbSet
            .Where(h => !h.IsDeleted && h.Status == BackupStatus.Success)
            .OrderByDescending(h => h.CreatedDate)
            .ToListAsync();

        if (successfulBackups.Count <= retentionCount)
            return Enumerable.Empty<WebBackupHistory>();

        return successfulBackups.Skip(retentionCount);
    }

    /// <summary>
    /// به‌روزرسانی پیشرفت
    /// </summary>
    public async Task UpdateProgressAsync(int backupId, int progressPercent, string statusMessage)
    {
        var backup = await GetByIdAsync(backupId);
        if (backup != null)
        {
            backup.ProgressPercent = progressPercent;
            backup.CurrentStatusMessage = statusMessage;
            Update(backup);
            await _context.SaveChangesAsync();
        }
    }

    /// <summary>
    /// تکمیل پشتیبان‌گیری با موفقیت
    /// </summary>
    public async Task CompleteBackupAsync(int backupId, string filePath, long fileSize, int partCount)
    {
        var backup = await GetByIdAsync(backupId);
        if (backup != null)
        {
            backup.Status = BackupStatus.Success;
            backup.EndTime = DateTime.Now;
            backup.DurationSeconds = (long)(backup.EndTime.Value - backup.StartTime).TotalSeconds;
            backup.FilePath = filePath;
            backup.FileName = Path.GetFileName(filePath);
            backup.FileSizeBytes = fileSize;
            backup.PartCount = partCount;
            backup.ProgressPercent = 100;
            backup.CurrentStatusMessage = "پشتیبان‌گیری با موفقیت انجام شد";
            Update(backup);
            await _context.SaveChangesAsync();
        }
    }

    /// <summary>
    /// ثبت خطای پشتیبان‌گیری
    /// </summary>
    public async Task FailBackupAsync(int backupId, string errorMessage)
    {
        var backup = await GetByIdAsync(backupId);
        if (backup != null)
        {
            backup.Status = BackupStatus.Failed;
            backup.EndTime = DateTime.Now;
            backup.DurationSeconds = (long)(backup.EndTime.Value - backup.StartTime).TotalSeconds;
            backup.ErrorMessage = errorMessage;
            backup.CurrentStatusMessage = "پشتیبان‌گیری ناموفق بود";
            Update(backup);
            await _context.SaveChangesAsync();
        }
    }
}

#endregion
