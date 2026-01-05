using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ResnaWebServices.CommonLayer.Enums;
using ResnaWebServices.DataLayer.Services;
using ResnaWebServices.DataLayer.ViewModels;
using System.Security.Claims;

namespace ResnaWebServices.Areas.CustomerArea.Controllers;

/// <summary>
/// کنترلر سبد خرید مشتری
/// </summary>
[Area("CustomerArea")]
[Authorize]
public class CartController : Controller
{
    private readonly ICartService _cartService;
    private readonly DataLayer.Services.AuditLogService _auditLogService;

    public CartController(ICartService cartService, DataLayer.Services.AuditLogService auditLogService)
    {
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
    /// نمایش سبد خرید
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var userId = GetCurrentUserId();
        var cart = await _cartService.GetCartAsync(userId);

        return View(cart ?? new CartViewModel());
    }

    /// <summary>
    /// افزودن به سبد خرید (JSON)
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddToCart([FromBody] AddToCartDto dto)
    {
        try
        {
            var userId = GetCurrentUserId();
            var cart = await _cartService.AddToCartAsync(userId, dto);

            await _auditLogService.LogAsync(
                LogType.AddToCart,
                $"افزودن محصول {dto.ProductItemId} به سبد خرید");

            return Json(new { success = true, message = "محصول به سبد خرید اضافه شد", itemCount = cart.ItemCount });
        }
        catch (Exception ex)
        {
            return Json(new { success = false, message = ex.Message });
        }
    }

    /// <summary>
    /// افزودن به سبد خرید (Form Data)
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddToCartForm(int productItemId, int quantity = 1, int durationMonths = 1)
    {
        try
        {
            var userId = GetCurrentUserId();
            var dto = new AddToCartDto
            {
                ProductItemId = productItemId,
                Quantity = quantity,
                DurationMonths = durationMonths
            };
            var cart = await _cartService.AddToCartAsync(userId, dto);

            await _auditLogService.LogAsync(
                LogType.AddToCart,
                $"افزودن محصول {productItemId} به سبد خرید");

            return Json(new { success = true, message = "محصول به سبد خرید اضافه شد", itemCount = cart.ItemCount });
        }
        catch (Exception ex)
        {
            return Json(new { success = false, message = ex.Message });
        }
    }

    /// <summary>
    /// دریافت تعداد آیتم‌های سبد
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetCartCount()
    {
        try
        {
            var userId = GetCurrentUserId();
            var cart = await _cartService.GetCartAsync(userId);
            return Json(new { count = cart?.ItemCount ?? 0 });
        }
        catch
        {
            return Json(new { count = 0 });
        }
    }

    /// <summary>
    /// به‌روزرسانی آیتم سبد خرید
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateItem([FromBody] UpdateCartItemDto dto)
    {
        try
        {
            var userId = GetCurrentUserId();
            var cart = await _cartService.UpdateCartItemAsync(userId, dto);

            return Json(new { success = true, cart });
        }
        catch (Exception ex)
        {
            return Json(new { success = false, message = ex.Message });
        }
    }

    /// <summary>
    /// حذف آیتم از سبد خرید
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RemoveItem(int cartItemId)
    {
        try
        {
            var userId = GetCurrentUserId();
            var cart = await _cartService.RemoveFromCartAsync(userId, cartItemId);

            await _auditLogService.LogAsync(
                LogType.RemoveFromCart,
                $"حذف آیتم {cartItemId} از سبد خرید");

            return Json(new { success = true, cart });
        }
        catch (Exception ex)
        {
            return Json(new { success = false, message = ex.Message });
        }
    }

    /// <summary>
    /// خالی کردن سبد خرید
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Clear()
    {
        try
        {
            var userId = GetCurrentUserId();
            await _cartService.ClearCartAsync(userId);

            await _auditLogService.LogAsync(
                LogType.RemoveFromCart,
                "خالی کردن سبد خرید");

            return Json(new { success = true, message = "سبد خرید خالی شد" });
        }
        catch (Exception ex)
        {
            return Json(new { success = false, message = ex.Message });
        }
    }

    /// <summary>
    /// اعمال کد تخفیف
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ApplyDiscountCode([FromBody] ApplyDiscountCodeDto dto)
    {
        try
        {
            var userId = GetCurrentUserId();
            var (success, message, cart) = await _cartService.ApplyDiscountCodeAsync(userId, dto.DiscountCode);

            if (success)
            {
                await _auditLogService.LogAsync(
                    LogType.Update,
                    $"اعمال کد تخفیف {dto.DiscountCode}");
            }

            return Json(new { success, message, cart });
        }
        catch (Exception ex)
        {
            return Json(new { success = false, message = ex.Message });
        }
    }

    /// <summary>
    /// حذف کد تخفیف
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RemoveDiscountCode()
    {
        try
        {
            var userId = GetCurrentUserId();
            var cart = await _cartService.RemoveDiscountCodeAsync(userId);

            return Json(new { success = true, message = "کد تخفیف حذف شد", cart });
        }
        catch (Exception ex)
        {
            return Json(new { success = false, message = ex.Message });
        }
    }

    /// <summary>
    /// دریافت تعداد آیتم‌های سبد خرید (برای هدر)
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetItemCount()
    {
        var userId = GetCurrentUserId();
        var count = await _cartService.GetCartItemCountAsync(userId);
        return Json(new { count });
    }

    /// <summary>
    /// دریافت خلاصه سبد خرید (برای dropdown)
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetCartSummary()
    {
        var userId = GetCurrentUserId();
        var cart = await _cartService.GetCartAsync(userId);

        if (cart == null)
            return Json(new { isEmpty = true });

        return Json(new
        {
            isEmpty = cart.IsEmpty,
            itemCount = cart.ItemCount,
            total = cart.TotalDisplay,
            items = cart.Items.Take(3).Select(i => new
            {
                title = i.ProductTitle,
                duration = i.DurationDisplay,
                price = i.TotalDisplay
            })
        });
    }
}
