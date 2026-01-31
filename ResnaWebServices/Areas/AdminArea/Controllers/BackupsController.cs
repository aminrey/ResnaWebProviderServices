using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ResnaWebServices.CommonLayer.Enums;
using ResnaWebServices.DataLayer.Services;
using ResnaWebServices.DataLayer.ViewModels;
using System.Security.Claims;

namespace ResnaWebServices.Areas.AdminArea.Controllers;

/// <summary>
/// کنترلر مدیریت پشتیبان‌گیری
/// </summary>
[Area("AdminArea")]
[Authorize(Roles = "SuperAdmin,Admin")]
public class BackupsController : Controller
{
    private readonly BackupService _backupService;
    private readonly AuditLogService _auditLogService;

    public BackupsController(BackupService backupService, AuditLogService auditLogService)
    {
        _backupService = backupService;
        _auditLogService = auditLogService;
    }

    #region داشبورد

    /// <summary>
    /// صفحه اصلی داشبورد پشتیبان‌گیری
    /// </summary>
    public async Task<IActionResult> Index()
    {
        var dashboard = await _backupService.GetDashboardAsync();
        return View(dashboard);
    }

    #endregion

    #region پوشه‌ها

    /// <summary>
    /// صفحه مدیریت پوشه‌ها
    /// </summary>
    public async Task<IActionResult> Folders()
    {
        var folders = await _backupService.GetFoldersAsync();
        return View(folders);
    }

    /// <summary>
    /// ایجاد پوشه جدید
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateFolder([FromBody] CreateBackupFolderDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var result = await _backupService.CreateFolderAsync(dto);

        await _auditLogService.LogCreateAsync("WebBackupFolder", result.Id, dto, "ایجاد پوشه پشتیبان‌گیری");

        return Ok(result);
    }

    /// <summary>
    /// ویرایش پوشه
    /// </summary>
    [HttpPut]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateFolder([FromBody] UpdateBackupFolderDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var result = await _backupService.UpdateFolderAsync(dto);
        if (result == null)
            return NotFound();

        await _auditLogService.LogUpdateAsync("WebBackupFolder", dto.Id, null!, dto, "ویرایش پوشه پشتیبان‌گیری");

        return Ok(result);
    }

    /// <summary>
    /// حذف پوشه
    /// </summary>
    [HttpDelete]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteFolder(int id)
    {
        var result = await _backupService.DeleteFolderAsync(id);
        if (!result)
            return NotFound();

        await _auditLogService.LogDeleteAsync("WebBackupFolder", id, null!, "حذف پوشه پشتیبان‌گیری");

        return Ok();
    }

    /// <summary>
    /// مدال ایجاد/ویرایش پوشه
    /// </summary>
    public async Task<IActionResult> FolderModal(int? id)
    {
        if (id.HasValue && id > 0)
        {
            var folder = await _backupService.GetFolderByIdAsync(id.Value);
            return PartialView("_FolderModal", folder);
        }
        return PartialView("_FolderModal", null);
    }

    /// <summary>
    /// مدال حذف پوشه
    /// </summary>
    public async Task<IActionResult> DeleteFolderModal(int id)
    {
        var folder = await _backupService.GetFolderByIdAsync(id);
        if (folder == null)
            return NotFound();
        return PartialView("_DeleteFolderModal", folder);
    }

    #endregion

    #region تنظیمات

    /// <summary>
    /// صفحه تنظیمات
    /// </summary>
    public async Task<IActionResult> Settings()
    {
        var settings = await _backupService.GetSettingsAsync();
        return View(settings);
    }

    /// <summary>
    /// ذخیره تنظیمات
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SaveSettings([FromBody] UpdateBackupSettingsDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var result = await _backupService.UpdateSettingsAsync(dto);

        await _auditLogService.LogUpdateAsync("WebBackupSettings", dto.Id, null!, dto, "ویرایش تنظیمات پشتیبان‌گیری");

        return Ok(result);
    }

    #endregion

    #region زمان‌بندی

    /// <summary>
    /// صفحه مدیریت زمان‌بندی‌ها
    /// </summary>
    public async Task<IActionResult> Schedules()
    {
        var schedules = await _backupService.GetSchedulesAsync();
        return View(schedules);
    }

    /// <summary>
    /// ایجاد زمان‌بندی جدید
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateSchedule([FromBody] CreateBackupScheduleDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var result = await _backupService.CreateScheduleAsync(dto);
        if (!result.Success)
            return BadRequest(new { message = result.Message });

        await _auditLogService.LogCreateAsync("WebBackupSchedule", result.Data?.Id ?? 0, dto, "ایجاد زمان‌بندی پشتیبان‌گیری");

        return Ok(result.Data);
    }

