using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Configuration;
using ResnaWebServices.CommonLayer.Enums;
using ResnaWebServices.DataLayer.ViewModels;
using System.IO.Compression;

namespace ResnaWebServices.DataLayer.Services;

/// <summary>
/// بخش بازگردانی پشتیبان
/// </summary>
public partial class BackupService
{
    #region بازگردانی پشتیبان

    /// <summary>
    /// شروع بازگردانی پشتیبان
    /// </summary>
    public async Task<(bool Success, string Message)> StartRestoreAsync(RestoreBackupRequestDto request, int? userId = null)
    {
        // بررسی قفل همزمانی
        var settings = await _unitOfWork.BackupSettings.GetOrCreateSettingsAsync();
        if (settings.IsBackupLockEnabled && await _unitOfWork.BackupSettings.IsBackupRunningAsync())
        {
            return (false, "یک عملیات دیگر در حال اجراست. لطفاً صبر کنید.");
        }

        string? backupFilePath = null;

        // تعیین مسیر فایل
        if (request.BackupHistoryId.HasValue)
        {
            var history = await _unitOfWork.BackupHistory.GetByIdAsync(request.BackupHistoryId.Value);
            if (history == null || string.IsNullOrEmpty(history.FilePath))
            {
                return (false, "فایل پشتیبان یافت نشد");
            }

            if (!File.Exists(history.FilePath) && history.PartCount <= 1)
            {
                return (false, "فایل پشتیبان در سرور موجود نیست");
            }

            backupFilePath = history.FilePath;

            // ترکیب قطعات در صورت نیاز
            if (history.PartCount > 1)
            {
                backupFilePath = await MergePartsAsync(history.FilePath, history.PartCount);
            }
        }
        else if (!string.IsNullOrEmpty(request.UploadedFilePath))
        {
            if (!File.Exists(request.UploadedFilePath))
            {
                return (false, "فایل آپلود شده یافت نشد");
            }
            backupFilePath = request.UploadedFilePath;
        }
        else
        {
            return (false, "لطفاً یک فایل پشتیبان انتخاب کنید");
        }

        // شروع بازگردانی در پس‌زمینه
        _ = Task.Run(async () => await ExecuteRestoreAsync(
            backupFilePath!,
            request.ZipPassword ?? settings.DefaultZipPassword,
            request.RestoreDatabase,
            request.RestoreFolders));

        return (true, "بازگردانی شروع شد");
    }

    /// <summary>
    /// اجرای بازگردانی
    /// </summary>
    private async Task ExecuteRestoreAsync(string backupFilePath, string? password, bool restoreDatabase, bool restoreFolders)
    {
        var tempFolder = Path.Combine(Path.GetTempPath(), $"Restore_{DateTime.Now:yyyyMMddHHmmss}");

        try
        {
            Directory.CreateDirectory(tempFolder);

            _logger.LogInformation("شروع بازگردانی از فایل: {FilePath}", backupFilePath);

            // رمزگشایی در صورت نیاز
            var decryptedPath = backupFilePath;
            if (!string.IsNullOrEmpty(password))
            {
                decryptedPath = await DecryptFileAsync(backupFilePath, password);
            }

            // استخراج فایل ZIP
            _logger.LogInformation("در حال استخراج فایل فشرده...");
            ZipFile.ExtractToDirectory(decryptedPath, tempFolder, true);

            // بازگردانی دیتابیس
            if (restoreDatabase)
            {
                var dbBackupPath = Directory.GetFiles(tempFolder, "*.bak", SearchOption.AllDirectories).FirstOrDefault();
                if (!string.IsNullOrEmpty(dbBackupPath))
                {
                    _logger.LogInformation("در حال بازگردانی دیتابیس...");
                    await RestoreDatabaseAsync(dbBackupPath);
                    _logger.LogInformation("بازگردانی دیتابیس تکمیل شد");
                }
                else
                {
                    _logger.LogWarning("فایل بکاپ دیتابیس در فایل پشتیبان یافت نشد");
                }
            }

            // بازگردانی پوشه‌ها
            if (restoreFolders)
            {
                var foldersPath = Path.Combine(tempFolder, "Folders");
                if (Directory.Exists(foldersPath))
                {
                    _logger.LogInformation("در حال بازگردانی پوشه‌ها...");
                    await RestoreFoldersAsync(foldersPath);
                    _logger.LogInformation("بازگردانی پوشه‌ها تکمیل شد");
                }
                else
                {
                    _logger.LogWarning("پوشه‌های پشتیبان در فایل یافت نشد");
                }
            }

            _logger.LogInformation("بازگردانی با موفقیت انجام شد");

            // پاکسازی فایل رمزگشایی شده موقت
            if (decryptedPath != backupFilePath && File.Exists(decryptedPath))
            {
                File.Delete(decryptedPath);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "خطا در بازگردانی پشتیبان");
            throw;
        }
        finally
        {
            // حذف پوشه موقت
            if (Directory.Exists(tempFolder))
            {
                try
                {
                    Directory.Delete(tempFolder, true);
                }
                catch { }
            }

            // آزادسازی قفل
            await _unitOfWork.BackupSettings.ReleaseBackupLockAsync();
        }
    }

