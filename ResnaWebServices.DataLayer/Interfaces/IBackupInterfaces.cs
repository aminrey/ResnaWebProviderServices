using ResnaWebServices.DataLayer.Entities.Backup;

namespace ResnaWebServices.DataLayer.Interfaces;

/// <summary>
/// اینترفیس ریپازیتوری پوشه‌های پشتیبان‌گیری
/// </summary>
public interface IWebBackupFolderRepository : IGenericRepository<WebBackupFolder>
{
    /// <summary>
    /// دریافت پوشه‌های فعال
    /// </summary>
    Task<IEnumerable<WebBackupFolder>> GetActiveFoldersAsync();

    /// <summary>
    /// دریافت پوشه‌ها با ترتیب نمایش
    /// </summary>
    Task<IEnumerable<WebBackupFolder>> GetAllOrderedAsync();
}

/// <summary>
/// اینترفیس ریپازیتوری تنظیمات پشتیبان‌گیری
/// </summary>
public interface IWebBackupSettingsRepository : IGenericRepository<WebBackupSettings>
{
    /// <summary>
    /// دریافت تنظیمات (همیشه فقط یک رکورد)
    /// </summary>
    Task<WebBackupSettings?> GetSettingsAsync();

    /// <summary>
    /// دریافت یا ایجاد تنظیمات پیش‌فرض
    /// </summary>
    Task<WebBackupSettings> GetOrCreateSettingsAsync();

    /// <summary>
    /// بررسی قفل همزمانی
    /// </summary>
    Task<bool> IsBackupRunningAsync();

    /// <summary>
    /// تنظیم قفل
    /// </summary>
    Task SetBackupLockAsync(int backupId);

    /// <summary>
    /// آزادسازی قفل
    /// </summary>
    Task ReleaseBackupLockAsync();
}

/// <summary>
/// اینترفیس ریپازیتوری زمان‌بندی پشتیبان‌گیری
/// </summary>
public interface IWebBackupScheduleRepository : IGenericRepository<WebBackupSchedule>
{
    /// <summary>
    /// دریافت زمان‌بندی‌های فعال
    /// </summary>
    Task<IEnumerable<WebBackupSchedule>> GetActiveSchedulesAsync();

    /// <summary>
    /// دریافت زمان‌بندی‌ها با ترتیب نمایش
    /// </summary>
    Task<IEnumerable<WebBackupSchedule>> GetAllOrderedAsync();

    /// <summary>
    /// دریافت زمان‌بندی‌هایی که باید اجرا شوند
    /// </summary>
    Task<IEnumerable<WebBackupSchedule>> GetDueSchedulesAsync();

    /// <summary>
    /// بررسی تعداد زمان‌بندی‌ها (حداکثر 10)
    /// </summary>
    Task<bool> CanAddNewScheduleAsync();

    /// <summary>
    /// به‌روزرسانی زمان اجرای بعدی
    /// </summary>
    Task UpdateNextRunTimeAsync(int scheduleId);
}

/// <summary>
/// اینترفیس ریپازیتوری تاریخچه پشتیبان‌گیری
/// </summary>
public interface IWebBackupHistoryRepository : IGenericRepository<WebBackupHistory>
{
    /// <summary>
    /// دریافت Queryable برای فیلتر و صفحه‌بندی
    /// </summary>
    IQueryable<WebBackupHistory> GetQueryable();

    /// <summary>
    /// دریافت تاریخچه با جزئیات
    /// </summary>
    Task<WebBackupHistory?> GetByIdWithDetailsAsync(int id);

    /// <summary>
    /// دریافت آخرین پشتیبان‌گیری موفق
    /// </summary>
    Task<WebBackupHistory?> GetLastSuccessfulBackupAsync();

    /// <summary>
    /// دریافت پشتیبان‌گیری در حال اجرا
    /// </summary>
    Task<WebBackupHistory?> GetRunningBackupAsync();

    /// <summary>
    /// دریافت آخرین پشتیبان‌ها
    /// </summary>
    Task<IEnumerable<WebBackupHistory>> GetRecentBackupsAsync(int count = 10);

    /// <summary>
    /// دریافت پشتیبان‌های یک زمان‌بندی
    /// </summary>
    Task<IEnumerable<WebBackupHistory>> GetByScheduleIdAsync(int scheduleId);

    /// <summary>
    /// دریافت پشتیبان‌های قدیمی برای حذف
    /// </summary>
    Task<IEnumerable<WebBackupHistory>> GetOldBackupsToDeleteAsync(int retentionCount);

    /// <summary>
    /// به‌روزرسانی پیشرفت
    /// </summary>
    Task UpdateProgressAsync(int backupId, int progressPercent, string statusMessage);

    /// <summary>
    /// تکمیل پشتیبان‌گیری با موفقیت
    /// </summary>
    Task CompleteBackupAsync(int backupId, string filePath, long fileSize, int partCount);

    /// <summary>
    /// ثبت خطای پشتیبان‌گیری
    /// </summary>
    Task FailBackupAsync(int backupId, string errorMessage);
}
