using ResnaWebServices.CommonLayer.Enums;

namespace ResnaWebServices.DataLayer.ViewModels;

#region Backup Folder ViewModels

/// <summary>
/// ویومدل پوشه پشتیبان‌گیری
/// </summary>
public class BackupFolderViewModel
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string FolderPath { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    public int DisplayOrder { get; set; }
    public DateTime CreatedDate { get; set; }

    /// <summary>
    /// آیا پوشه وجود دارد؟
    /// </summary>
    public bool FolderExists { get; set; }

    /// <summary>
    /// حجم پوشه (قابل خواندن)
    /// </summary>
    public string? FolderSize { get; set; }
}

/// <summary>
/// DTO ایجاد پوشه پشتیبان‌گیری
/// </summary>
public class CreateBackupFolderDto
{
    public required string Name { get; set; }
    public string? Description { get; set; }
    public required string FolderPath { get; set; }
    public bool IsActive { get; set; } = true;
    public int DisplayOrder { get; set; }
}

/// <summary>
/// DTO ویرایش پوشه پشتیبان‌گیری
/// </summary>
public class UpdateBackupFolderDto
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public string? Description { get; set; }
    public required string FolderPath { get; set; }
    public bool IsActive { get; set; }
    public int DisplayOrder { get; set; }
}

#endregion

#region Backup Settings ViewModels

/// <summary>
/// ویومدل تنظیمات پشتیبان‌گیری
/// </summary>
public class BackupSettingsViewModel
{
    public int Id { get; set; }
    public string BackupStoragePath { get; set; } = string.Empty;
    public int MaxBackupRetentionCount { get; set; }
    public int MaxPartSizeMB { get; set; }
    public string? DefaultZipPassword { get; set; }
    public bool IsBackupLockEnabled { get; set; }
    public bool IsBackupRunning { get; set; }
    public int? CurrentRunningBackupId { get; set; }

    /// <summary>
    /// آیا مسیر ذخیره‌سازی معتبر است؟
    /// </summary>
    public bool IsStoragePathValid { get; set; }

    /// <summary>
    /// فضای خالی دیسک (قابل خواندن)
    /// </summary>
    public string? AvailableDiskSpace { get; set; }
}

/// <summary>
/// DTO ویرایش تنظیمات پشتیبان‌گیری
/// </summary>
public class UpdateBackupSettingsDto
{
    public int Id { get; set; }
    public required string BackupStoragePath { get; set; }
    public int MaxBackupRetentionCount { get; set; }
    public int MaxPartSizeMB { get; set; }
    public string? DefaultZipPassword { get; set; }
    public bool IsBackupLockEnabled { get; set; }
}

#endregion

#region Backup Schedule ViewModels

/// <summary>
/// ویومدل زمان‌بندی پشتیبان‌گیری
/// </summary>
public class BackupScheduleViewModel
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public BackupType BackupType { get; set; }
    public string BackupTypeName { get; set; } = string.Empty;
    public int IntervalValue { get; set; }
    public ScheduleIntervalUnit IntervalUnit { get; set; }
    public string IntervalDisplay { get; set; } = string.Empty;
    public CompressionLevel CompressionLevel { get; set; }
    public string CompressionLevelName { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    public DateTime? LastRunTime { get; set; }
    public DateTime? NextRunTime { get; set; }
    public bool EnableTransfer { get; set; }
    public BackupTransferType TransferType { get; set; }
    public string? TransferHost { get; set; }
    public int? TransferPort { get; set; }
    public string? TransferUsername { get; set; }
    public string? TransferRemotePath { get; set; }
    public int DisplayOrder { get; set; }
    public DateTime CreatedDate { get; set; }

    // فیلدهای اضافی برای سازگاری با View
    public BackupFrequency Frequency
    {
        get => IntervalUnit switch
        {
            ScheduleIntervalUnit.Days when IntervalValue == 1 => BackupFrequency.Daily,
            ScheduleIntervalUnit.Days when IntervalValue == 7 => BackupFrequency.Weekly,
            ScheduleIntervalUnit.Days when IntervalValue >= 28 => BackupFrequency.Monthly,
            _ => BackupFrequency.Daily
        };
    }

    public string FrequencyName => Frequency switch
    {
        BackupFrequency.Daily => "روزانه",
        BackupFrequency.Weekly => "هفتگی",
        BackupFrequency.Monthly => "ماهانه",
        _ => "نامشخص"
    };

    public TimeSpan TimeOfDay { get; set; } = TimeSpan.FromHours(3);
    public DayOfWeek? DayOfWeek { get; set; }
    public string? DayOfWeekName => DayOfWeek?.ToString();
    public int? DayOfMonth { get; set; }
    public int RetryCount { get; set; } = 3;
    public bool NotifyOnSuccess { get; set; }
    public bool NotifyOnFailure { get; set; } = true;
    public bool IsEnabled { get => IsActive; set => IsActive = value; }
}

