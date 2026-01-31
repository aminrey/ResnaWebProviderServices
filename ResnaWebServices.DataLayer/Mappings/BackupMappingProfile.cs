using AutoMapper;
using ResnaWebServices.CommonLayer.Enums;
using ResnaWebServices.DataLayer.Entities.Backup;
using ResnaWebServices.DataLayer.ViewModels;

namespace ResnaWebServices.DataLayer.Mappings;

/// <summary>
/// پروفایل نقشه‌برداری AutoMapper برای پشتیبان‌گیری
/// </summary>
public class BackupMappingProfile : Profile
{
    public BackupMappingProfile()
    {
        #region BackupFolder Mappings

        CreateMap<WebBackupFolder, BackupFolderViewModel>()
            .ForMember(dest => dest.FolderExists, opt => opt.Ignore())
            .ForMember(dest => dest.FolderSize, opt => opt.Ignore());

        CreateMap<CreateBackupFolderDto, WebBackupFolder>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.CreatedDate, opt => opt.MapFrom(src => DateTime.Now))
            .ForMember(dest => dest.ModifiedDate, opt => opt.Ignore())
            .ForMember(dest => dest.IsDeleted, opt => opt.Ignore())
            .ForMember(dest => dest.DeletedDate, opt => opt.Ignore());

        CreateMap<UpdateBackupFolderDto, WebBackupFolder>()
            .ForMember(dest => dest.CreatedDate, opt => opt.Ignore())
            .ForMember(dest => dest.ModifiedDate, opt => opt.MapFrom(src => DateTime.Now))
            .ForMember(dest => dest.IsDeleted, opt => opt.Ignore())
            .ForMember(dest => dest.DeletedDate, opt => opt.Ignore());

        CreateMap<WebBackupFolder, UpdateBackupFolderDto>();

        #endregion

        #region BackupSettings Mappings

        CreateMap<WebBackupSettings, BackupSettingsViewModel>()
            .ForMember(dest => dest.IsStoragePathValid, opt => opt.Ignore())
            .ForMember(dest => dest.AvailableDiskSpace, opt => opt.Ignore());

        CreateMap<UpdateBackupSettingsDto, WebBackupSettings>()
            .ForMember(dest => dest.CreatedDate, opt => opt.Ignore())
            .ForMember(dest => dest.ModifiedDate, opt => opt.MapFrom(src => DateTime.Now))
            .ForMember(dest => dest.IsDeleted, opt => opt.Ignore())
            .ForMember(dest => dest.DeletedDate, opt => opt.Ignore())
            .ForMember(dest => dest.IsBackupRunning, opt => opt.Ignore())
            .ForMember(dest => dest.CurrentRunningBackupId, opt => opt.Ignore());

        CreateMap<WebBackupSettings, UpdateBackupSettingsDto>();

        #endregion

        #region BackupSchedule Mappings

        CreateMap<WebBackupSchedule, BackupScheduleViewModel>()
            .ForMember(dest => dest.BackupTypeName, opt => opt.MapFrom(src => GetBackupTypeName(src.BackupType)))
            .ForMember(dest => dest.CompressionLevelName, opt => opt.MapFrom(src => GetCompressionLevelName(src.CompressionLevel)))
            .ForMember(dest => dest.IntervalDisplay, opt => opt.MapFrom(src => GetIntervalDisplay(src.IntervalValue, src.IntervalUnit)));

