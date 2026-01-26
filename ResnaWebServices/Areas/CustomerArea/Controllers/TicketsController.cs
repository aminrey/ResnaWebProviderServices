using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ResnaWebServices.DataLayer.Services;
using ResnaWebServices.DataLayer.ViewModels;
using System.Security.Claims;

namespace ResnaWebServices.Areas.CustomerArea.Controllers;

/// <summary>
/// کنترلر تیکت‌ها - پنل مشتری
/// </summary>
[Area("CustomerArea")]
[Authorize]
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
    /// لیست تیکت‌های من
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> Index(string? status = null)
    {
        var userId = GetCurrentUserId();
        var allTickets = await _ticketService.GetUserTicketsAsync(userId);

        // فیلتر بر اساس وضعیت
        var tickets = allTickets;
        if (!string.IsNullOrEmpty(status))
        {
            tickets = allTickets.Where(t => t.StatusName == status).ToList();
        }

        // آمار سریع
        ViewBag.TotalCount = allTickets.Count;
        ViewBag.OpenCount = allTickets.Count(t => t.StatusName != "بسته شده");
        ViewBag.ClosedCount = allTickets.Count(t => t.StatusName == "بسته شده");
        ViewBag.WaitingCount = allTickets.Count(t => t.StatusName == "منتظر پاسخ مشتری");

        ViewBag.CurrentStatus = status;

        return View(tickets);
    }

    /// <summary>
    /// مشاهده جزئیات تیکت
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        var userId = GetCurrentUserId();

        // بررسی مالکیت تیکت
        if (!await _ticketService.IsTicketOwnerAsync(id, userId))
        {
            TempData["ErrorMessage"] = "تیکت یافت نشد";
            return RedirectToAction(nameof(Index));
        }

        var ticket = await _ticketService.GetTicketAsync(id, includeInternalNotes: false);

        if (ticket == null)
        {
            TempData["ErrorMessage"] = "تیکت یافت نشد";
            return RedirectToAction(nameof(Index));
        }

        // تنظیمات برای آپلود فایل
        var settings = await _ticketService.GetSettingsAsync();
        ViewBag.Settings = settings;

        return View(ticket);
    }

    #endregion

    #region ایجاد تیکت

    /// <summary>
    /// صفحه ایجاد تیکت جدید
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> Create(int? orderId = null, int? serviceId = null, int? productItemId = null, string? subject = null)
    {
        // لود اطلاعات لازم
        ViewBag.Priorities = await _ticketService.GetPrioritiesAsync();
        ViewBag.Categories = await _ticketService.GetCategoriesAsync();
        ViewBag.Settings = await _ticketService.GetSettingsAsync();

        var model = new CreateTicketDto
        {
            OrderId = orderId,
            ServiceId = serviceId,
            ProductItemId = productItemId,
            Subject = subject ?? string.Empty
        };

        return View(model);
    }

    /// <summary>
    /// ثبت تیکت جدید
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateTicketDto model, List<IFormFile>? files)
    {
        if (!ModelState.IsValid)
        {
            ViewBag.Priorities = await _ticketService.GetPrioritiesAsync();
            ViewBag.Categories = await _ticketService.GetCategoriesAsync();
            ViewBag.Settings = await _ticketService.GetSettingsAsync();
            return View(model);
        }

        try
        {
            var userId = GetCurrentUserId();
            var ticket = await _ticketService.CreateTicketAsync(userId, model, GetClientIp());

            // آپلود فایل‌ها
            if (files != null && files.Any())
            {
                // پیدا کردن پیام اولیه
                var initialMessage = ticket.Messages.FirstOrDefault();
                if (initialMessage != null)
                {
                    foreach (var file in files)
                    {
                        try
                        {
                            await _ticketService.UploadAttachmentAsync(userId, initialMessage.Id, file);
                        }
                        catch (Exception ex)
                        {
                            TempData["WarningMessage"] = $"خطا در آپلود فایل {file.FileName}: {ex.Message}";
                        }
                    }
                }
            }

            TempData["SuccessMessage"] = $"تیکت شماره {ticket.TicketNumber} با موفقیت ثبت شد";
            return RedirectToAction(nameof(Details), new { id = ticket.Id });
        }
        catch (Exception ex)
        {
            ModelState.AddModelError("", ex.Message);
            ViewBag.Priorities = await _ticketService.GetPrioritiesAsync();
            ViewBag.Categories = await _ticketService.GetCategoriesAsync();
            ViewBag.Settings = await _ticketService.GetSettingsAsync();
            return View(model);
        }
    }

    #endregion

    #region پاسخ و پیام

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

            // بررسی مالکیت
            if (!await _ticketService.IsTicketOwnerAsync(model.TicketId, userId))
            {
                TempData["ErrorMessage"] = "دسترسی غیرمجاز";
                return RedirectToAction(nameof(Index));
            }

            // مشتری نمی‌تواند یادداشت داخلی ارسال کند
            model.IsInternalNote = false;

            var message = await _ticketService.AddMessageAsync(userId, model, isStaffReply: false, GetClientIp());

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

            TempData["SuccessMessage"] = "پاسخ شما با موفقیت ثبت شد";
        }
        catch (Exception ex)
        {
            TempData["ErrorMessage"] = ex.Message;
        }

        return RedirectToAction(nameof(Details), new { id = model.TicketId });
    }

    #endregion

    #region عملیات

    /// <summary>
    /// بستن تیکت توسط مشتری
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Close(int id)
    {
        try
        {
            var userId = GetCurrentUserId();

            // بررسی مالکیت
            if (!await _ticketService.IsTicketOwnerAsync(id, userId))
            {
                TempData["ErrorMessage"] = "دسترسی غیرمجاز";
                return RedirectToAction(nameof(Index));
            }

            await _ticketService.CloseTicketAsync(userId, id);
            TempData["SuccessMessage"] = "تیکت با موفقیت بسته شد";
        }
        catch (Exception ex)
        {
            TempData["ErrorMessage"] = ex.Message;
        }

        return RedirectToAction(nameof(Details), new { id });
    }

    /// <summary>
    /// بازگشایی تیکت بسته شده
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Reopen(int id, string? reason)
    {
        try
        {
            var userId = GetCurrentUserId();

            // بررسی مالکیت
            if (!await _ticketService.IsTicketOwnerAsync(id, userId))
            {
                TempData["ErrorMessage"] = "دسترسی غیرمجاز";
                return RedirectToAction(nameof(Index));
            }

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

    #region دانلود فایل

    /// <summary>
    /// دانلود فایل ضمیمه
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> DownloadAttachment(int id)
    {
        var userId = GetCurrentUserId();
        var result = await _ticketService.GetAttachmentForDownloadAsync(id, userId, isAdmin: false);

        if (result == null)
        {
            TempData["ErrorMessage"] = "فایل یافت نشد";
            return RedirectToAction(nameof(Index));
        }

        return File(result.Value.Content, result.Value.ContentType, result.Value.FileName);
    }

    #endregion
}
