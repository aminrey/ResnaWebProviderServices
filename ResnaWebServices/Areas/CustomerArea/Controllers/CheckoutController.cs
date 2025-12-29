using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ResnaWebServices.CommonLayer.Enums;
using ResnaWebServices.DataLayer.Services;
using ResnaWebServices.DataLayer.ViewModels;
using System.Security.Claims;

namespace ResnaWebServices.Areas.CustomerArea.Controllers;

/// <summary>
/// کنترلر صفحه پرداخت مشتری
/// </summary>
[Area("CustomerArea")]
[Authorize]
public class CheckoutController : Controller
{
    private readonly IOrderService _orderService;
    private readonly IPaymentService _paymentService;
    private readonly DataLayer.Services.AuditLogService _auditLogService;

    public CheckoutController(
        IOrderService orderService,
        IPaymentService paymentService,
        DataLayer.Services.AuditLogService auditLogService)
    {
        _orderService = orderService;
        _paymentService = paymentService;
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
    /// صفحه پرداخت
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> Index(int orderId)
    {
        var userId = GetCurrentUserId();

        // بررسی مالکیت سفارش
        if (!await _orderService.IsOrderOwnerAsync(orderId, userId))
        {
            TempData["ErrorMessage"] = "دسترسی غیرمجاز";
            return RedirectToAction("Index", "Orders");
        }

        var order = await _orderService.GetOrderAsync(orderId);
        if (order == null)
        {
            TempData["ErrorMessage"] = "سفارش یافت نشد";
            return RedirectToAction("Index", "Orders");
        }

        // بررسی وضعیت سفارش - فقط سفارشات در انتظار پرداخت
        if (order.StatusName != "Pending")
        {
            TempData["ErrorMessage"] = "این سفارش قابل پرداخت نیست";
            return RedirectToAction("Details", "Orders", new { id = orderId });
        }

        // دریافت درگاه‌های پرداخت فعال
        var gateways = await _paymentService.GetActiveGatewaysAsync();

        ViewBag.PaymentGateways = gateways;
        return View(order);
    }

    /// <summary>
    /// شروع پرداخت
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Pay(int orderId, int gatewayId)
    {
        try
        {
            var userId = GetCurrentUserId();

            // بررسی مالکیت سفارش
            if (!await _orderService.IsOrderOwnerAsync(orderId, userId))
            {
                TempData["ErrorMessage"] = "دسترسی غیرمجاز";
                return RedirectToAction("Index", "Orders");
            }

            // ساخت Callback URL
            var callbackUrl = Url.Action("Callback", "Checkout", 
                new { area = "CustomerArea" }, 
                Request.Scheme)!;

            // ایجاد درخواست پرداخت
            var result = await _paymentService.CreatePaymentRequestAsync(
                orderId,
                gatewayId,
                callbackUrl,
                HttpContext.Connection.RemoteIpAddress?.ToString(),
                Request.Headers.UserAgent);

            if (result.Success && !string.IsNullOrEmpty(result.RedirectUrl))
            {
                await _auditLogService.LogAsync(
                    LogType.PaymentRequest,
                    $"درخواست پرداخت برای سفارش - کد پیگیری: {result.TrackingCode}");

                return Redirect(result.RedirectUrl);
            }

            TempData["ErrorMessage"] = result.Message ?? "خطا در اتصال به درگاه پرداخت";
            return RedirectToAction(nameof(Index), new { orderId });
        }
        catch (Exception ex)
        {
            TempData["ErrorMessage"] = ex.Message;
            return RedirectToAction(nameof(Index), new { orderId });
        }
    }

    /// <summary>
    /// برگشت از درگاه پرداخت
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> Callback(string trackingCode, string? Authority, string? Status)
    {
        try
        {
            // بررسی لغو توسط کاربر
            if (Status?.ToLower() == "nok" || Status?.ToLower() == "cancel")
            {
                await _paymentService.MarkPaymentAsCancelledAsync(trackingCode);

                await _auditLogService.LogAsync(
                    LogType.PaymentFailed,
                    $"لغو پرداخت توسط کاربر - کد پیگیری: {trackingCode}");

                TempData["ErrorMessage"] = "پرداخت توسط شما لغو شد";
                return RedirectToAction("Index", "Orders");
            }

            // تأیید پرداخت
            var result = await _paymentService.VerifyPaymentAsync(trackingCode, Authority);

            if (result.Success)
            {
                await _auditLogService.LogAsync(
                    LogType.PaymentSuccess,
                    $"پرداخت موفق - کد پیگیری: {trackingCode} - شماره مرجع: {result.ReferenceId}");

                TempData["SuccessMessage"] = $"پرداخت با موفقیت انجام شد. شماره مرجع: {result.ReferenceId}";
                return RedirectToAction(nameof(Result), new { trackingCode, success = true });
            }
            else
            {
                await _auditLogService.LogAsync(
                    LogType.PaymentFailed,
                    $"پرداخت ناموفق - کد پیگیری: {trackingCode} - خطا: {result.Message}");

                TempData["ErrorMessage"] = result.Message ?? "پرداخت ناموفق بود";
                return RedirectToAction(nameof(Result), new { trackingCode, success = false });
            }
        }
        catch (Exception ex)
        {
            await _auditLogService.LogAsync(
                LogType.Error,
                $"خطا در پردازش پرداخت - کد پیگیری: {trackingCode} - خطا: {ex.Message}");

            TempData["ErrorMessage"] = "خطا در پردازش پرداخت";
            return RedirectToAction("Index", "Orders");
        }
    }

    /// <summary>
    /// صفحه نتیجه پرداخت
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> Result(string trackingCode, bool success)
    {
        var payment = await _paymentService.GetPaymentByTrackingCodeAsync(trackingCode);
        if (payment == null)
        {
            TempData["ErrorMessage"] = "اطلاعات پرداخت یافت نشد";
            return RedirectToAction("Index", "Orders");
        }

        // بررسی مالکیت
        var userId = GetCurrentUserId();
        var order = await _orderService.GetOrderAsync(payment.OrderId);
        if (order == null || order.UserId != userId)
        {
            TempData["ErrorMessage"] = "دسترسی غیرمجاز";
            return RedirectToAction("Index", "Orders");
        }

        ViewBag.Success = success;
        ViewBag.Order = order;
        return View(payment);
    }

    /// <summary>
    /// Callback برای درگاه تست
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> TestCallback(string Authority, string Status)
    {
        // پیدا کردن پرداخت با Authority
        var payment = await _paymentService.GetPaymentByAuthorityAsync(Authority);
        if (payment == null)
        {
            TempData["ErrorMessage"] = "اطلاعات پرداخت یافت نشد";
            return RedirectToAction("Index", "Orders");
        }

        // ریدایرکت به Callback اصلی
        return RedirectToAction(nameof(Callback), new 
        { 
            trackingCode = payment.TrackingCode, 
            Authority = Authority, 
            Status = Status 
        });
    }

    /// <summary>
    /// صفحه درگاه تست
    /// </summary>
    [HttpGet]
    [AllowAnonymous]
    public IActionResult TestGateway(string authority, decimal amount, string description, string callbackUrl)
    {
        ViewBag.Authority = authority;
        ViewBag.Amount = amount;
        ViewBag.Description = description;
        ViewBag.CallbackUrl = callbackUrl;
        return View();
    }
}
