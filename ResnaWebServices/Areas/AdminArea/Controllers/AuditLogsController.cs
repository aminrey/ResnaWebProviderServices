using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ResnaWebServices.CommonLayer.Enums;
using ResnaWebServices.CommonLayer.PublicClasses;
using ResnaWebServices.DataLayer.DTOs;
using ResnaWebServices.DataLayer.Interfaces;
using ResnaWebServices.DataLayer.ViewModels;

namespace ResnaWebServices.Areas.AdminArea.Controllers;

[Area("AdminArea")]
[Authorize(Roles = "SuperAdmin")]
public class AuditLogsController : Controller
{
    private readonly IUnitOfWork _unitOfWork;

    public AuditLogsController(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    // GET: AdminArea/AuditLogs
    public async Task<IActionResult> Index(DateTime? startDate, DateTime? endDate, LogType? logType, string? searchTerm)
    {
        List<DataLayer.Entities.AuditLog> logs;

        if (!string.IsNullOrEmpty(searchTerm))
        {
            logs = await _unitOfWork.AuditLogs.SearchAsync(searchTerm);
        }
        else if (startDate.HasValue && endDate.HasValue)
        {
            logs = await _unitOfWork.AuditLogs.GetByDateRangeAsync(startDate.Value, endDate.Value);
        }
        else if (logType.HasValue)
        {
            logs = await _unitOfWork.AuditLogs.GetByLogTypeAsync(logType.Value);
        }
        else
        {
            var allLogs = await _unitOfWork.AuditLogs.GetAllAsync();
            logs = allLogs.ToList();
        }

        var viewModel = logs.Select(l => new AuditLogViewModel
        {
            Id = l.Id,
            UserId = l.UserId,
            Username = l.Username,
            LogType = l.LogType,
            LogTypeText = GetLogTypeText(l.LogType),
            LogLevel = l.LogLevel,
            LogLevelText = GetLogLevelText(l.LogLevel),
            EntityName = l.EntityName,
            EntityId = l.EntityId,
            OldValues = l.OldValues,
            NewValues = l.NewValues,
            IpAddress = l.IpAddress,
            UserAgent = l.UserAgent,
            RequestUrl = l.RequestUrl,
            HttpMethod = l.HttpMethod,
            Description = l.Description,
            ErrorDetails = l.ErrorDetails,
            Duration = l.Duration,
            CreatedDate = l.CreatedDate,
            CreatedDatePersian = l.CreatedDate.ToPersianDate()
        }).ToList();

        ViewBag.StartDate = startDate;
        ViewBag.EndDate = endDate;
        ViewBag.LogType = logType;
        ViewBag.SearchTerm = searchTerm;

        return View(viewModel);
    }

    // GET: AdminArea/AuditLogs/Details/5
    public async Task<IActionResult> Details(int id)
    {
        var log = await _unitOfWork.AuditLogs.GetByIdAsync(id);
        if (log == null)
        {
            return NotFound();
        }

        var viewModel = new AuditLogViewModel
        {
            Id = log.Id,
            UserId = log.UserId,
            Username = log.Username,
            LogType = log.LogType,
            LogTypeText = GetLogTypeText(log.LogType),
            LogLevel = log.LogLevel,
            LogLevelText = GetLogLevelText(log.LogLevel),
            EntityName = log.EntityName,
            EntityId = log.EntityId,
            OldValues = log.OldValues,
            NewValues = log.NewValues,
            IpAddress = log.IpAddress,
            UserAgent = log.UserAgent,
            RequestUrl = log.RequestUrl,
            HttpMethod = log.HttpMethod,
            Description = log.Description,
            ErrorDetails = log.ErrorDetails,
            Duration = log.Duration,
            CreatedDate = log.CreatedDate,
            CreatedDatePersian = log.CreatedDate.ToPersianDate()
        };

        return View(viewModel);
    }

    // GET: AdminArea/AuditLogs/DeleteOld
    public IActionResult DeleteOld()
    {
        return View(new DeleteOldLogsDto());
    }

    // POST: AdminArea/AuditLogs/DeleteOld
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteOld(DeleteOldLogsDto input)
    {
        if (!ModelState.IsValid)
        {
            return View(input);
        }

        int deletedCount = 0;

        if (input.OlderThanDate.HasValue)
        {
            deletedCount = await _unitOfWork.AuditLogs.DeleteOlderThanAsync(input.OlderThanDate.Value);
            TempData["SuccessMessage"] = $"{deletedCount} لاگ قدیمی‌تر از {input.OlderThanDate.Value.ToPersianDate()} حذف شدند";
        }
        else if (input.KeepCount.HasValue)
        {
            deletedCount = await _unitOfWork.AuditLogs.DeleteOldestAsync(input.KeepCount.Value);
            TempData["SuccessMessage"] = $"{deletedCount} لاگ قدیمی حذف شدند. {input.KeepCount.Value} لاگ اخیر نگهداری شدند";
        }
        else
        {
            ModelState.AddModelError("", "لطفاً یکی از گزینه‌ها را انتخاب کنید");
            return View(input);
        }

        return RedirectToAction(nameof(Index));
    }

    // GET: AdminArea/AuditLogs/Errors
    public async Task<IActionResult> Errors()
    {
        var logs = await _unitOfWork.AuditLogs.GetErrorLogsAsync();

        var viewModel = logs.Select(l => new AuditLogViewModel
        {
            Id = l.Id,
            UserId = l.UserId,
            Username = l.Username,
            LogType = l.LogType,
            LogTypeText = GetLogTypeText(l.LogType),
            LogLevel = l.LogLevel,
            LogLevelText = GetLogLevelText(l.LogLevel),
            EntityName = l.EntityName,
            EntityId = l.EntityId,
            IpAddress = l.IpAddress,
            RequestUrl = l.RequestUrl,
            HttpMethod = l.HttpMethod,
            Description = l.Description,
            ErrorDetails = l.ErrorDetails,
            CreatedDate = l.CreatedDate,
            CreatedDatePersian = l.CreatedDate.ToPersianDate()
        }).ToList();

        return View(viewModel);
    }

    // GET: AdminArea/AuditLogs/Statistics
    public async Task<IActionResult> Statistics()
    {
        var allLogsEnum = await _unitOfWork.AuditLogs.GetAllAsync();
        var allLogs = allLogsEnum.ToList();

        ViewBag.TotalLogs = allLogs.Count();
        ViewBag.TodayLogs = allLogs.Count(l => l.CreatedDate.Date == DateTime.Today);
        ViewBag.ErrorLogs = allLogs.Count(l => l.LogType == LogType.Error || l.LogLevel == CommonLayer.Enums.LogLevel.Error);
        ViewBag.LoginLogs = allLogs.Count(l => l.LogType == LogType.Login);
        ViewBag.CreateLogs = allLogs.Count(l => l.LogType == LogType.Create);
        ViewBag.UpdateLogs = allLogs.Count(l => l.LogType == LogType.Update);
        ViewBag.DeleteLogs = allLogs.Count(l => l.LogType == LogType.Delete);

        return View();
    }

    private string GetLogTypeText(LogType logType)
    {
        return logType switch
        {
            LogType.Login => "ورود",
            LogType.Logout => "خروج",
            LogType.Create => "ایجاد",
            LogType.Update => "ویرایش",
            LogType.Delete => "حذف",
            LogType.View => "مشاهده",
            LogType.Error => "خطا",
            LogType.SecurityFailed => "تلاش ناموفق",
            LogType.AssignRole => "تخصیص نقش",
            LogType.ChangePassword => "تغییر رمز",
            _ => "نامشخص"
        };
    }

    private string GetLogLevelText(CommonLayer.Enums.LogLevel logLevel)
    {
        return logLevel switch
        {
            CommonLayer.Enums.LogLevel.Information => "اطلاعات",
            CommonLayer.Enums.LogLevel.Warning => "هشدار",
            CommonLayer.Enums.LogLevel.Error => "خطا",
            CommonLayer.Enums.LogLevel.Critical => "بحرانی",
            _ => "نامشخص"
        };
    }
}
