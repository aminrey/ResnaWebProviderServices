using Microsoft.Data.SqlClient;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Configuration;
using ResnaWebServices.CommonLayer.Enums;
using ResnaWebServices.DataLayer.Entities.Backup;
using ResnaWebServices.DataLayer.Interfaces;
using ResnaWebServices.DataLayer.ViewModels;
using System.IO.Compression;
using BackupCompressionLevel = ResnaWebServices.CommonLayer.Enums.CompressionLevel;
using ZipCompressionLevel = System.IO.Compression.CompressionLevel;

namespace ResnaWebServices.DataLayer.Services;

/// <summary>
/// بخش اجرای پشتیبان‌گیری
/// </summary>
public partial class BackupService
{
    #region اجرای پشتیبان‌گیری

    /// <summary>
    /// شروع پشتیبان‌گیری دستی
    /// </summary>
    public async Task<(bool Success, string Message, int? BackupId)> StartManualBackupAsync(
        ManualBackupRequestDto request, int? userId = null)
    {
        // بررسی قفل همزمانی
        var settings = await _unitOfWork.BackupSettings.GetOrCreateSettingsAsync();
        if (settings.IsBackupLockEnabled && await _unitOfWork.BackupSettings.IsBackupRunningAsync())
        {
            return (false, "یک پشتیبان‌گیری دیگر در حال اجراست. لطفاً صبر کنید.", null);
        }

        // ایجاد رکورد تاریخچه
        var history = new WebBackupHistory
        {
            BackupType = request.BackupType,
            Status = BackupStatus.Running,
            StartTime = DateTime.Now,
            UserDescription = request.UserDescription,
            CreatedByUserId = userId,
            CompressionLevel = request.CompressionLevel,
            ProgressPercent = 0,
            CurrentStatusMessage = "در حال شروع..."
        };

        await _unitOfWork.BackupHistory.AddAsync(history);
        await _unitOfWork.SaveChangesAsync();

        // تنظیم قفل
        if (settings.IsBackupLockEnabled)
        {
            await _unitOfWork.BackupSettings.SetBackupLockAsync(history.Id);
        }

        // شروع پشتیبان‌گیری در پس‌زمینه با scope جدید
        var backupId = history.Id;
        var backupType = request.BackupType;
        var compressionLevel = request.CompressionLevel;
        var userDescription = request.UserDescription;
        
        _ = Task.Run(async () => 
        {
            // ایجاد scope جدید برای Task پس‌زمینه
            using var scope = _serviceScopeFactory.CreateScope();
            var unitOfWork = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();
            var configuration = scope.ServiceProvider.GetRequiredService<IConfiguration>();
            var logger = scope.ServiceProvider.GetRequiredService<ILogger<BackupService>>();
            
            await ExecuteBackupInternalAsync(backupId, backupType, compressionLevel, userDescription, unitOfWork, configuration, logger);
        });

        return (true, "پشتیبان‌گیری شروع شد", history.Id);
    }

