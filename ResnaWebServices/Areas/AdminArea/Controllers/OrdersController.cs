using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ResnaWebServices.CommonLayer.Enums;
using ResnaWebServices.CommonLayer.PublicClasses;
using ResnaWebServices.DataLayer.Entities;
using ResnaWebServices.DataLayer.Interfaces;
using ResnaWebServices.DataLayer.Services;
using ResnaWebServices.DataLayer.ViewModels;
using System.Security.Claims;

namespace ResnaWebServices.Areas.AdminArea.Controllers;

/// <summary>
/// کنترلر مدیریت سفارشات - پنل ادمین
/// </summary>
[Area("AdminArea")]
[Authorize(Policy = "AdminOnly")]
public class OrdersController : Controller
{
    private readonly IOrderService _orderService;
    private readonly IPaymentService _paymentService;
    private readonly IUnitOfWork _unitOfWork;
    private readonly DataLayer.Services.AuditLogService _auditLogService;

    public OrdersController(
        IOrderService orderService,
        IPaymentService paymentService,
        IUnitOfWork unitOfWork,
        DataLayer.Services.AuditLogService auditLogService)
    {
        _orderService = orderService;
        _paymentService = paymentService;
        _unitOfWork = unitOfWork;
        _auditLogService = auditLogService;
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
    /// لیست همه سفارشات
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> Index(string? status = null)
    {
        List<OrderListViewModel> orders;

        if (!string.IsNullOrEmpty(status))
        {
            orders = await _orderService.GetOrdersByStatusAsync(status);
            ViewBag.CurrentStatus = status;
        }
        else
        {
            orders = await _orderService.GetAllOrdersAsync();
        }

        // دریافت وضعیت‌ها برای فیلتر
        var statuses = await _unitOfWork.OrderStatuses.GetAllActiveAsync();
        ViewBag.Statuses = statuses;

        return View(orders);
    }

    /// <summary>
    /// جزئیات سفارش
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        var order = await _orderService.GetOrderAsync(id);
        if (order == null)
        {
            TempData["ErrorMessage"] = "سفارش یافت نشد";
            return RedirectToAction(nameof(Index));
        }

        // دریافت سرویس‌های مرتبط با این سفارش
        var services = await _unitOfWork.Services.GetByOrderIdAsync(id);
        ViewBag.Services = services.Select(s => new ResnaWebServices.DataLayer.ViewModels.ServiceListViewModel
        {
            Id = s.Id,
            ServiceNumber = s.ServiceNumber,
            Domain = s.Domain,
            StatusName = s.Status?.Name ?? "",
            StatusKey = s.Status?.Key ?? "",
            StatusColor = s.Status?.ColorClass ?? "secondary",
            StatusIcon = s.Status?.IconClass ?? "fa-circle",
            ExpiryDate = s.ExpiryDate,
            ExpiryDatePersian = s.ExpiryDate?.ToPersianDate()
        }).ToList();

        return View(order);
    }

    /// <summary>
    /// سفارشات در انتظار تأیید
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> Pending()
    {
        var orders = await _orderService.GetOrdersByStatusAsync(OrderStatusKeys.Paid);
        return View("Index", orders);
    }

    /// <summary>
    /// تأیید سفارش
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Confirm(int id, string? adminNotes)
    {
        try
        {
            var adminUserId = GetCurrentUserId();
            var order = await _orderService.ConfirmOrderAsync(id, adminUserId, adminNotes);

            await _auditLogService.LogAsync(
                LogType.ConfirmOrder,
                $"تأیید سفارش {order.OrderNumber}",
                "WebOrder",
                id);

            TempData["SuccessMessage"] = $"سفارش {order.OrderNumber} با موفقیت تأیید شد";
            return RedirectToAction(nameof(Details), new { id });
        }
        catch (Exception ex)
        {
            TempData["ErrorMessage"] = ex.Message;
            return RedirectToAction(nameof(Details), new { id });
        }
    }

    /// <summary>
    /// نمایش مودال تأیید سفارش
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> ConfirmModal(int id)
    {
        var order = await _orderService.GetOrderAsync(id);
        if (order == null)
        {
            return NotFound();
        }
        return PartialView("_ConfirmModal", order);
    }

