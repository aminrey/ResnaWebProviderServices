using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ResnaWebServices.CommonLayer.Enums;
using ResnaWebServices.DataLayer.Services;
using System.Security.Claims;

namespace ResnaWebServices.Areas.CustomerArea.Controllers;

/// <summary>
/// کنترلر سفارشات مشتری
/// </summary>
[Area("CustomerArea")]
[Authorize]
public class OrdersController : Controller
{
    private readonly IOrderService _orderService;
    private readonly ICartService _cartService;
    private readonly DataLayer.Services.AuditLogService _auditLogService;

    public OrdersController(
        IOrderService orderService,
        ICartService cartService,
        DataLayer.Services.AuditLogService auditLogService)
    {
        _orderService = orderService;
        _cartService = cartService;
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
    /// لیست سفارشات کاربر
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var userId = GetCurrentUserId();
        var orders = await _orderService.GetUserOrdersAsync(userId);
        return View(orders);
    }

    /// <summary>
    /// جزئیات سفارش
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        var userId = GetCurrentUserId();

        // بررسی مالکیت سفارش
        if (!await _orderService.IsOrderOwnerAsync(id, userId))
        {
            TempData["ErrorMessage"] = "دسترسی غیرمجاز";
            return RedirectToAction(nameof(Index));
        }

        var order = await _orderService.GetOrderAsync(id);
        if (order == null)
        {
            TempData["ErrorMessage"] = "سفارش یافت نشد";
            return RedirectToAction(nameof(Index));
        }

        return View(order);
    }

    /// <summary>
    /// ایجاد سفارش از سبد خرید
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(string? customerNotes)
    {
        try
        {
            var userId = GetCurrentUserId();

            // بررسی سبد خرید
            var cart = await _cartService.GetCartAsync(userId);
            if (cart == null || cart.IsEmpty)
            {
                TempData["ErrorMessage"] = "سبد خرید خالی است";
                return RedirectToAction("Index", "Cart");
            }

            // ایجاد سفارش
            var order = await _orderService.CreateOrderFromCartAsync(userId, customerNotes);

            await _auditLogService.LogAsync(
                LogType.CreateOrder,
                $"ایجاد سفارش {order.OrderNumber}");

            TempData["SuccessMessage"] = $"سفارش {order.OrderNumber} با موفقیت ثبت شد";
            return RedirectToAction("Index", "Checkout", new { orderId = order.Id });
        }
        catch (Exception ex)
        {
            TempData["ErrorMessage"] = ex.Message;
            return RedirectToAction("Index", "Cart");
        }
    }

    /// <summary>
    /// لغو سفارش توسط کاربر
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Cancel(int id, string reason)
    {
        try
        {
            var userId = GetCurrentUserId();

            // بررسی مالکیت سفارش
            if (!await _orderService.IsOrderOwnerAsync(id, userId))
            {
                return Json(new { success = false, message = "دسترسی غیرمجاز" });
            }

            var order = await _orderService.CancelOrderAsync(id, reason);

            await _auditLogService.LogAsync(
                LogType.CancelOrder,
                $"لغو سفارش {order.OrderNumber} توسط کاربر");

            return Json(new { success = true, message = "سفارش با موفقیت لغو شد" });
        }
        catch (Exception ex)
        {
            return Json(new { success = false, message = ex.Message });
        }
    }

    /// <summary>
    /// پیگیری سفارش با شماره
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> Track(string orderNumber)
    {
        if (string.IsNullOrWhiteSpace(orderNumber))
        {
            return View();
        }

        var userId = GetCurrentUserId();
        var order = await _orderService.GetOrderByNumberAsync(orderNumber);

        if (order == null || order.UserId != userId)
        {
            ViewBag.ErrorMessage = "سفارش یافت نشد";
            return View();
        }

        return View(order);
    }
}