    /// <summary>
    /// ترکیب قطعات فایل
    /// </summary>
    private async Task<string> MergePartsAsync(string originalPath, int partCount)
    {
        var directory = Path.GetDirectoryName(originalPath)!;
        var fileNameWithoutExt = Path.GetFileNameWithoutExtension(originalPath);
        var extension = Path.GetExtension(originalPath);

        var mergedPath = Path.Combine(directory, $"{fileNameWithoutExt}_merged{extension}");

        await using var outputStream = File.Create(mergedPath);

        for (int part = 1; part <= partCount; part++)
        {
            var partPath = Path.Combine(directory, $"{fileNameWithoutExt}.part{part:D3}{extension}");
            if (!File.Exists(partPath))
            {
                throw new FileNotFoundException($"قطعه {part} از فایل پشتیبان یافت نشد: {partPath}");
            }

            await using var inputStream = File.OpenRead(partPath);
            await inputStream.CopyToAsync(outputStream);
        }

        return mergedPath;
    }

    /// <summary>
    /// رمزگشایی فایل
    /// </summary>
    private async Task<string> DecryptFileAsync(string filePath, string password)
    {
        var key = GetEncryptionKey();
        var decryptedPath = filePath + ".dec";

        await using var inputStream = File.OpenRead(filePath);
        await using var outputStream = File.Create(decryptedPath);

        using var aes = System.Security.Cryptography.Aes.Create();
        aes.Key = key;

        // خواندن IV از ابتدای فایل
        var iv = new byte[16];
        await inputStream.ReadAsync(iv, 0, iv.Length);
        aes.IV = iv;

        await using var cryptoStream = new System.Security.Cryptography.CryptoStream(
            inputStream, aes.CreateDecryptor(), System.Security.Cryptography.CryptoStreamMode.Read);

        await cryptoStream.CopyToAsync(outputStream);

        return decryptedPath;
    }

    /// <summary>
    /// بازگردانی دیتابیس
    /// </summary>
    private async Task RestoreDatabaseAsync(string backupPath)
    {
        var connectionString = _configuration.GetConnectionString("DefaultConnection");
        var builder = new SqlConnectionStringBuilder(connectionString);
        var databaseName = builder.InitialCatalog;

        // اتصال به master برای بازگردانی
        builder.InitialCatalog = "master";

        var sql = $@"
            USE [master];
            
            -- قطع تمام اتصالات به دیتابیس
            ALTER DATABASE [{databaseName}] SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
            
            -- بازگردانی دیتابیس
            RESTORE DATABASE [{databaseName}] 
            FROM DISK = @backupPath 
            WITH REPLACE, RECOVERY;
            
            -- برگرداندن به حالت چند کاربره
            ALTER DATABASE [{databaseName}] SET MULTI_USER;";

        await using var connection = new SqlConnection(builder.ConnectionString);
        await connection.OpenAsync();

        await using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@backupPath", backupPath);
        command.CommandTimeout = 3600; // 1 ساعت

        await command.ExecuteNonQueryAsync();
    }

    /// <summary>
    /// بازگردانی پوشه‌ها
    /// </summary>
    private async Task RestoreFoldersAsync(string sourceFoldersPath)
    {
        var folders = await _unitOfWork.BackupFolders.GetActiveFoldersAsync();

        foreach (var folder in folders)
        {
            var sourceFolder = Path.Combine(sourceFoldersPath, folder.Name);
            if (!Directory.Exists(sourceFolder))
            {
                _logger.LogWarning("پوشه '{Name}' در فایل پشتیبان یافت نشد", folder.Name);
                continue;
            }

            // ایجاد پوشه مقصد در صورت عدم وجود
            if (!Directory.Exists(folder.FolderPath))
            {
                Directory.CreateDirectory(folder.FolderPath);
            }

            // کپی فایل‌ها
            await CopyDirectoryAsync(sourceFolder, folder.FolderPath);
            _logger.LogInformation("پوشه '{Name}' بازگردانی شد", folder.Name);
        }
    }