    /// <summary>
    /// فعال‌سازی سرویس
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Activate(int id, DateTime? serviceStartDate)
    {
        try
        {
            var adminUserId = GetCurrentUserId();
            
            // استفاده از متد جدید با بررسی مراحل کارتابل
            var result = await _orderService.ActivateOrderWithCheckAsync(id, adminUserId, serviceStartDate);

            if (!result.Success)
            {
                TempData["ErrorMessage"] = result.Message;
                return RedirectToAction(nameof(Details), new { id });
            }

            // ثبت لاگ فعال‌سازی
            await _auditLogService.LogAsync(
                LogType.Update,
                $"فعال‌سازی سرویس سفارش {result.OrderNumber} - {result.ServicesCreated} سرویس ایجاد شد" +
                (result.HasWarning ? $" (اخطار: {result.WarningMessage})" : ""),
                "WebOrder",
                id,
                null,
                new { 
                    ServicesCreated = result.ServicesCreated, 
                    ServiceNumbers = result.ServiceNumbers,
                    HasWarning = result.HasWarning,
                    WarningMessage = result.WarningMessage
                });

            // نمایش پیام موفقیت و اخطار در صورت وجود
            if (result.HasWarning)
            {
                TempData["WarningMessage"] = $"سرویس با موفقیت فعال شد، اما توجه: {result.WarningMessage}";
            }
            else
            {
                TempData["SuccessMessage"] = $"سرویس سفارش {result.OrderNumber} با موفقیت فعال شد ({result.ServicesCreated} سرویس ایجاد شد)";
            }

            return RedirectToAction(nameof(Details), new { id });
        }
        catch (Exception ex)
        {
            // ثبت لاگ خطا
            await _auditLogService.LogAsync(
                LogType.Error,
                $"خطا در فعال‌سازی سفارش #{id}: {ex.Message}",
                "WebOrder",
                id,
                logLevel: CommonLayer.Enums.LogLevel.Error,
                errorDetails: ex.StackTrace);

            TempData["ErrorMessage"] = ex.Message;
            return RedirectToAction(nameof(Details), new { id });
        }
    }

    /// <summary>
    /// نمایش مودال فعال‌سازی سرویس
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> ActivateModal(int id)
    {
        var order = await _orderService.GetOrderAsync(id);
        if (order == null)
        {
            return NotFound();
        }

        // بررسی مراحل کارتابل
        var approvalCheck = await _orderService.CheckPendingApprovalsAsync(id);
        ViewBag.ApprovalCheck = approvalCheck;

        return PartialView("_ActivateModal", order);
    }

    /// <summary>
    /// لغو سفارش
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Cancel(int id, string reason)
    {
        try
        {
            var order = await _orderService.CancelOrderAsync(id, reason);

            await _auditLogService.LogAsync(
                LogType.CancelOrder,
                $"لغو سفارش {order.OrderNumber} - دلیل: {reason}",
                "WebOrder",
                id);

            TempData["SuccessMessage"] = $"سفارش {order.OrderNumber} لغو شد";
            return RedirectToAction(nameof(Details), new { id });
        }
        catch (Exception ex)
        {
            TempData["ErrorMessage"] = ex.Message;
            return RedirectToAction(nameof(Details), new { id });
        }
    }

    /// <summary>
    /// نمایش مودال لغو سفارش
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> CancelModal(int id)
    {
        var order = await _orderService.GetOrderAsync(id);
        if (order == null)
        {
            return NotFound();
        }
        return PartialView("_CancelModal", order);
    }

    /// <summary>
    /// نمایش مودال غیرفعال‌سازی سفارش
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> DeactivateModal(int id)
    {
        var order = await _orderService.GetOrderAsync(id);
        if (order == null)
        {
            return NotFound();
        }
        return PartialView("_DeactivateModal", order);
    }

