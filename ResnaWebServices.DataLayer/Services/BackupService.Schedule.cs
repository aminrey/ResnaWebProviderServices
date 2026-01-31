using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using ResnaWebServices.CommonLayer.Enums;
using ResnaWebServices.DataLayer.Entities.Backup;
using ResnaWebServices.DataLayer.ViewModels;
using System.Security.Cryptography;
using System.Text;

namespace ResnaWebServices.DataLayer.Services;

/// <summary>
/// بخش زمان‌بندی و تاریخچه سرویس پشتیبان‌گیری
/// </summary>
public partial class BackupService
{
    #region مدیریت زمان‌بندی

    /// <summary>
    /// دریافت لیست زمان‌بندی‌ها
    /// </summary>
    public async Task<List<BackupScheduleViewModel>> GetSchedulesAsync()
    {
        var schedules = await _unitOfWork.BackupSchedules.GetAllOrderedAsync();
        return _mapper.Map<List<BackupScheduleViewModel>>(schedules.ToList());
    }

    /// <summary>
    /// دریافت یک زمان‌بندی
    /// </summary>
    public async Task<BackupScheduleViewModel?> GetScheduleByIdAsync(int id)
    {
        var schedule = await _unitOfWork.BackupSchedules.GetByIdAsync(id);
        if (schedule == null || schedule.IsDeleted) return null;

        return _mapper.Map<BackupScheduleViewModel>(schedule);
    }

    /// <summary>
    /// ایجاد زمان‌بندی جدید
    /// </summary>
    public async Task<(bool Success, string Message, BackupScheduleViewModel? Data)> CreateScheduleAsync(CreateBackupScheduleDto dto)
    {
        // بررسی محدودیت 10 زمان‌بندی
        if (!await _unitOfWork.BackupSchedules.CanAddNewScheduleAsync())
        {
            return (false, "حداکثر 10 زمان‌بندی می‌توانید تعریف کنید", null);
        }

        var entity = _mapper.Map<WebBackupSchedule>(dto);

        // محاسبه زمان اجرای اولیه
        entity.NextRunTime = CalculateNextRunTime(dto.IntervalValue, dto.IntervalUnit);

        // رمزگذاری پسورد FTP/SFTP
        if (!string.IsNullOrEmpty(dto.TransferPassword))
        {
            entity.TransferPassword = EncryptString(dto.TransferPassword);
        }

        await _unitOfWork.BackupSchedules.AddAsync(entity);
        await _unitOfWork.SaveChangesAsync();

        _logger.LogInformation("زمان‌بندی پشتیبان‌گیری '{Name}' ایجاد شد", dto.Name);

        return (true, "زمان‌بندی با موفقیت ایجاد شد", _mapper.Map<BackupScheduleViewModel>(entity));
    }

    /// <summary>
    /// ویرایش زمان‌بندی
    /// </summary>
    public async Task<(bool Success, string Message, BackupScheduleViewModel? Data)> UpdateScheduleAsync(UpdateBackupScheduleDto dto)
    {
        var entity = await _unitOfWork.BackupSchedules.GetByIdAsync(dto.Id);
        if (entity == null || entity.IsDeleted)
        {
            return (false, "زمان‌بندی یافت نشد", null);
        }

        // به‌روزرسانی فیلدها
        entity.Name = dto.Name;
        entity.Description = dto.Description;
        entity.BackupType = dto.BackupType;
        entity.IntervalValue = dto.IntervalValue;
        entity.IntervalUnit = dto.IntervalUnit;
        entity.CompressionLevel = dto.CompressionLevel;
        entity.IsActive = dto.IsActive;
        entity.EnableTransfer = dto.EnableTransfer;
        entity.TransferType = dto.TransferType;
        entity.TransferHost = dto.TransferHost;
        entity.TransferPort = dto.TransferPort;
        entity.TransferUsername = dto.TransferUsername;
        entity.TransferRemotePath = dto.TransferRemotePath;
        entity.DisplayOrder = dto.DisplayOrder;

        // به‌روزرسانی پسورد اگر تغییر کرده
        if (!string.IsNullOrEmpty(dto.TransferPassword))
        {
            entity.TransferPassword = EncryptString(dto.TransferPassword);
        }

        // محاسبه مجدد زمان بعدی در صورت تغییر فاصله زمانی
        entity.NextRunTime = CalculateNextRunTime(dto.IntervalValue, dto.IntervalUnit);

        _unitOfWork.BackupSchedules.Update(entity);
        await _unitOfWork.SaveChangesAsync();

        _logger.LogInformation("زمان‌بندی پشتیبان‌گیری '{Name}' ویرایش شد", dto.Name);

        return (true, "زمان‌بندی با موفقیت ویرایش شد", _mapper.Map<BackupScheduleViewModel>(entity));
    }

