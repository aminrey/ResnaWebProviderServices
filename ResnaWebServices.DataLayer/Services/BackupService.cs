using AutoMapper;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using ResnaWebServices.CommonLayer.Enums;
using ResnaWebServices.DataLayer.Context;
using ResnaWebServices.DataLayer.Entities.Backup;
using ResnaWebServices.DataLayer.Interfaces;
using ResnaWebServices.DataLayer.ViewModels;
using System.IO.Compression;
using System.Security.Cryptography;
using System.Text;

namespace ResnaWebServices.DataLayer.Services;

/// <summary>
/// سرویس پشتیبان‌گیری
/// </summary>
public partial class BackupService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly IConfiguration _configuration;
    private readonly ILogger<BackupService> _logger;
    private readonly ApplicationDbContext _context;
    private readonly IServiceScopeFactory _serviceScopeFactory;

    /// <summary>
    /// رویداد تغییر پیشرفت (برای SignalR در لایه بالاتر)
    /// </summary>
    public event Action<BackupProgressViewModel>? OnProgressChanged;

    // قفل همزمانی
    private static readonly SemaphoreSlim _backupLock = new(1, 1);

    public BackupService(
        IUnitOfWork unitOfWork,
        IMapper mapper,
        IConfiguration configuration,
        ILogger<BackupService> logger,
        ApplicationDbContext context,
        IServiceScopeFactory serviceScopeFactory)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _configuration = configuration;
        _logger = logger;
        _context = context;
        _serviceScopeFactory = serviceScopeFactory;
    }

    #region داشبورد

    /// <summary>
    /// دریافت اطلاعات داشبورد پشتیبان‌گیری
    /// </summary>
    public async Task<BackupDashboardViewModel> GetDashboardAsync()
    {
        var settings = await _unitOfWork.BackupSettings.GetOrCreateSettingsAsync();
        var settingsVm = _mapper.Map<BackupSettingsViewModel>(settings);

        // بررسی صحت مسیر ذخیره‌سازی
        settingsVm.IsStoragePathValid = Directory.Exists(settings.BackupStoragePath);
        if (settingsVm.IsStoragePathValid)
        {
            try
            {
                var driveInfo = new DriveInfo(Path.GetPathRoot(settings.BackupStoragePath)!);
                settingsVm.AvailableDiskSpace = FormatFileSize(driveInfo.AvailableFreeSpace);
            }
            catch { }
        }

        var activeFolders = await _unitOfWork.BackupFolders.GetActiveFoldersAsync();
        var activeSchedules = await _unitOfWork.BackupSchedules.GetActiveSchedulesAsync();
        var recentBackups = await _unitOfWork.BackupHistory.GetRecentBackupsAsync(5);
        var lastSuccessful = await _unitOfWork.BackupHistory.GetLastSuccessfulBackupAsync();
        var runningBackup = await _unitOfWork.BackupHistory.GetRunningBackupAsync();

        // محاسبه حجم کل بکاپ‌ها
        var allBackups = await _unitOfWork.BackupHistory.GetAllAsync();
        var totalSize = allBackups.Where(b => b.FileSizeBytes.HasValue).Sum(b => b.FileSizeBytes!.Value);

        return new BackupDashboardViewModel
        {
            Settings = settingsVm,
            ActiveFoldersCount = activeFolders.Count(),
            ActiveSchedulesCount = activeSchedules.Count(),
            TotalBackupsCount = allBackups.Count(),
            SuccessfulBackupsCount = allBackups.Count(b => b.Status == BackupStatus.Success),
            LastSuccessfulBackup = lastSuccessful != null ? _mapper.Map<BackupHistoryViewModel>(lastSuccessful) : null,
            RunningBackup = runningBackup != null ? _mapper.Map<BackupHistoryViewModel>(runningBackup) : null,
            RecentBackups = _mapper.Map<List<BackupHistoryViewModel>>(recentBackups.ToList()),
            TotalBackupSize = FormatFileSize(totalSize)
        };
    }

    #endregion

    #region مدیریت پوشه‌ها

    /// <summary>
    /// دریافت لیست پوشه‌های پشتیبان‌گیری
    /// </summary>
    public async Task<List<BackupFolderViewModel>> GetFoldersAsync()
    {
        var folders = await _unitOfWork.BackupFolders.GetAllOrderedAsync();
        var result = _mapper.Map<List<BackupFolderViewModel>>(folders.ToList());

        // بررسی وجود پوشه‌ها
        foreach (var folder in result)
        {
            folder.FolderExists = Directory.Exists(folder.FolderPath);
            if (folder.FolderExists)
            {
                try
                {
                    var size = GetDirectorySize(folder.FolderPath);
                    folder.FolderSize = FormatFileSize(size);
                }
                catch { folder.FolderSize = "نامشخص"; }
            }
        }

        return result;
    }

    /// <summary>
    /// دریافت یک پوشه
    /// </summary>
    public async Task<BackupFolderViewModel?> GetFolderByIdAsync(int id)
    {
        var folder = await _unitOfWork.BackupFolders.GetByIdAsync(id);
        if (folder == null || folder.IsDeleted) return null;

        var result = _mapper.Map<BackupFolderViewModel>(folder);
        result.FolderExists = Directory.Exists(folder.FolderPath);
        if (result.FolderExists)
        {
            try
            {
                var size = GetDirectorySize(folder.FolderPath);
                result.FolderSize = FormatFileSize(size);
            }
            catch { result.FolderSize = "نامشخص"; }
        }

        return result;
    }

    /// <summary>
    /// ایجاد پوشه جدید
    /// </summary>
    public async Task<BackupFolderViewModel> CreateFolderAsync(CreateBackupFolderDto dto)
    {
        var entity = _mapper.Map<WebBackupFolder>(dto);
        await _unitOfWork.BackupFolders.AddAsync(entity);
        await _unitOfWork.SaveChangesAsync();

        _logger.LogInformation("پوشه پشتیبان‌گیری '{Name}' با مسیر '{Path}' ایجاد شد", dto.Name, dto.FolderPath);

        return _mapper.Map<BackupFolderViewModel>(entity);
    }

    /// <summary>
    /// ویرایش پوشه
    /// </summary>
    public async Task<BackupFolderViewModel?> UpdateFolderAsync(UpdateBackupFolderDto dto)
    {
        var entity = await _unitOfWork.BackupFolders.GetByIdAsync(dto.Id);
        if (entity == null || entity.IsDeleted) return null;

        _mapper.Map(dto, entity);
        _unitOfWork.BackupFolders.Update(entity);
        await _unitOfWork.SaveChangesAsync();

        _logger.LogInformation("پوشه پشتیبان‌گیری '{Name}' ویرایش شد", dto.Name);

        return _mapper.Map<BackupFolderViewModel>(entity);
    }

    /// <summary>
    /// حذف پوشه
    /// </summary>
    public async Task<bool> DeleteFolderAsync(int id)
    {
        var entity = await _unitOfWork.BackupFolders.GetByIdAsync(id);
        if (entity == null || entity.IsDeleted) return false;

        _unitOfWork.BackupFolders.SoftDelete(entity);
        await _unitOfWork.SaveChangesAsync();

        _logger.LogInformation("پوشه پشتیبان‌گیری با شناسه {Id} حذف شد", id);

        return true;
    }

    #endregion

    #region مدیریت تنظیمات

    /// <summary>
    /// دریافت تنظیمات
    /// </summary>
    public async Task<BackupSettingsViewModel> GetSettingsAsync()
    {
        var settings = await _unitOfWork.BackupSettings.GetOrCreateSettingsAsync();
        var result = _mapper.Map<BackupSettingsViewModel>(settings);

        result.IsStoragePathValid = Directory.Exists(settings.BackupStoragePath);
        if (result.IsStoragePathValid)
        {
            try
            {
                var driveInfo = new DriveInfo(Path.GetPathRoot(settings.BackupStoragePath)!);
                result.AvailableDiskSpace = FormatFileSize(driveInfo.AvailableFreeSpace);
            }
            catch { }
        }

        return result;
    }

    /// <summary>
    /// ویرایش تنظیمات
    /// </summary>
    public async Task<BackupSettingsViewModel> UpdateSettingsAsync(UpdateBackupSettingsDto dto)
    {
        var settings = await _unitOfWork.BackupSettings.GetOrCreateSettingsAsync();

        settings.BackupStoragePath = dto.BackupStoragePath;
        settings.MaxBackupRetentionCount = dto.MaxBackupRetentionCount;
        settings.MaxPartSizeMB = dto.MaxPartSizeMB;
        settings.DefaultZipPassword = dto.DefaultZipPassword;
        settings.IsBackupLockEnabled = dto.IsBackupLockEnabled;

        _unitOfWork.BackupSettings.Update(settings);
        await _unitOfWork.SaveChangesAsync();

        // ایجاد پوشه در صورت عدم وجود
        if (!Directory.Exists(dto.BackupStoragePath))
        {
            try
            {
                Directory.CreateDirectory(dto.BackupStoragePath);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "امکان ایجاد پوشه پشتیبان‌گیری وجود ندارد: {Path}", dto.BackupStoragePath);
            }
        }

        _logger.LogInformation("تنظیمات پشتیبان‌گیری به‌روزرسانی شد");

        return await GetSettingsAsync();
    }

    #endregion

    #region متدهای کمکی

    /// <summary>
    /// محاسبه حجم یک دایرکتوری
    /// </summary>
    private long GetDirectorySize(string path)
    {
        var dirInfo = new DirectoryInfo(path);
        return dirInfo.EnumerateFiles("*", SearchOption.AllDirectories).Sum(f => f.Length);
    }

    /// <summary>
    /// فرمت کردن حجم فایل
    /// </summary>
    private string FormatFileSize(long bytes)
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
    /// پاکسازی بکاپ‌های گیر کرده (Pending یا Running بیش از 1 ساعت)
    /// </summary>
    public async Task<int> CleanupStuckBackupsAsync()
    {
        var stuckBackups = await _context.WebBackupHistories
            .Where(b => !b.IsDeleted && 
                       (b.Status == BackupStatus.Pending || b.Status == BackupStatus.Running) &&
                       b.StartTime < DateTime.Now.AddHours(-1))
            .ToListAsync();

        foreach (var backup in stuckBackups)
        {
            backup.Status = BackupStatus.Failed;
            backup.EndTime = DateTime.Now;
            backup.ErrorMessage = "پشتیبان‌گیری به دلیل timeout لغو شد";
            backup.CurrentStatusMessage = "خطا: timeout";
        }

        // آزادسازی قفل
        await _unitOfWork.BackupSettings.ReleaseBackupLockAsync();
        
        await _unitOfWork.SaveChangesAsync();

        _logger.LogInformation("{Count} پشتیبان‌گیری گیر کرده پاکسازی شد", stuckBackups.Count);

        return stuckBackups.Count;
    }

    /// <summary>
    /// دریافت کلید رمزنگاری
    /// </summary>
    private byte[] GetEncryptionKey()
    {
        // استفاده از یک کلید ثابت (در محیط واقعی از Key Vault یا تنظیمات امن استفاده شود)
        var keyString = _configuration["Backup:EncryptionKey"] ?? "ResnaWebServicesBackup2025Key!";
        using var sha256 = SHA256.Create();
        return sha256.ComputeHash(Encoding.UTF8.GetBytes(keyString));
    }

    /// <summary>
    /// رمزگذاری رشته
    /// </summary>
    private string EncryptString(string plainText)
    {
        var key = GetEncryptionKey();
        using var aes = Aes.Create();
        aes.Key = key;
        aes.GenerateIV();

        using var encryptor = aes.CreateEncryptor();
        var plainBytes = Encoding.UTF8.GetBytes(plainText);
        var cipherBytes = encryptor.TransformFinalBlock(plainBytes, 0, plainBytes.Length);

        var result = new byte[aes.IV.Length + cipherBytes.Length];
        Buffer.BlockCopy(aes.IV, 0, result, 0, aes.IV.Length);
        Buffer.BlockCopy(cipherBytes, 0, result, aes.IV.Length, cipherBytes.Length);

        return Convert.ToBase64String(result);
    }

    /// <summary>
    /// رمزگشایی رشته
    /// </summary>
    private string DecryptString(string cipherText)
    {
        var key = GetEncryptionKey();
        var fullCipher = Convert.FromBase64String(cipherText);

        using var aes = Aes.Create();
        aes.Key = key;

        var iv = new byte[aes.IV.Length];
        var cipher = new byte[fullCipher.Length - iv.Length];

        Buffer.BlockCopy(fullCipher, 0, iv, 0, iv.Length);
        Buffer.BlockCopy(fullCipher, iv.Length, cipher, 0, cipher.Length);

        aes.IV = iv;

        using var decryptor = aes.CreateDecryptor();
        var plainBytes = decryptor.TransformFinalBlock(cipher, 0, cipher.Length);

        return Encoding.UTF8.GetString(plainBytes);
    }

    /// <summary>
    /// تولید نام فایل بکاپ
    /// </summary>
    private string GenerateBackupFileName(BackupType backupType)
    {
        var typeStr = backupType switch
        {
            BackupType.Full => "Full",
            BackupType.DatabaseOnly => "DB",
            BackupType.FoldersOnly => "Files",
            _ => "Unknown"
        };

        return $"Backup_{typeStr}_{DateTime.Now:yyyyMMdd_HHmmss}.zip";
    }

    #endregion
}