    #endregion

    #region دانلود فایل پشتیبان

    /// <summary>
    /// دریافت مسیر فایل برای دانلود
    /// </summary>
    public async Task<(bool Success, string? FilePath, string? FileName, string? Message)> GetDownloadFilePathAsync(int historyId)
    {
        var history = await _unitOfWork.BackupHistory.GetByIdAsync(historyId);
        if (history == null || string.IsNullOrEmpty(history.FilePath))
        {
            return (false, null, null, "فایل پشتیبان یافت نشد");
        }

        if (history.Status != BackupStatus.Success)
        {
            return (false, null, null, "این پشتیبان‌گیری موفق نبوده است");
        }

        // اگر فایل تکی است
        if (history.PartCount <= 1)
        {
            if (!File.Exists(history.FilePath))
            {
                return (false, null, null, "فایل در سرور موجود نیست");
            }
            return (true, history.FilePath, history.FileName, null);
        }

        // اگر فایل تقسیم‌شده است، باید ترکیب شود
        try
        {
            var mergedPath = await MergePartsAsync(history.FilePath, history.PartCount);
            return (true, mergedPath, history.FileName, null);
        }
        catch (Exception ex)
        {
            return (false, null, null, $"خطا در ترکیب قطعات: {ex.Message}");
        }
    }

    /// <summary>
    /// دریافت لیست قطعات فایل
    /// </summary>
    public async Task<List<(string PartName, string PartPath, long Size)>> GetFilePartsAsync(int historyId)
    {
        var result = new List<(string, string, long)>();

        var history = await _unitOfWork.BackupHistory.GetByIdAsync(historyId);
        if (history == null || string.IsNullOrEmpty(history.FilePath))
            return result;

        if (history.PartCount <= 1)
        {
            if (File.Exists(history.FilePath))
            {
                var fi = new FileInfo(history.FilePath);
                result.Add((fi.Name, fi.FullName, fi.Length));
            }
            return result;
        }

        var directory = Path.GetDirectoryName(history.FilePath)!;
        var fileNameWithoutExt = Path.GetFileNameWithoutExtension(history.FilePath);
        var extension = Path.GetExtension(history.FilePath);

        for (int part = 1; part <= history.PartCount; part++)
        {
            var partPath = Path.Combine(directory, $"{fileNameWithoutExt}.part{part:D3}{extension}");
            if (File.Exists(partPath))
            {
                var fi = new FileInfo(partPath);
                result.Add((fi.Name, fi.FullName, fi.Length));
            }
        }

        return result;
    }

    #endregion

    #region تست صحت بکاپ

    /// <summary>
    /// تست صحت فایل پشتیبان
    /// </summary>
    public async Task<(bool Success, string Message)> ValidateBackupAsync(int historyId)
    {
        var history = await _unitOfWork.BackupHistory.GetByIdAsync(historyId);
        if (history == null || string.IsNullOrEmpty(history.FilePath))
        {
            return (false, "فایل پشتیبان یافت نشد");
        }

        try
        {
            var settings = await _unitOfWork.BackupSettings.GetOrCreateSettingsAsync();
            var filePath = history.FilePath;

            // ترکیب قطعات در صورت نیاز
            if (history.PartCount > 1)
            {
                filePath = await MergePartsAsync(history.FilePath, history.PartCount);
            }

            // رمزگشایی در صورت نیاز
            if (!string.IsNullOrEmpty(settings.DefaultZipPassword))
            {
                filePath = await DecryptFileAsync(filePath, settings.DefaultZipPassword);
            }

            // تست باز کردن فایل ZIP
            using var archive = ZipFile.OpenRead(filePath);
            var entries = archive.Entries.ToList();

            // پاکسازی فایل‌های موقت
            if (filePath != history.FilePath)
            {
                File.Delete(filePath);
            }

            // به‌روزرسانی نتیجه تست
            history.IsValidated = true;
            history.ValidationResult = true;
            _unitOfWork.BackupHistory.Update(history);
            await _unitOfWork.SaveChangesAsync();

            return (true, $"فایل پشتیبان معتبر است. تعداد {entries.Count} فایل در آرشیو موجود است.");
        }
        catch (Exception ex)
        {
            // به‌روزرسانی نتیجه تست
            history.IsValidated = true;
            history.ValidationResult = false;
            _unitOfWork.BackupHistory.Update(history);
            await _unitOfWork.SaveChangesAsync();

            return (false, $"فایل پشتیبان معتبر نیست: {ex.Message}");
        }
    }

    #endregion
}
