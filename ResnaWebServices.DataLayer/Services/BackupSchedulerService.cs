using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using ResnaWebServices.DataLayer.Interfaces;
using ResnaWebServices.DataLayer.ViewModels;

namespace ResnaWebServices.DataLayer.Services;

/// <summary>
/// سرویس پس‌زمینه برای اجرای خودکار پشتیبان‌گیری‌های زمان‌بندی شده
/// </summary>
public class BackupSchedulerService : BackgroundService
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<BackupSchedulerService> _logger;
    private readonly TimeSpan _checkInterval = TimeSpan.FromMinutes(1);

    public BackupSchedulerService(
        IServiceProvider serviceProvider,
        ILogger<BackupSchedulerService> logger)
    {
        _serviceProvider = serviceProvider;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("سرویس زمان‌بندی پشتیبان‌گیری شروع شد");

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await CheckAndExecuteSchedulesAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "خطا در بررسی زمان‌بندی‌های پشتیبان‌گیری");
            }

            await Task.Delay(_checkInterval, stoppingToken);
        }

        _logger.LogInformation("سرویس زمان‌بندی پشتیبان‌گیری متوقف شد");
    }

    /// <summary>
    /// بررسی و اجرای زمان‌بندی‌های سررسید شده
    /// </summary>
    private async Task CheckAndExecuteSchedulesAsync()
    {
        using var scope = _serviceProvider.CreateScope();
        var unitOfWork = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();
        var backupService = scope.ServiceProvider.GetRequiredService<BackupService>();

        // دریافت زمان‌بندی‌های سررسید شده
        var dueSchedules = await unitOfWork.BackupSchedules.GetDueSchedulesAsync();

        foreach (var schedule in dueSchedules)
        {
            _logger.LogInformation("اجرای زمان‌بندی پشتیبان‌گیری: {Name}", schedule.Name);

            // شروع پشتیبان‌گیری
            var request = new ManualBackupRequestDto
            {
                BackupType = schedule.BackupType,
                CompressionLevel = schedule.CompressionLevel,
                UserDescription = $"پشتیبان‌گیری خودکار - {schedule.Name}"
            };

            var result = await backupService.StartManualBackupAsync(request, null);

            if (result.Success)
            {
                // به‌روزرسانی زمان اجرای بعدی
                await unitOfWork.BackupSchedules.UpdateNextRunTimeAsync(schedule.Id);

                _logger.LogInformation("پشتیبان‌گیری زمان‌بندی شده '{Name}' شروع شد. BackupId: {BackupId}",
                    schedule.Name, result.BackupId);

                // اگر ارسال فعال است، پس از تکمیل ارسال شود
                if (schedule.EnableTransfer && result.BackupId.HasValue)
                {
                    // ارسال به FTP/SFTP بعد از تکمیل پشتیبان‌گیری
                    // این کار باید در BackupService.Execute.cs بعد از تکمیل انجام شود
                }
            }
            else
            {
                _logger.LogWarning("پشتیبان‌گیری زمان‌بندی شده '{Name}' شروع نشد: {Message}",
                    schedule.Name, result.Message);
            }
        }
    }
}