    /// <summary>
    /// حذف زمان‌بندی
    /// </summary>
    public async Task<bool> DeleteScheduleAsync(int id)
    {
        var entity = await _unitOfWork.BackupSchedules.GetByIdAsync(id);
        if (entity == null || entity.IsDeleted) return false;

        _unitOfWork.BackupSchedules.SoftDelete(entity);
        await _unitOfWork.SaveChangesAsync();

        _logger.LogInformation("زمان‌بندی پشتیبان‌گیری با شناسه {Id} حذف شد", id);

        return true;
    }

    /// <summary>
    /// فعال/غیرفعال کردن زمان‌بندی
    /// </summary>
    public async Task<bool> ToggleScheduleActiveAsync(int id)
    {
        var entity = await _unitOfWork.BackupSchedules.GetByIdAsync(id);
        if (entity == null || entity.IsDeleted) return false;

        entity.IsActive = !entity.IsActive;
        if (entity.IsActive)
        {
            entity.NextRunTime = CalculateNextRunTime(entity.IntervalValue, entity.IntervalUnit);
        }

        _unitOfWork.BackupSchedules.Update(entity);
        await _unitOfWork.SaveChangesAsync();

        _logger.LogInformation("وضعیت زمان‌بندی '{Name}' به {Status} تغییر کرد", 
            entity.Name, entity.IsActive ? "فعال" : "غیرفعال");

        return true;
    }

    /// <summary>
    /// محاسبه زمان اجرای بعدی
    /// </summary>
    private DateTime CalculateNextRunTime(int intervalValue, ScheduleIntervalUnit intervalUnit)
    {
        var now = DateTime.Now;
        return intervalUnit switch
        {
            ScheduleIntervalUnit.Minutes => now.AddMinutes(intervalValue),
            ScheduleIntervalUnit.Hours => now.AddHours(intervalValue),
            ScheduleIntervalUnit.Days => now.AddDays(intervalValue),
            _ => now.AddHours(intervalValue)
        };
    }

    #endregion

    #region مدیریت تاریخچه

    /// <summary>
    /// دریافت لیست تاریخچه
    /// </summary>
    public async Task<List<BackupHistoryViewModel>> GetHistoryAsync(int? count = null)
    {
        var history = count.HasValue
            ? await _unitOfWork.BackupHistory.GetRecentBackupsAsync(count.Value)
            : await _unitOfWork.BackupHistory.GetAllAsync();

        var result = _mapper.Map<List<BackupHistoryViewModel>>(history.ToList());

        // بررسی وجود فایل‌ها و تکمیل اطلاعات
        foreach (var item in result)
        {
            PopulateHistoryViewModelDetails(item);
        }

        return result.OrderByDescending(h => h.CreatedDate).ToList();
    }

    /// <summary>
    /// دریافت لیست تاریخچه با صفحه‌بندی و فیلتر
    /// </summary>
    public async Task<PaginatedList<BackupHistoryViewModel>> GetHistoryPaginatedAsync(
        BackupType? backupType = null,
        BackupStatus? status = null,
        DateTime? fromDate = null,
        DateTime? toDate = null,
        int page = 1,
        int pageSize = 20)
    {
        var query = _context.WebBackupHistories
            .Where(h => !h.IsDeleted);

        // اعمال فیلترها
        if (backupType.HasValue)
            query = query.Where(h => h.BackupType == backupType.Value);

        if (status.HasValue)
            query = query.Where(h => h.Status == status.Value);

        if (fromDate.HasValue)
            query = query.Where(h => h.StartTime >= fromDate.Value);

        if (toDate.HasValue)
            query = query.Where(h => h.StartTime < toDate.Value);

        // محاسبه تعداد کل
        var totalCount = await query.CountAsync();

        // دریافت با صفحه‌بندی
        var items = await query
            .OrderByDescending(h => h.StartTime)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        var result = _mapper.Map<List<BackupHistoryViewModel>>(items);

        // تکمیل اطلاعات
        foreach (var item in result)
        {
            PopulateHistoryViewModelDetails(item);
        }

        return new PaginatedList<BackupHistoryViewModel>(result, totalCount, page, pageSize);
    }

    /// <summary>
    /// دریافت لیست پشتیبان‌های قابل بازگردانی
    /// </summary>
    public async Task<List<BackupHistoryViewModel>> GetRestorableBackupsAsync()
    {
        var backups = await _context.WebBackupHistories
            .Where(h => !h.IsDeleted && h.Status == BackupStatus.Success)
            .OrderByDescending(h => h.StartTime)
            .Take(50)
            .ToListAsync();

        var result = _mapper.Map<List<BackupHistoryViewModel>>(backups);

        foreach (var item in result)
        {
            PopulateHistoryViewModelDetails(item);
        }

        // فقط آنهایی که فایلشان موجود است
        return result.Where(r => r.FileExists).ToList();
    }