    /// <summary>
    /// ویرایش زمان‌بندی
    /// </summary>
    [HttpPut]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateSchedule([FromBody] UpdateBackupScheduleDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var result = await _backupService.UpdateScheduleAsync(dto);
        if (!result.Success)
            return BadRequest(new { message = result.Message });

        await _auditLogService.LogUpdateAsync("WebBackupSchedule", dto.Id, null!, dto, "ویرایش زمان‌بندی پشتیبان‌گیری");

        return Ok(result.Data);
    }

    /// <summary>
    /// حذف زمان‌بندی
    /// </summary>
    [HttpDelete]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteSchedule(int id)
    {
        var result = await _backupService.DeleteScheduleAsync(id);
        if (!result)
            return NotFound();

        await _auditLogService.LogDeleteAsync("WebBackupSchedule", id, null!, "حذف زمان‌بندی پشتیبان‌گیری");

        return Ok();
    }

    /// <summary>
    /// فعال/غیرفعال کردن زمان‌بندی
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleSchedule(int id)
    {
        var result = await _backupService.ToggleScheduleActiveAsync(id);
        if (!result)
            return NotFound();

        return Ok();
    }

    /// <summary>
    /// دریافت یک زمان‌بندی برای ویرایش
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetSchedule(int id)
    {
        var schedule = await _backupService.GetScheduleByIdAsync(id);
        if (schedule == null)
            return NotFound();

        return Ok(schedule);
    }

    /// <summary>
    /// اجرای فوری یک زمان‌بندی
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RunScheduleNow(int id)
    {
        var schedule = await _backupService.GetScheduleByIdAsync(id);
        if (schedule == null)
            return NotFound();

        var request = new ManualBackupRequestDto
        {
            BackupType = schedule.BackupType,
            CompressionLevel = schedule.CompressionLevel,
            UserDescription = $"اجرای فوری زمان‌بندی: {schedule.Name}"
        };

        var result = await _backupService.StartManualBackupAsync(request, GetUserId());

        if (!result.Success)
            return BadRequest(new { message = result.Message });

        await _auditLogService.LogAsync(
            LogType.Create,
            $"اجرای فوری زمان‌بندی '{schedule.Name}'",
            "WebBackupHistory",
            result.BackupId);

        return Ok(new { backupId = result.BackupId, message = "پشتیبان‌گیری شروع شد" });
    }

    /// <summary>
    /// مدال ایجاد/ویرایش زمان‌بندی
    /// </summary>
    public async Task<IActionResult> ScheduleModal(int? id)
    {
        if (id.HasValue && id > 0)
        {
            var schedule = await _backupService.GetScheduleByIdAsync(id.Value);
            return PartialView("_ScheduleModal", schedule);
        }
        return PartialView("_ScheduleModal", null);
    }

    /// <summary>
    /// مدال حذف زمان‌بندی
    /// </summary>
    public async Task<IActionResult> DeleteScheduleModal(int id)
    {
        var schedule = await _backupService.GetScheduleByIdAsync(id);
        if (schedule == null)
            return NotFound();
        return PartialView("_DeleteScheduleModal", schedule);
    }

    #endregion

    #region تاریخچه

    /// <summary>
    /// صفحه تاریخچه پشتیبان‌گیری با فیلتر و صفحه‌بندی
    /// </summary>
    public async Task<IActionResult> History(int? backupType, int? status, string? fromDate, string? toDate, int page = 1)
    {
        // ذخیره فیلترها در ViewBag
        ViewBag.FilterBackupType = backupType;
        ViewBag.FilterStatus = status;
        ViewBag.FilterFromDate = fromDate;
        ViewBag.FilterToDate = toDate;

        // تبدیل تاریخ‌ها
        DateTime? from = null, to = null;
        if (DateTime.TryParse(fromDate, out var fromParsed)) from = fromParsed;
        if (DateTime.TryParse(toDate, out var toParsed)) to = toParsed.AddDays(1);

        // دریافت لیست با فیلتر و صفحه‌بندی
        var result = await _backupService.GetHistoryPaginatedAsync(
            backupType: (BackupType?)backupType,
            status: (BackupStatus?)status,
            fromDate: from,
            toDate: to,
            page: page,
            pageSize: 20);

        return View(result);
    }

    /// <summary>
    /// جزئیات یک پشتیبان
    /// </summary>
    public async Task<IActionResult> Details(int id)
    {
        var history = await _backupService.GetHistoryByIdAsync(id);
        if (history == null)
            return NotFound();

        return View(history);
    }

    /// <summary>
    /// حذف رکورد تاریخچه
    /// </summary>
    [HttpDelete]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteHistory(int id)
    {
        var result = await _backupService.DeleteHistoryAsync(id, true);
        if (!result.Success)
            return BadRequest(new { message = result.Message });

        await _auditLogService.LogDeleteAsync("WebBackupHistory", id, null!, "حذف رکورد پشتیبان‌گیری");

        return Ok();
    }