/// <summary>
/// DTO ایجاد زمان‌بندی
/// </summary>
public class CreateBackupScheduleDto
{
    public required string Name { get; set; }
    public string? Description { get; set; }
    public BackupType BackupType { get; set; }
    public int IntervalValue { get; set; }
    public ScheduleIntervalUnit IntervalUnit { get; set; }
    public CompressionLevel CompressionLevel { get; set; } = CompressionLevel.Optimal;
    public bool IsActive { get; set; } = true;
    public bool EnableTransfer { get; set; } = false;
    public BackupTransferType TransferType { get; set; } = BackupTransferType.None;
    public string? TransferHost { get; set; }
    public int? TransferPort { get; set; }
    public string? TransferUsername { get; set; }
    public string? TransferPassword { get; set; }
    public string? TransferRemotePath { get; set; }
    public int DisplayOrder { get; set; }
}

/// <summary>
/// DTO ویرایش زمان‌بندی
/// </summary>
public class UpdateBackupScheduleDto
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public string? Description { get; set; }
    public BackupType BackupType { get; set; }
    public int IntervalValue { get; set; }
    public ScheduleIntervalUnit IntervalUnit { get; set; }
    public CompressionLevel CompressionLevel { get; set; }
    public bool IsActive { get; set; }
    public bool EnableTransfer { get; set; }
    public BackupTransferType TransferType { get; set; }
    public string? TransferHost { get; set; }
    public int? TransferPort { get; set; }
    public string? TransferUsername { get; set; }
    public string? TransferPassword { get; set; }
    public string? TransferRemotePath { get; set; }
    public int DisplayOrder { get; set; }
}

#endregion

#region Backup History ViewModels

/// <summary>
/// ویومدل تاریخچه پشتیبان‌گیری
/// </summary>
public class BackupHistoryViewModel
{
    public int Id { get; set; }
    public int? ScheduleId { get; set; }
    public string? ScheduleName { get; set; }
    public BackupType BackupType { get; set; }
    public string BackupTypeName { get; set; } = string.Empty;
    public BackupStatus Status { get; set; }
    public string StatusName { get; set; } = string.Empty;
    public DateTime StartTime { get; set; }
    public DateTime? EndTime { get; set; }
    public long? DurationSeconds { get; set; }
    public string? DurationDisplay { get; set; }
    public string? FileName { get; set; }
    public string? FilePath { get; set; }
    public long? FileSizeBytes { get; set; }
    public string? FileSizeDisplay { get; set; }
    public int PartCount { get; set; }
    public string? UserDescription { get; set; }
    public string? ErrorMessage { get; set; }
    public int ProgressPercent { get; set; }
    public string? CurrentStatusMessage { get; set; }
    public int? CreatedByUserId { get; set; }
    public string? CreatedByUserName { get; set; }
    public bool IsTransferred { get; set; }
    public DateTime? TransferTime { get; set; }
    public CompressionLevel CompressionLevel { get; set; }
    public bool IsValidated { get; set; }
    public bool? ValidationResult { get; set; }
    public DateTime CreatedDate { get; set; }

    /// <summary>
        /// آیا فایل موجود است؟
        /// </summary>
        public bool FileExists { get; set; }

        /// <summary>
        /// قابل دانلود؟
        /// </summary>
        public bool CanDownload { get; set; }

        /// <summary>
        /// قابل بازگردانی؟
        /// </summary>
        public bool CanRestore { get; set; }

        /// <summary>
        /// آیا شامل دیتابیس است؟
        /// </summary>
        public bool IncludesDatabase { get; set; }

        /// <summary>
        /// آیا شامل پوشه‌ها است؟
        /// </summary>
        public bool IncludesFolders { get; set; }

        /// <summary>
        /// آیا رمزگذاری شده است؟
        /// </summary>
        public bool IsEncrypted { get; set; }

        /// <summary>
        /// نرخ فشرده‌سازی
        /// </summary>
        public double CompressionRatio { get; set; }

        /// <summary>
        /// تعداد کل قطعات
        /// </summary>
        public int TotalParts { get; set; }

        /// <summary>
        /// نام سطح فشرده‌سازی
        /// </summary>
        public string CompressionLevelName { get; set; } = string.Empty;

        /// <summary>
        /// لاگ عملیات
        /// </summary>
        public string? OperationLog { get; set; }
    }

/// <summary>
/// ویومدل پیشرفت پشتیبان‌گیری (برای SignalR)
/// </summary>
public class BackupProgressViewModel
{
    public int BackupId { get; set; }
    public int ProgressPercent { get; set; }
    public string StatusMessage { get; set; } = string.Empty;
    public BackupStatus Status { get; set; }
    public bool IsCompleted { get; set; }
    public string? ErrorMessage { get; set; }
}

#endregion

#region Backup Execute ViewModels

/// <summary>
/// درخواست اجرای پشتیبان‌گیری دستی
/// </summary>
public class ManualBackupRequestDto
{
    public BackupType BackupType { get; set; }
    public CompressionLevel CompressionLevel { get; set; } = CompressionLevel.Optimal;
    public string? UserDescription { get; set; }
}