    /// <summary>
    /// اجرای پشتیبان‌گیری با UnitOfWork مستقل
    /// </summary>
    private async Task ExecuteBackupInternalAsync(
        int backupId, 
        BackupType backupType, 
        BackupCompressionLevel compressionLevel, 
        string? userDescription,
        IUnitOfWork unitOfWork,
        IConfiguration configuration,
        ILogger logger)
    {
        try
        {
            // به‌روزرسانی وضعیت
            await UpdateProgressInternalAsync(backupId, 5, "در حال آماده‌سازی...", BackupStatus.Running, unitOfWork);

            var settings = await unitOfWork.BackupSettings.GetOrCreateSettingsAsync();

            // اطمینان از وجود پوشه ذخیره‌سازی
            if (!Directory.Exists(settings.BackupStoragePath))
            {
                Directory.CreateDirectory(settings.BackupStoragePath);
            }

            // ایجاد پوشه موقت در همان پوشه پشتیبان‌گیری (برای دسترسی SQL Server)
            var tempFolder = Path.Combine(settings.BackupStoragePath, $"Temp_{backupId}_{DateTime.Now:yyyyMMddHHmmss}");
            Directory.CreateDirectory(tempFolder);

            try
            {
                var backupFileName = GenerateBackupFileName(backupType);
                var finalZipPath = Path.Combine(settings.BackupStoragePath, backupFileName);

                // پشتیبان‌گیری دیتابیس
                if (backupType == BackupType.Full || backupType == BackupType.DatabaseOnly)
                {
                    await UpdateProgressInternalAsync(backupId, 10, "در حال پشتیبان‌گیری از دیتابیس...", BackupStatus.Running, unitOfWork);
                    await BackupDatabaseInternalAsync(tempFolder, configuration, logger);
                    await UpdateProgressInternalAsync(backupId, 40, "پشتیبان‌گیری دیتابیس تکمیل شد", BackupStatus.Running, unitOfWork);
                }

                // پشتیبان‌گیری پوشه‌ها
                if (backupType == BackupType.Full || backupType == BackupType.FoldersOnly)
                {
                    await UpdateProgressInternalAsync(backupId, 45, "در حال پشتیبان‌گیری از پوشه‌ها...", BackupStatus.Running, unitOfWork);
                    await BackupFoldersInternalAsync(tempFolder, backupId, unitOfWork, logger);
                    await UpdateProgressInternalAsync(backupId, 75, "پشتیبان‌گیری پوشه‌ها تکمیل شد", BackupStatus.Running, unitOfWork);
                }

                // ایجاد فایل توضیحات
                if (!string.IsNullOrEmpty(userDescription))
                {
                    var descPath = Path.Combine(tempFolder, "توضیحات.txt");
                    await File.WriteAllTextAsync(descPath, $"توضیحات پشتیبان:\n{userDescription}\n\nتاریخ: {DateTime.Now:yyyy/MM/dd HH:mm:ss}");
                }

                // فشرده‌سازی
                await UpdateProgressInternalAsync(backupId, 80, "در حال فشرده‌سازی...", BackupStatus.Running, unitOfWork);
                var zipCompressionLevel = ConvertCompressionLevel(compressionLevel);

                // رمزگذاری فایل ZIP
                await CreateEncryptedZipAsync(tempFolder, finalZipPath, settings.DefaultZipPassword, zipCompressionLevel);

                await UpdateProgressInternalAsync(backupId, 90, "در حال تقسیم‌بندی فایل...", BackupStatus.Running, unitOfWork);

                // تقسیم فایل در صورت نیاز
                int partCount = 1;
                long fileSize = new FileInfo(finalZipPath).Length;

                if (settings.MaxPartSizeMB > 0)
                {
                    partCount = await SplitFileAsync(finalZipPath, settings.MaxPartSizeMB);
                }

                // تکمیل پشتیبان‌گیری
                await unitOfWork.BackupHistory.CompleteBackupAsync(backupId, finalZipPath, fileSize, partCount);

                await UpdateProgressInternalAsync(backupId, 100, "پشتیبان‌گیری با موفقیت انجام شد", BackupStatus.Success, unitOfWork);

                logger.LogInformation("پشتیبان‌گیری با شناسه {BackupId} با موفقیت انجام شد. فایل: {FileName}", backupId, backupFileName);

                // حذف بکاپ‌های قدیمی
                await CleanupOldBackupsInternalAsync(unitOfWork, settings, logger);
            }
            finally
            {
                // حذف پوشه موقت
                if (Directory.Exists(tempFolder))
                {
                    Directory.Delete(tempFolder, true);
                }
            }
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "خطا در پشتیبان‌گیری با شناسه {BackupId}: {Message}", backupId, ex.Message);
            await unitOfWork.BackupHistory.FailBackupAsync(backupId, ex.Message);
        }
        finally
        {
            // آزادسازی قفل
            await unitOfWork.BackupSettings.ReleaseBackupLockAsync();
        }
    }

    /// <summary>
    /// پشتیبان‌گیری از دیتابیس (نسخه داخلی)
    /// </summary>
    private async Task BackupDatabaseInternalAsync(string targetFolder, IConfiguration configuration, ILogger logger)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection");
        var builder = new SqlConnectionStringBuilder(connectionString);
        var databaseName = builder.InitialCatalog;

        // مسیر نهایی فایل بکاپ
        var finalBackupPath = Path.Combine(targetFolder, $"{databaseName}.bak");

        // ابتدا پوشه پیش‌فرض بکاپ SQL Server را پیدا می‌کنیم
        var sqlBackupPath = await GetSqlServerBackupPathAsync(connectionString, databaseName, logger);
        
        try
        {
            var sql = $@"
                BACKUP DATABASE [{databaseName}] 
                TO DISK = @backupPath 
                WITH FORMAT, INIT, SKIP, NOREWIND, NOUNLOAD, COMPRESSION,
                STATS = 10";

            await using var connection = new SqlConnection(connectionString);
            await connection.OpenAsync();

            await using var command = new SqlCommand(sql, connection);
            command.Parameters.AddWithValue("@backupPath", sqlBackupPath);
            command.CommandTimeout = 3600; // 1 ساعت

            await command.ExecuteNonQueryAsync();

            logger.LogInformation("پشتیبان‌گیری دیتابیس {Database} در مسیر {Path} تکمیل شد", databaseName, sqlBackupPath);

            // کپی فایل به پوشه مقصد
            if (sqlBackupPath != finalBackupPath)
            {
                // اطمینان از وجود پوشه مقصد
                Directory.CreateDirectory(targetFolder);
                
                // کپی فایل
                File.Copy(sqlBackupPath, finalBackupPath, true);
                logger.LogInformation("فایل بکاپ به {Destination} کپی شد", finalBackupPath);
                
                // حذف فایل موقت
                File.Delete(sqlBackupPath);
            }
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "خطا در پشتیبان‌گیری دیتابیس: {Message}", ex.Message);
            
            // حذف فایل موقت در صورت خطا
            if (File.Exists(sqlBackupPath))
            {
                try { File.Delete(sqlBackupPath); } catch { }
            }
            
            throw;
        }
    }

    /// <summary>
    /// دریافت مسیر پوشه بکاپ پیش‌فرض SQL Server
    /// </summary>
    private async Task<string> GetSqlServerBackupPathAsync(string connectionString, string databaseName, ILogger logger)
    {
        try
        {
            await using var connection = new SqlConnection(connectionString);
            await connection.OpenAsync();

            // دریافت مسیر پیش‌فرض بکاپ SQL Server
            var sql = @"
                SELECT SERVERPROPERTY('InstanceDefaultBackupPath') AS BackupPath";

            await using var command = new SqlCommand(sql, connection);
            var result = await command.ExecuteScalarAsync();

            if (result != null && result != DBNull.Value)
            {
                var backupFolder = result.ToString()!;
                var backupPath = Path.Combine(backupFolder, $"{databaseName}_{DateTime.Now:yyyyMMddHHmmss}.bak");
                logger.LogInformation("مسیر پیش‌فرض بکاپ SQL Server: {Path}", backupFolder);
                return backupPath;
            }
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "خطا در دریافت مسیر پیش‌فرض بکاپ SQL Server");
        }

        // اگر نتوانستیم مسیر پیش‌فرض را بگیریم، از مسیر DATA استفاده می‌کنیم
        try
        {
            await using var connection = new SqlConnection(connectionString);
            await connection.OpenAsync();

            var sql = @"
                SELECT physical_name 
                FROM sys.master_files 
                WHERE database_id = DB_ID(@dbName) AND type = 0";

            await using var command = new SqlCommand(sql, connection);
            command.Parameters.AddWithValue("@dbName", databaseName);
            var result = await command.ExecuteScalarAsync();

            if (result != null && result != DBNull.Value)
            {
                var dataFilePath = result.ToString()!;
                var dataFolder = Path.GetDirectoryName(dataFilePath)!;
                var backupPath = Path.Combine(dataFolder, $"{databaseName}_{DateTime.Now:yyyyMMddHHmmss}.bak");
                logger.LogInformation("استفاده از مسیر DATA برای بکاپ: {Path}", dataFolder);
                return backupPath;
            }
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "خطا در دریافت مسیر DATA");
        }

        // آخرین گزینه: استفاده از پوشه temp سیستم (نه کاربر)
        var systemTempPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData), "SqlBackups");
        Directory.CreateDirectory(systemTempPath);
        var fallbackPath = Path.Combine(systemTempPath, $"{databaseName}_{DateTime.Now:yyyyMMddHHmmss}.bak");
        logger.LogInformation("استفاده از مسیر fallback برای بکاپ: {Path}", systemTempPath);
        return fallbackPath;
    }

    /// <summary>
    /// پشتیبان‌گیری از پوشه‌ها (نسخه داخلی)
    /// </summary>
    private async Task BackupFoldersInternalAsync(string targetFolder, int backupId, IUnitOfWork unitOfWork, ILogger logger)
    {
        var foldersEnumerable = await unitOfWork.BackupFolders.GetActiveFoldersAsync();
        var folders = foldersEnumerable.ToList();
        var foldersFolder = Path.Combine(targetFolder, "Folders");
        Directory.CreateDirectory(foldersFolder);

        if (folders.Count == 0)
        {
            logger.LogInformation("هیچ پوشه‌ای برای پشتیبان‌گیری تعریف نشده است");
            return;
        }

        var totalFolders = folders.Count;
        var processedFolders = 0;
        
        // محاسبه درصد برای هر پوشه (از 45% تا 75% = 30% برای پوشه‌ها)
        var percentPerFolder = 30.0 / totalFolders;

        foreach (var folder in folders)
        {
            if (!Directory.Exists(folder.FolderPath))
            {
                logger.LogWarning("پوشه {FolderPath} وجود ندارد و از پشتیبان‌گیری حذف شد", folder.FolderPath);
                processedFolders++;
                continue;
            }

            var folderName = folder.Name.Replace("/", "_").Replace("\\", "_");
            var targetPath = Path.Combine(foldersFolder, folderName);

            // به‌روزرسانی پیشرفت قبل از شروع کپی
            var currentPercent = 45 + (int)(processedFolders * percentPerFolder);
            await UpdateProgressInternalAsync(backupId, currentPercent, $"در حال پشتیبان‌گیری از پوشه {folder.Name}...", BackupStatus.Running, unitOfWork);

            await CopyDirectoryAsync(folder.FolderPath, targetPath);



            processedFolders++;
            logger.LogInformation("پشتیبان‌گیری پوشه {FolderName} تکمیل شد ({Processed}/{Total})", folder.Name, processedFolders, totalFolders);
        }
    }

    /// <summary>
    /// به‌روزرسانی پیشرفت (نسخه داخلی)
    /// </summary>
    private async Task UpdateProgressInternalAsync(int backupId, int progressPercent, string statusMessage, BackupStatus status, IUnitOfWork unitOfWork)
    {
        await unitOfWork.BackupHistory.UpdateProgressAsync(backupId, progressPercent, statusMessage);

        // ارسال رویداد
        OnProgressChanged?.Invoke(new BackupProgressViewModel
        {
            BackupId = backupId,
            ProgressPercent = progressPercent,
            StatusMessage = statusMessage,
            Status = status,
            IsCompleted = status == BackupStatus.Success || status == BackupStatus.Failed
        });
    }

    /// <summary>
    /// حذف بکاپ‌های قدیمی (نسخه داخلی)
    /// </summary>
    private async Task CleanupOldBackupsInternalAsync(IUnitOfWork unitOfWork, WebBackupSettings settings, ILogger logger)
    {
        var backupsToDelete = await unitOfWork.BackupHistory.GetOldBackupsToDeleteAsync(settings.MaxBackupRetentionCount);

        foreach (var backup in backupsToDelete)
        {
            // حذف فایل
            if (!string.IsNullOrEmpty(backup.FilePath) && File.Exists(backup.FilePath))
            {
                try
                {
                    File.Delete(backup.FilePath);
                    logger.LogInformation("فایل پشتیبان {FilePath} حذف شد", backup.FilePath);
                }
                catch (Exception ex)
                {
                    logger.LogWarning(ex, "خطا در حذف فایل پشتیبان {FilePath}", backup.FilePath);
                }
            }

            // حذف رکورد
            unitOfWork.BackupHistory.Delete(backup);
        }

        await unitOfWork.SaveChangesAsync();
    }

    /// <summary>
    /// کپی دایرکتوری
    /// </summary>
    private async Task CopyDirectoryAsync(string sourceDir, string targetDir)
    {
        Directory.CreateDirectory(targetDir);

        foreach (var file in Directory.GetFiles(sourceDir))
        {
            var destFile = Path.Combine(targetDir, Path.GetFileName(file));
            await Task.Run(() => File.Copy(file, destFile, true));
        }

        foreach (var dir in Directory.GetDirectories(sourceDir))
        {
            var destDir = Path.Combine(targetDir, Path.GetFileName(dir));
            await CopyDirectoryAsync(dir, destDir);
        }
    }

    /// <summary>
    /// ایجاد فایل ZIP رمزگذاری شده
    /// </summary>
    private async Task CreateEncryptedZipAsync(string sourceFolder, string zipPath, string? password, ZipCompressionLevel level)
    {
        await Task.Run(() =>
        {
            if (File.Exists(zipPath))
                File.Delete(zipPath);

            ZipFile.CreateFromDirectory(sourceFolder, zipPath, level, false);
        });

        if (!string.IsNullOrEmpty(password))
        {
            await EncryptFileAsync(zipPath, password);
        }
    }

    /// <summary>
    /// رمزگذاری فایل با AES
    /// </summary>
    private async Task EncryptFileAsync(string filePath, string password)
    {
        var key = GetEncryptionKey();
        var encryptedPath = filePath + ".enc";

        await using var inputStream = File.OpenRead(filePath);
        await using var outputStream = File.Create(encryptedPath);

        using var aes = System.Security.Cryptography.Aes.Create();
        aes.Key = key;
        aes.GenerateIV();

        await outputStream.WriteAsync(aes.IV, 0, aes.IV.Length);

        await using var cryptoStream = new System.Security.Cryptography.CryptoStream(
            outputStream, aes.CreateEncryptor(), System.Security.Cryptography.CryptoStreamMode.Write);

        await inputStream.CopyToAsync(cryptoStream);
        await cryptoStream.FlushFinalBlockAsync();

        File.Delete(filePath);
        File.Move(encryptedPath, filePath);
    }

    /// <summary>
    /// تقسیم فایل به قطعات
    /// </summary>
    private async Task<int> SplitFileAsync(string filePath, int maxPartSizeMB)
    {
        var fileInfo = new FileInfo(filePath);
        var maxPartSize = maxPartSizeMB * 1024L * 1024L;

        if (fileInfo.Length <= maxPartSize)
            return 1;

        var partCount = (int)Math.Ceiling((double)fileInfo.Length / maxPartSize);
        var directory = Path.GetDirectoryName(filePath)!;
        var fileNameWithoutExt = Path.GetFileNameWithoutExtension(filePath);
        var extension = Path.GetExtension(filePath);

        await using var inputStream = File.OpenRead(filePath);
        var buffer = new byte[81920];

        for (int part = 1; part <= partCount; part++)
        {
            var partPath = Path.Combine(directory, $"{fileNameWithoutExt}.part{part:D3}{extension}");
            await using var outputStream = File.Create(partPath);

            long remaining = maxPartSize;
            int bytesRead;

            while (remaining > 0 && (bytesRead = await inputStream.ReadAsync(buffer, 0, (int)Math.Min(buffer.Length, remaining))) > 0)
            {
                await outputStream.WriteAsync(buffer, 0, bytesRead);
                remaining -= bytesRead;
            }
        }

        File.Delete(filePath);
        return partCount;
    }

    /// <summary>
    /// تبدیل سطح فشرده‌سازی
    /// </summary>
    private ZipCompressionLevel ConvertCompressionLevel(BackupCompressionLevel level)
    {
        return level switch
        {
            BackupCompressionLevel.None => ZipCompressionLevel.NoCompression,
            BackupCompressionLevel.Fast => ZipCompressionLevel.Fastest,
            BackupCompressionLevel.Optimal => ZipCompressionLevel.Optimal,
            BackupCompressionLevel.Maximum => ZipCompressionLevel.SmallestSize,
            _ => ZipCompressionLevel.Optimal
        };
    }

    #endregion

    #region دریافت وضعیت پشتیبان‌گیری فعلی

    /// <summary>
    /// دریافت وضعیت پشتیبان‌گیری در حال اجرا
    /// </summary>
    public async Task<BackupProgressViewModel?> GetRunningBackupProgressAsync()
    {
        var runningBackup = await _unitOfWork.BackupHistory.GetRunningBackupAsync();
        if (runningBackup == null) return null;

        return new BackupProgressViewModel
        {
            BackupId = runningBackup.Id,
            ProgressPercent = runningBackup.ProgressPercent,
            StatusMessage = runningBackup.CurrentStatusMessage ?? "",
            Status = runningBackup.Status,
            IsCompleted = false
        };
    }

    /// <summary>
    /// لغو پشتیبان‌گیری
    /// </summary>
    public async Task<bool> CancelBackupAsync(int backupId)
    {
        var backup = await _unitOfWork.BackupHistory.GetByIdAsync(backupId);
        if (backup == null || backup.Status != BackupStatus.Running)
            return false;

        backup.Status = BackupStatus.Cancelled;
        backup.EndTime = DateTime.Now;
        backup.CurrentStatusMessage = "پشتیبان‌گیری لغو شد";

        _unitOfWork.BackupHistory.Update(backup);
        await _unitOfWork.SaveChangesAsync();

        await _unitOfWork.BackupSettings.ReleaseBackupLockAsync();

        _logger.LogInformation("پشتیبان‌گیری با شناسه {BackupId} لغو شد", backupId);

        return true;
    }

    #endregion
}