    /// <summary>
    /// غیرفعال‌سازی سفارش
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Deactivate(int id, string reason)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(reason))
            {
                TempData["ErrorMessage"] = "لطفاً دلیل غیرفعال‌سازی را وارد کنید";
                return RedirectToAction(nameof(Details), new { id });
            }

            var adminUserId = GetCurrentUserId();
            var result = await _orderService.DeactivateOrderAsync(id, adminUserId, reason);

            if (!result.Success)
            {
                TempData["ErrorMessage"] = result.Message;
                return RedirectToAction(nameof(Details), new { id });
            }

            // ثبت لاگ غیرفعال‌سازی
            await _auditLogService.LogAsync(
                LogType.Update,
                $"غیرفعال‌سازی سفارش {result.OrderNumber} - دلیل: {reason}",
                "WebOrder",
                id,
                new { Status = "Active" },
                new { 
                    Status = "Suspended", 
                    Reason = reason,
                    SuspendedServices = result.SuspendedServicesCount 
                });

            TempData["SuccessMessage"] = $"سفارش {result.OrderNumber} غیرفعال شد ({result.SuspendedServicesCount} سرویس تعلیق شد)";
            return RedirectToAction(nameof(Details), new { id });
        }
        catch (Exception ex)
        {
            // ثبت لاگ خطا
            await _auditLogService.LogAsync(
                LogType.Error,
                $"خطا در غیرفعال‌سازی سفارش #{id}: {ex.Message}",
                "WebOrder",
                id,
                logLevel: CommonLayer.Enums.LogLevel.Error,
                errorDetails: ex.StackTrace);

            TempData["ErrorMessage"] = ex.Message;
            return RedirectToAction(nameof(Details), new { id });
        }
    }

    /// <summary>
    /// نمایش مودال فعال‌سازی مجدد
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> ReactivateModal(int id)
    {
        var order = await _orderService.GetOrderAsync(id);
        if (order == null)
        {
            return NotFound();
        }
        return PartialView("_ReactivateModal", order);
    }

    /// <summary>
    /// فعال‌سازی مجدد سفارش تعلیق شده
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Reactivate(int id, string? notes)
    {
        try
        {
            var adminUserId = GetCurrentUserId();
            var result = await _orderService.ReactivateOrderAsync(id, adminUserId, notes);

            if (!result.Success)
            {
                TempData["ErrorMessage"] = result.Message;
                return RedirectToAction(nameof(Details), new { id });
            }

            // ثبت لاگ فعال‌سازی مجدد
            await _auditLogService.LogAsync(
                LogType.Update,
                $"فعال‌سازی مجدد سفارش {result.OrderNumber}" + (!string.IsNullOrEmpty(notes) ? $" - توضیحات: {notes}" : ""),
                "WebOrder",
                id,
                new { Status = "Suspended" },
                new { 
                    Status = "Active", 
                    Notes = notes,
                    ReactivatedServices = result.ReactivatedServicesCount 
                });

            TempData["SuccessMessage"] = $"سفارش {result.OrderNumber} فعال شد ({result.ReactivatedServicesCount} سرویس فعال شد)";
            return RedirectToAction(nameof(Details), new { id });
        }
        catch (Exception ex)
        {
            // ثبت لاگ خطا
            await _auditLogService.LogAsync(
                LogType.Error,
                $"خطا در فعال‌سازی مجدد سفارش #{id}: {ex.Message}",
                "WebOrder",
                id,
                logLevel: CommonLayer.Enums.LogLevel.Error,
                errorDetails: ex.StackTrace);

            TempData["ErrorMessage"] = ex.Message;
            return RedirectToAction(nameof(Details), new { id });
        }
    }

    /// <summary>
    /// به‌روزرسانی یادداشت ادمین
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateAdminNotes(int id, string adminNotes)
    {
        try
        {
            var order = await _unitOfWork.Orders.GetByIdAsync(id);
            if (order == null)
            {
                return Json(new { success = false, message = "سفارش یافت نشد" });
            }

            order.AdminNotes = adminNotes;
            order.ModifiedDate = DateTime.Now;
            _unitOfWork.Orders.Update(order);
            await _unitOfWork.SaveChangesAsync();

            return Json(new { success = true, message = "یادداشت ذخیره شد" });
        }
        catch (Exception ex)
        {
            return Json(new { success = false, message = ex.Message });
        }
    }

    /// <summary>
    /// گزارش سفارشات
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> Report(DateTime? fromDate, DateTime? toDate, string? status)
    {
        var orders = await _orderService.GetAllOrdersAsync();

        // فیلتر تاریخ
        if (fromDate.HasValue)
        {
            orders = orders.Where(o => o.CreatedDate >= fromDate.Value).ToList();
        }
        if (toDate.HasValue)
        {
            orders = orders.Where(o => o.CreatedDate <= toDate.Value.AddDays(1)).ToList();
        }

        // فیلتر وضعیت
        if (!string.IsNullOrEmpty(status))
        {
            // TODO: نیاز به بهبود
        }

        // محاسبه آمار
        ViewBag.TotalOrders = orders.Count;
        ViewBag.TotalAmount = orders.Sum(o => o.Total);
        ViewBag.FromDate = fromDate;
        ViewBag.ToDate = toDate;

        return View(orders);
    }
}