/// <summary>
/// درخواست بازگردانی پشتیبان
/// </summary>
public class RestoreBackupRequestDto
{
    /// <summary>
    /// شناسه تاریخچه پشتیبان (برای بازگردانی از فایل موجود)
    /// </summary>
    public int? BackupHistoryId { get; set; }

    /// <summary>
    /// مسیر فایل آپلود شده (برای بازگردانی از فایل جدید)
    /// </summary>
    public string? UploadedFilePath { get; set; }

    /// <summary>
    /// رمز عبور فایل فشرده
    /// </summary>
    public string? ZipPassword { get; set; }

    /// <summary>
    /// بازگردانی دیتابیس؟
    /// </summary>
    public bool RestoreDatabase { get; set; } = true;

    /// <summary>
    /// بازگردانی پوشه‌ها؟
    /// </summary>
    public bool RestoreFolders { get; set; } = true;
}

#endregion

#region Dashboard ViewModel

/// <summary>
/// ویومدل داشبورد پشتیبان‌گیری
/// </summary>
public class BackupDashboardViewModel
{
    /// <summary>
    /// تنظیمات
    /// </summary>
    public BackupSettingsViewModel? Settings { get; set; }

    /// <summary>
    /// تعداد پوشه‌های فعال
    /// </summary>
    public int ActiveFoldersCount { get; set; }

    /// <summary>
    /// تعداد زمان‌بندی‌های فعال
    /// </summary>
    public int ActiveSchedulesCount { get; set; }

    /// <summary>
    /// تعداد کل پشتیبان‌ها
    /// </summary>
    public int TotalBackupsCount { get; set; }

    /// <summary>
    /// تعداد پشتیبان‌های موفق
    /// </summary>
    public int SuccessfulBackupsCount { get; set; }

    /// <summary>
    /// آخرین پشتیبان‌گیری موفق
    /// </summary>
    public BackupHistoryViewModel? LastSuccessfulBackup { get; set; }

    /// <summary>
    /// پشتیبان‌گیری در حال اجرا
    /// </summary>
    public BackupHistoryViewModel? RunningBackup { get; set; }

    /// <summary>
    /// آخرین 5 پشتیبان
    /// </summary>
    public List<BackupHistoryViewModel> RecentBackups { get; set; } = new();

    /// <summary>
    /// حجم کل فایل‌های پشتیبان
    /// </summary>
    public string TotalBackupSize { get; set; } = "0 B";
    }

    #endregion

    #region Restore ViewModel

    /// <summary>
    /// ویومدل صفحه بازگردانی
    /// </summary>
    public class RestoreViewModel
    {
        /// <summary>
        /// شناسه پشتیبان انتخاب شده
        /// </summary>
        public int? BackupId { get; set; }

        /// <summary>
        /// اطلاعات پشتیبان انتخاب شده
        /// </summary>
        public BackupHistoryViewModel? BackupInfo { get; set; }

        /// <summary>
        /// لیست پشتیبان‌های قابل بازگردانی
        /// </summary>
        public List<BackupHistoryViewModel> AvailableBackups { get; set; } = new();

        /// <summary>
        /// بازگردانی دیتابیس
        /// </summary>
        public bool RestoreDatabase { get; set; }

        /// <summary>
        /// بازگردانی پوشه‌ها
        /// </summary>
        public bool RestoreFolders { get; set; }
    }

    /// <summary>
    /// درخواست شروع بازگردانی
    /// </summary>
    public class StartRestoreRequestDto
    {
        public int BackupId { get; set; }
        public bool RestoreDatabase { get; set; }
        public bool RestoreFolders { get; set; }
        public bool CreateBackupBefore { get; set; }
        public bool OverwriteExisting { get; set; }
        public string? ZipPassword { get; set; }
    }

    #endregion

    #region Paginated List

    /// <summary>
    /// لیست صفحه‌بندی شده
    /// </summary>
    public class PaginatedList<T>
    {
        public List<T> Items { get; set; } = new();
        public int PageIndex { get; set; }
        public int TotalPages { get; set; }
        public int TotalCount { get; set; }
        public int PageSize { get; set; }

        public bool HasPreviousPage => PageIndex > 1;
        public bool HasNextPage => PageIndex < TotalPages;

        public PaginatedList() { }

        public PaginatedList(List<T> items, int count, int pageIndex, int pageSize)
        {
            Items = items;
            TotalCount = count;
            PageIndex = pageIndex;
            PageSize = pageSize;
            TotalPages = (int)Math.Ceiling(count / (double)pageSize);
        }
    }

    #endregion

    #region Additional ViewModels

    /// <summary>
    /// اضافه کردن فیلدهای اضافی برای BackupHistoryViewModel
    /// </summary>
    public partial class BackupHistoryViewModelExtensions
    {
        /// <summary>
        /// نام سطح فشرده‌سازی
        /// </summary>
        public static string GetCompressionLevelName(CompressionLevel level) => level switch
        {
            CompressionLevel.None => "بدون فشرده‌سازی",
            CompressionLevel.Fast => "سریع",
            CompressionLevel.Optimal => "بهینه",
            CompressionLevel.Maximum => "حداکثر",
            _ => "نامشخص"
        };
    }

    #endregion