    /// <summary>
    /// پاکسازی پشتیبان‌های قدیمی
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CleanupOldBackups()
    {
        var count = await _backupService.CleanupStuckBackupsAsync();
        
        await _auditLogService.LogAsync(
            LogType.Delete,
            $"پاکسازی {count} پشتیبان قدیمی/گیرکرده",
            "WebBackupHistory");

        return Ok(new { message = $"{count} پشتیبان قدیمی/گیرکرده پاکسازی شد", deletedCount = count });
    }

    /// <summary>
    /// پاکسازی پشتیبان‌های گیر کرده
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CleanupStuckBackups()
    {
        var count = await _backupService.CleanupStuckBackupsAsync();
        
        await _auditLogService.LogAsync(
            LogType.Delete,
            $"پاکسازی {count} پشتیبان گیر کرده",
            "WebBackupHistory");

        return Ok(new { message = $"{count} پشتیبان گیر کرده پاکسازی شد", deletedCount = count });
    }

    #endregion

    #region اجرای پشتیبان‌گیری

    /// <summary>
    /// شروع پشتیبان‌گیری دستی
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> StartBackup([FromBody] ManualBackupRequestDto request)
    {
        var userId = GetUserId();
        var result = await _backupService.StartManualBackupAsync(request, userId);

        if (!result.Success)
            return BadRequest(new { message = result.Message });

        await _auditLogService.LogAsync(
            LogType.Create,
            "شروع پشتیبان‌گیری دستی",
            "WebBackupHistory",
            result.BackupId,
            newValues: request);

        return Ok(new { backupId = result.BackupId, message = result.Message });
    }

    /// <summary>
    /// دریافت وضعیت پشتیبان‌گیری در حال اجرا
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetBackupProgress()
    {
        var progress = await _backupService.GetRunningBackupProgressAsync();
        return Ok(progress);
    }

    /// <summary>
    /// لغو پشتیبان‌گیری
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CancelBackup(int id)
    {
        var result = await _backupService.CancelBackupAsync(id);
        if (!result)
            return BadRequest(new { message = "امکان لغو وجود ندارد" });

        await _auditLogService.LogAsync(
            LogType.Update,
            "لغو پشتیبان‌گیری",
            "WebBackupHistory",
            id);

        return Ok();
    }

    #endregion

    #region بازگردانی

    /// <summary>
    /// صفحه بازگردانی
    /// </summary>
    public async Task<IActionResult> Restore(int? backupId, bool? restoreDatabase, bool? restoreFolders)
    {
        var model = new RestoreViewModel
        {
            BackupId = backupId,
            RestoreDatabase = restoreDatabase ?? false,
            RestoreFolders = restoreFolders ?? false
        };

        // دریافت لیست پشتیبان‌های قابل بازگردانی
        model.AvailableBackups = await _backupService.GetRestorableBackupsAsync();

        // اگر پشتیبان انتخاب شده، اطلاعات آن را بگیر
        if (backupId.HasValue)
        {
            model.BackupInfo = await _backupService.GetHistoryByIdAsync(backupId.Value);
            if (model.BackupInfo != null)
            {
                // تنظیم پیش‌فرض‌ها براساس نوع پشتیبان
                if (!restoreDatabase.HasValue)
                    model.RestoreDatabase = model.BackupInfo.IncludesDatabase;
                if (!restoreFolders.HasValue)
                    model.RestoreFolders = model.BackupInfo.IncludesFolders;
            }
        }

        return View(model);
    }

    /// <summary>
    /// شروع بازگردانی
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> StartRestore([FromBody] StartRestoreRequestDto request)
    {
        var restoreRequest = new RestoreBackupRequestDto
        {
            BackupHistoryId = request.BackupId,
            RestoreDatabase = request.RestoreDatabase,
            RestoreFolders = request.RestoreFolders,
            ZipPassword = request.ZipPassword
        };

        var result = await _backupService.StartRestoreAsync(restoreRequest, GetUserId());

        if (!result.Success)
            return BadRequest(new { message = result.Message });

        await _auditLogService.LogAsync(
            LogType.Update,
            "شروع بازگردانی پشتیبان",
            "WebBackupHistory",
            request.BackupId);

        return Ok(new { message = result.Message });
    }

    #endregion

    #region دانلود

    /// <summary>
    /// دانلود فایل پشتیبان
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> Download(int id)
    {
        var result = await _backupService.GetDownloadFilePathAsync(id);

        if (!result.Success)
            return NotFound(result.Message);

        var stream = System.IO.File.OpenRead(result.FilePath!);
        return File(stream, "application/zip", result.FileName);
    }

    /// <summary>
    /// تست صحت فایل پشتیبان
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ValidateBackup(int id)
    {
        var result = await _backupService.ValidateBackupAsync(id);
        if (!result.Success)
            return BadRequest(new { message = result.Message });

        return Ok(new { message = result.Message });
    }

    #endregion

    #region متدهای کمکی

    private int? GetUserId()
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        return int.TryParse(userIdClaim, out var userId) ? userId : null;
    }

    private string GetUsername()
    {
        return User.Identity?.Name ?? "Unknown";
    }

    #endregion
}