        CreateMap<CreateBackupScheduleDto, WebBackupSchedule>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.CreatedDate, opt => opt.MapFrom(src => DateTime.Now))
            .ForMember(dest => dest.ModifiedDate, opt => opt.Ignore())
            .ForMember(dest => dest.IsDeleted, opt => opt.Ignore())
            .ForMember(dest => dest.DeletedDate, opt => opt.Ignore())
            .ForMember(dest => dest.LastRunTime, opt => opt.Ignore())
            .ForMember(dest => dest.NextRunTime, opt => opt.Ignore());

        CreateMap<UpdateBackupScheduleDto, WebBackupSchedule>()
            .ForMember(dest => dest.CreatedDate, opt => opt.Ignore())
            .ForMember(dest => dest.ModifiedDate, opt => opt.MapFrom(src => DateTime.Now))
            .ForMember(dest => dest.IsDeleted, opt => opt.Ignore())
            .ForMember(dest => dest.DeletedDate, opt => opt.Ignore())
            .ForMember(dest => dest.LastRunTime, opt => opt.Ignore())
            .ForMember(dest => dest.NextRunTime, opt => opt.Ignore());

        CreateMap<WebBackupSchedule, UpdateBackupScheduleDto>();

        #endregion

        #region BackupHistory Mappings

        CreateMap<WebBackupHistory, BackupHistoryViewModel>()
            .ForMember(dest => dest.ScheduleName, opt => opt.MapFrom(src => src.Schedule != null ? src.Schedule.Name : null))
            .ForMember(dest => dest.BackupTypeName, opt => opt.MapFrom(src => GetBackupTypeName(src.BackupType)))
            .ForMember(dest => dest.StatusName, opt => opt.MapFrom(src => GetBackupStatusName(src.Status)))
            .ForMember(dest => dest.DurationDisplay, opt => opt.MapFrom(src => GetDurationDisplay(src.DurationSeconds)))
            .ForMember(dest => dest.FileSizeDisplay, opt => opt.MapFrom(src => GetFileSizeDisplay(src.FileSizeBytes)))
            .ForMember(dest => dest.CreatedByUserName, opt => opt.MapFrom(src => src.CreatedByUser != null ? src.CreatedByUser.Username : null))
            .ForMember(dest => dest.FileExists, opt => opt.Ignore())
            .ForMember(dest => dest.CanDownload, opt => opt.Ignore());

        #endregion
    }

    #region Helper Methods

    /// <summary>
    /// دریافت نام فارسی نوع پشتیبان
    /// </summary>
    private static string GetBackupTypeName(BackupType backupType)
    {
        return backupType switch
        {
            BackupType.Full => "کامل",
            BackupType.DatabaseOnly => "فقط دیتابیس",
            BackupType.FoldersOnly => "فقط پوشه‌ها",
            _ => "نامشخص"
        };
    }

    /// <summary>
    /// دریافت نام فارسی وضعیت پشتیبان
    /// </summary>
    private static string GetBackupStatusName(BackupStatus status)
    {
        return status switch
        {
            BackupStatus.Pending => "در انتظار",
            BackupStatus.Running => "در حال اجرا",
            BackupStatus.Success => "موفق",
            BackupStatus.Failed => "ناموفق",
            BackupStatus.Cancelled => "لغو شده",
            _ => "نامشخص"
        };
    }

    /// <summary>
    /// دریافت نام فارسی سطح فشرده‌سازی
    /// </summary>
    private static string GetCompressionLevelName(CompressionLevel level)
    {
        return level switch
        {
            CompressionLevel.None => "بدون فشرده‌سازی",
            CompressionLevel.Fast => "سریع",
            CompressionLevel.Optimal => "متعادل",
            CompressionLevel.Maximum => "حداکثر",
            _ => "نامشخص"
        };
    }

    /// <summary>
    /// دریافت نمایش فاصله زمانی
    /// </summary>
    private static string GetIntervalDisplay(int value, ScheduleIntervalUnit unit)
    {
        var unitName = unit switch
        {
            ScheduleIntervalUnit.Minutes => "دقیقه",
            ScheduleIntervalUnit.Hours => "ساعت",
            ScheduleIntervalUnit.Days => "روز",
            _ => "واحد"
        };
        return $"هر {value} {unitName}";
    }

    /// <summary>
    /// دریافت نمایش مدت زمان
    /// </summary>
    private static string? GetDurationDisplay(long? seconds)
    {
        if (seconds == null) return null;

        var timeSpan = TimeSpan.FromSeconds(seconds.Value);
        if (timeSpan.TotalHours >= 1)
            return $"{(int)timeSpan.TotalHours} ساعت و {timeSpan.Minutes} دقیقه";
        if (timeSpan.TotalMinutes >= 1)
            return $"{(int)timeSpan.TotalMinutes} دقیقه و {timeSpan.Seconds} ثانیه";
        return $"{timeSpan.Seconds} ثانیه";
    }

    /// <summary>
    /// دریافت نمایش حجم فایل
    /// </summary>
    private static string? GetFileSizeDisplay(long? bytes)
    {
        if (bytes == null) return null;

        string[] suffixes = { "B", "KB", "MB", "GB", "TB" };
        int suffixIndex = 0;
        double size = bytes.Value;

        while (size >= 1024 && suffixIndex < suffixes.Length - 1)
        {
            size /= 1024;
            suffixIndex++;
        }

        return $"{size:F2} {suffixes[suffixIndex]}";
    }

    #endregion
}