    /// <summary>
    /// تکمیل اطلاعات ViewModel تاریخچه
    /// </summary>
    private void PopulateHistoryViewModelDetails(BackupHistoryViewModel item)
    {
        // بررسی وجود فایل
        if (!string.IsNullOrEmpty(item.FilePath))
        {
            item.FileExists = File.Exists(item.FilePath);
            item.CanDownload = item.FileExists && item.Status == BackupStatus.Success;
            item.CanRestore = item.FileExists && item.Status == BackupStatus.Success;
        }

        // تشخیص محتویات پشتیبان
        item.IncludesDatabase = item.BackupType == BackupType.Full || item.BackupType == BackupType.DatabaseOnly;
        item.IncludesFolders = item.BackupType == BackupType.Full || item.BackupType == BackupType.FoldersOnly;

        // نام سطح فشرده‌سازی
        item.CompressionLevelName = item.CompressionLevel switch
        {
            CompressionLevel.None => "بدون فشرده‌سازی",
            CompressionLevel.Fast => "سریع",
            CompressionLevel.Optimal => "بهینه",
            CompressionLevel.Maximum => "حداکثر",
            _ => "نامشخص"
        };

        // محاسبه مدت زمان
        if (item.DurationSeconds.HasValue)
        {
            var ts = TimeSpan.FromSeconds(item.DurationSeconds.Value);
            item.DurationDisplay = ts.TotalMinutes >= 1
                ? $"{(int)ts.TotalMinutes} دقیقه و {ts.Seconds} ثانیه"
                : $"{ts.Seconds} ثانیه";
        }

        // فرمت حجم فایل
        if (item.FileSizeBytes.HasValue)
        {
            item.FileSizeDisplay = FormatFileSizeStatic(item.FileSizeBytes.Value);
        }
    }

    /// <summary>
    /// فرمت حجم فایل (static)
    /// </summary>
    private static string FormatFileSizeStatic(long bytes)
    {
        string[] suffixes = { "B", "KB", "MB", "GB", "TB" };
        int suffixIndex = 0;
        double size = bytes;

        while (size >= 1024 && suffixIndex < suffixes.Length - 1)
        {
            size /= 1024;
            suffixIndex++;
        }

        return $"{size:F2} {suffixes[suffixIndex]}";
    }

    /// <summary>
    /// دریافت یک رکورد تاریخچه
    /// </summary>
    public async Task<BackupHistoryViewModel?> GetHistoryByIdAsync(int id)
    {
        var history = await _unitOfWork.BackupHistory.GetByIdWithDetailsAsync(id);
        if (history == null || history.IsDeleted) return null;

        var result = _mapper.Map<BackupHistoryViewModel>(history);
        PopulateHistoryViewModelDetails(result);

        return result;
    }

    /// <summary>
    /// حذف یک رکورد تاریخچه و فایل مرتبط
    /// </summary>
    public async Task<(bool Success, string Message)> DeleteHistoryAsync(int id, bool deleteFile = true)
    {
        var history = await _unitOfWork.BackupHistory.GetByIdAsync(id);
        if (history == null || history.IsDeleted)
        {
            return (false, "رکورد یافت نشد");
        }

        // حذف فایل
        if (deleteFile && !string.IsNullOrEmpty(history.FilePath))
        {
            try
            {
                // حذف فایل اصلی و قطعات
                DeleteBackupFiles(history.FilePath, history.PartCount);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "خطا در حذف فایل بکاپ: {Path}", history.FilePath);
            }
        }

        _unitOfWork.BackupHistory.SoftDelete(history);
        await _unitOfWork.SaveChangesAsync();

        _logger.LogInformation("رکورد تاریخچه پشتیبان‌گیری با شناسه {Id} حذف شد", id);

        return (true, "رکورد با موفقیت حذف شد");
    }

    /// <summary>
    /// حذف فایل‌های بکاپ (اصلی و قطعات)
    /// </summary>
    private void DeleteBackupFiles(string filePath, int partCount)
    {
        if (partCount <= 1)
        {
            // فایل تکی
            if (File.Exists(filePath))
                File.Delete(filePath);
        }
        else
        {
            // فایل‌های تقسیم‌شده
            var directory = Path.GetDirectoryName(filePath)!;
            var fileNameWithoutExt = Path.GetFileNameWithoutExtension(filePath);

            for (int i = 1; i <= partCount; i++)
            {
                var partPath = Path.Combine(directory, $"{fileNameWithoutExt}.part{i:D3}");
                if (File.Exists(partPath))
                    File.Delete(partPath);
            }

            // فایل توضیحات
            var descPath = Path.Combine(directory, $"{fileNameWithoutExt}_Description.txt");
            if (File.Exists(descPath))
                File.Delete(descPath);
        }
    }

    #endregion
}
