using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ResnaWebServices.CommonLayer.Enums;
using ResnaWebServices.DataLayer.Services;
using ResnaWebServices.DataLayer.ViewModels;
using System.Security.Claims;

namespace ResnaWebServices.Areas.AdminArea.Controllers;

/// <summary>
/// کنترلر مدیریت تیکت‌ها - پنل ادمین
/// </summary>
[Area("AdminArea")]
[Authorize(Roles = "SuperAdmin,Admin,Manager")]
public class TicketsController : Controller
{
    private readonly ITicketService _ticketService;

    public TicketsController(ITicketService ticketService)
    {
        _ticketService = ticketService;
    }

    /// <summary>
    /// دریافت شناسه کاربر جاری
    /// </summary>
    private int GetCurrentUserId()
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        return int.Parse(userIdClaim ?? "0");
    }

    /// <summary>
    /// دریافت IP کاربر
    /// </summary>
    private string? GetClientIp()
    {
        return HttpContext.Connection.RemoteIpAddress?.ToString();
    }

    #region لیست و مشاهده

    /// <summary>
    /// لیست همه تیکت‌ها
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> Index(TicketFilterDto filter)
    {
        var result = await _ticketService.SearchTicketsAsync(filter);

        // Lookups برای فیلتر
        ViewBag.Statuses = await _ticketService.GetStatusesAsync();
        ViewBag.Priorities = await _ticketService.GetPrioritiesAsync();
        ViewBag.Categories = await _ticketService.GetCategoriesAsync();
        ViewBag.Filter = filter;

        return View(result);
    }

    /// <summary>
    /// تیکت‌های بخش من
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> MyDepartment(TicketFilterDto filter, OrderApprovalSteps? department = null)
    {
        // اگر دپارتمان مشخص نشده، از نقش کاربر استفاده شود
        if (department == null)
        {
            // تعیین دپارتمان بر اساس نقش
            if (User.IsInRole("TechnicalManager"))
                department = OrderApprovalSteps.TechnicalManager;
            else if (User.IsInRole("Accounting"))
                department = OrderApprovalSteps.Accounting;
            // و غیره...
        }

        if (department.HasValue)
        {
            filter.Department = department;
        }

        var result = await _ticketService.SearchTicketsAsync(filter);

        ViewBag.Statuses = await _ticketService.GetStatusesAsync();
        ViewBag.Priorities = await _ticketService.GetPrioritiesAsync();
        ViewBag.Categories = await _ticketService.GetCategoriesAsync();
        ViewBag.Filter = filter;
        ViewBag.CurrentDepartment = department;

        return View("Index", result);
    }

    /// <summary>
    /// تیکت‌های اختصاص داده شده به من
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> AssignedToMe(TicketFilterDto filter)
    {
        filter.AssignedToUserId = GetCurrentUserId();
        var result = await _ticketService.SearchTicketsAsync(filter);

        ViewBag.Statuses = await _ticketService.GetStatusesAsync();
        ViewBag.Priorities = await _ticketService.GetPrioritiesAsync();
        ViewBag.Categories = await _ticketService.GetCategoriesAsync();
        ViewBag.Filter = filter;

        return View("Index", result);
    }

    /// <summary>
    /// مشاهده جزئیات تیکت
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        var ticket = await _ticketService.GetTicketAsync(id, includeInternalNotes: true);

        if (ticket == null)
        {
            TempData["ErrorMessage"] = "تیکت یافت نشد";
            return RedirectToAction(nameof(Index));
        }

        // تنظیمات
        ViewBag.Settings = await _ticketService.GetSettingsAsync();
        ViewBag.Statuses = await _ticketService.GetStatusesAsync();
        ViewBag.Priorities = await _ticketService.GetPrioritiesAsync();

        return View(ticket);
    }

    #endregion

    #region پاسخ و یادداشت

    /// <summary>
    /// ارسال پاسخ به تیکت
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Reply(AddTicketMessageDto model, List<IFormFile>? files)
    {
        if (string.IsNullOrWhiteSpace(model.Content))
        {
            TempData["ErrorMessage"] = "متن پیام الزامی است";
            return RedirectToAction(nameof(Details), new { id = model.TicketId });
        }

        try
        {
            var userId = GetCurrentUserId();

            TicketMessageViewModel message;

            if (model.IsInternalNote)
            {
                // یادداشت داخلی
                message = await _ticketService.AddInternalNoteAsync(userId, model.TicketId, model.Content);
            }
            else
            {
                // پاسخ عادی
                message = await _ticketService.AddMessageAsync(userId, model, isStaffReply: true, GetClientIp());
            }

            // آپلود فایل‌ها
            if (files != null && files.Any())
            {
                foreach (var file in files)
                {
                    try
                    {
                        await _ticketService.UploadAttachmentAsync(userId, message.Id, file);
                    }
                    catch (Exception ex)
                    {
                        TempData["WarningMessage"] = $"خطا در آپلود فایل {file.FileName}: {ex.Message}";
                    }
                }
            }

            var messageType = model.IsInternalNote ? "یادداشت داخلی" : "پاسخ";
            TempData["SuccessMessage"] = $"{messageType} با موفقیت ثبت شد";
        }
        catch (Exception ex)
        {
            TempData["ErrorMessage"] = ex.Message;
        }

        return RedirectToAction(nameof(Details), new { id = model.TicketId });
    }

    #endregion

    #region تغییر وضعیت

    /// <summary>
    /// تغییر وضعیت تیکت
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ChangeStatus(ChangeTicketStatusDto model)
    {
        try
        {
            var userId = GetCurrentUserId();
            await _ticketService.ChangeStatusAsync(userId, model);
            TempData["SuccessMessage"] = "وضعیت تیکت با موفقیت تغییر کرد";
        }
        catch (Exception ex)
        {
            TempData["ErrorMessage"] = ex.Message;
        }

        return RedirectToAction(nameof(Details), new { id = model.TicketId });
    }

    /// <summary>
    /// بستن تیکت
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Close(int id, string? reason)
    {
        try
        {
            var userId = GetCurrentUserId();
            await _ticketService.CloseTicketAsync(userId, id, reason);
            TempData["SuccessMessage"] = "تیکت با موفقیت بسته شد";
        }
        catch (Exception ex)
        {
            TempData["ErrorMessage"] = ex.Message;
        }

        return RedirectToAction(nameof(Details), new { id });
    }

    /// <summary>
    /// بازگشایی تیکت
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Reopen(int id, string? reason)
    {
        try
        {
            var userId = GetCurrentUserId();
            await _ticketService.ReopenTicketAsync(userId, id, reason);
            TempData["SuccessMessage"] = "تیکت با موفقیت بازگشایی شد";
        }
        catch (Exception ex)
        {
            TempData["ErrorMessage"] = ex.Message;
        }

        return RedirectToAction(nameof(Details), new { id });
    }

    #endregion

    #region ارجاع و تخصیص

    /// <summary>
    /// ارجاع تیکت به بخش/کاربر دیگر
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Assign(AssignTicketDto model)
    {
        try
        {
            var userId = GetCurrentUserId();
            await _ticketService.AssignTicketAsync(userId, model);
            TempData["SuccessMessage"] = "تیکت با موفقیت ارجاع شد";
        }
        catch (Exception ex)
        {
            TempData["ErrorMessage"] = ex.Message;
        }

        return RedirectToAction(nameof(Details), new { id = model.TicketId });
    }

    /// <summary>
    /// گرفتن تیکت توسط کاربر جاری
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> TakeTicket(int id)
    {
        try
        {
            var userId = GetCurrentUserId();
            await _ticketService.AssignToUserAsync(userId, id, userId, "تیکت توسط کاربر گرفته شد");
            TempData["SuccessMessage"] = "تیکت به شما اختصاص یافت";
        }
        catch (Exception ex)
        {
            TempData["ErrorMessage"] = ex.Message;
        }

        return RedirectToAction(nameof(Details), new { id });
    }

    /// <summary>
    /// آزادسازی تیکت
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ReleaseTicket(int id)
    {
        try
        {
            var userId = GetCurrentUserId();
            await _ticketService.UnassignTicketAsync(userId, id);
            TempData["SuccessMessage"] = "تیکت آزاد شد";
        }
        catch (Exception ex)
        {
            TempData["ErrorMessage"] = ex.Message;
        }

        return RedirectToAction(nameof(Details), new { id });
    }

    #endregion

    #region دانلود فایل

    /// <summary>
    /// دانلود فایل ضمیمه
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> DownloadAttachment(int id)
    {
        var userId = GetCurrentUserId();
        var result = await _ticketService.GetAttachmentForDownloadAsync(id, userId, isAdmin: true);

        if (result == null)
        {
            TempData["ErrorMessage"] = "فایل یافت نشد";
            return RedirectToAction(nameof(Index));
        }

        return File(result.Value.Content, result.Value.ContentType, result.Value.FileName);
    }

    #endregion
}
