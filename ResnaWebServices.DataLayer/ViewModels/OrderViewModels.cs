using ResnaWebServices.CommonLayer.PublicClasses;

namespace ResnaWebServices.DataLayer.ViewModels;

#region سبد خرید

/// <summary>
/// ویومدل سبد خرید
/// </summary>
public class CartViewModel
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public string? UserFullName { get; set; }

    /// <summary>
    /// کد تخفیف اعمال شده
    /// </summary>
    public string? DiscountCode { get; set; }

    /// <summary>
    /// مبلغ تخفیف کد تخفیف
    /// </summary>
    public decimal DiscountAmount { get; set; }

    /// <summary>
    /// جمع کل قبل از تخفیف
    /// </summary>
    public decimal SubTotal { get; set; }

    /// <summary>
    /// جمع کل تخفیف‌های پلکانی
    /// </summary>
    public decimal TierDiscountTotal { get; set; }

    /// <summary>
    /// جمع کل نهایی
    /// </summary>
    public decimal Total { get; set; }

    /// <summary>
    /// تعداد آیتم‌ها
    /// </summary>
    public int ItemCount { get; set; }

    /// <summary>
    /// آیتم‌های سبد
    /// </summary>
    public List<CartItemViewModel> Items { get; set; } = new();

    /// <summary>
    /// جمع کل قبل از تخفیف - نمایشی
    /// </summary>
    public string SubTotalDisplay => $"{SubTotal:N0} تومان";

    /// <summary>
    /// تخفیف پلکانی - نمایشی
    /// </summary>
    public string TierDiscountDisplay => $"{TierDiscountTotal:N0} تومان";

    /// <summary>
    /// تخفیف کد - نمایشی
    /// </summary>
    public string DiscountAmountDisplay => $"{DiscountAmount:N0} تومان";

    /// <summary>
    /// جمع کل نهایی - نمایشی
    /// </summary>
    public string TotalDisplay => $"{Total:N0} تومان";

    /// <summary>
    /// آیا سبد خالی است
    /// </summary>
    public bool IsEmpty => ItemCount == 0;
}

/// <summary>
/// ویومدل آیتم سبد خرید
/// </summary>
public class CartItemViewModel
{
    public int Id { get; set; }
    public int ProductItemId { get; set; }
    public string? ProductTitle { get; set; } // عنوان آیتم محصول
    public string? BaseProductTitle { get; set; } // نام محصول پایه
    public string? ProductTitleEn { get; set; }
    public string? ProductSlug { get; set; }
    public string? ProductImage { get; set; }
    public string? ProductSKU { get; set; }
    public int Quantity { get; set; }
    public int DurationMonths { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal SubTotal { get; set; }
    public decimal TierDiscountPercent { get; set; }
    public decimal TierDiscountAmount { get; set; }
    public decimal Total { get; set; }

    /// <summary>
    /// قیمت واحد - نمایشی
    /// </summary>
    public string UnitPriceDisplay => $"{UnitPrice:N0} تومان";

    /// <summary>
    /// جمع قبل تخفیف - نمایشی
    /// </summary>
    public string SubTotalDisplay => $"{SubTotal:N0} تومان";

    /// <summary>
    /// تخفیف - نمایشی
    /// </summary>
    public string TierDiscountDisplay => TierDiscountPercent > 0 
        ? $"{TierDiscountPercent}% ({TierDiscountAmount:N0} تومان)" 
        : "-";

    /// <summary>
    /// جمع نهایی - نمایشی
    /// </summary>
    public string TotalDisplay => $"{Total:N0} تومان";

    /// <summary>
    /// مدت زمان - نمایشی
    /// </summary>
    public string DurationDisplay => DurationMonths == 1 
        ? "ماهانه" 
        : $"{DurationMonths} ماهه";
}

/// <summary>
/// DTO افزودن به سبد خرید
/// </summary>
public class AddToCartDto
{
    public int ProductItemId { get; set; }
    public int Quantity { get; set; } = 1;
    public int DurationMonths { get; set; } = 1;
}

/// <summary>
/// DTO به‌روزرسانی آیتم سبد (فقط تعداد قابل تغییر است)
/// </summary>
public class UpdateCartItemDto
{
    public int CartItemId { get; set; }
    public int? Quantity { get; set; }
}

/// <summary>
/// DTO اعمال کد تخفیف
/// </summary>
public class ApplyDiscountCodeDto
{
    public required string DiscountCode { get; set; }
}

#endregion

#region سفارش

/// <summary>
/// ویومدل سفارش
/// </summary>
public class OrderViewModel
{
    public int Id { get; set; }
    public string OrderNumber { get; set; } = "";
    public int UserId { get; set; }
    public string? UserFullName { get; set; }
    public string? UserEmail { get; set; }
    public string? UserPhone { get; set; }

    public int StatusId { get; set; }
    public string? StatusName { get; set; }
    public string? StatusDisplayName { get; set; }
    public string? StatusColorClass { get; set; }
    public string? StatusIconClass { get; set; }

    public string? DiscountCode { get; set; }
    public decimal DiscountAmount { get; set; }
    public decimal SubTotal { get; set; }
    public decimal TierDiscountTotal { get; set; }
    public decimal Total { get; set; }
    public decimal PaidAmount { get; set; }
    public string Currency { get; set; } = "تومان";

    public DateTime CreatedDate { get; set; }
    public DateTime? PaidDate { get; set; }
    public DateTime? ConfirmedDate { get; set; }
    public string? ConfirmedByUserName { get; set; }
    public DateTime? ActivatedDate { get; set; }
    public DateTime? ExpiryDate { get; set; }
    public DateTime? CancelledDate { get; set; }
    public string? CancellationReason { get; set; }

    public string? CustomerIp { get; set; }
    public string? CustomerNotes { get; set; }
    public string? AdminNotes { get; set; }

    public List<OrderItemViewModel> Items { get; set; } = new();
    public List<PaymentViewModel> Payments { get; set; } = new();

    /// <summary>
    /// تاریخ ایجاد - فارسی
    /// </summary>
    public string CreatedDatePersian => CreatedDate.ToPersianDate();

    /// <summary>
    /// تاریخ پرداخت - فارسی
    /// </summary>
    public string? PaidDatePersian => PaidDate?.ToPersianDate();

    /// <summary>
    /// تاریخ تأیید - فارسی
    /// </summary>
    public string? ConfirmedDatePersian => ConfirmedDate?.ToPersianDate();

    /// <summary>
    /// تاریخ فعال‌سازی - فارسی
    /// </summary>
    public string? ActivatedDatePersian => ActivatedDate?.ToPersianDate();

    /// <summary>
    /// تاریخ انقضا - فارسی
    /// </summary>
    public string? ExpiryDatePersian => ExpiryDate?.ToPersianDate();

    /// <summary>
    /// جمع کل - نمایشی
    /// </summary>
    public string TotalDisplay => $"{Total:N0} {Currency}";

    /// <summary>
    /// مبلغ پرداختی - نمایشی
    /// </summary>
    public string PaidAmountDisplay => $"{PaidAmount:N0} {Currency}";

    /// <summary>
    /// مانده - نمایشی
    /// </summary>
    public string RemainingDisplay => $"{(Total - PaidAmount):N0} {Currency}";

    /// <summary>
    /// آیا پرداخت کامل شده
    /// </summary>
    public bool IsFullyPaid => PaidAmount >= Total;
}

/// <summary>
/// ویومدل آیتم سفارش
/// </summary>
public class OrderItemViewModel
{
    public int Id { get; set; }
    public int ProductItemId { get; set; }
    public string ProductTitle { get; set; } = "";
    public string? ProductTitleEn { get; set; }
    public string? ProductSKU { get; set; }
    public int Quantity { get; set; }
    public int DurationMonths { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal SubTotal { get; set; }
    public decimal TierDiscountPercent { get; set; }
    public decimal TierDiscountAmount { get; set; }
    public decimal Total { get; set; }
    public DateTime? ServiceStartDate { get; set; }
    public DateTime? ServiceEndDate { get; set; }

    /// <summary>
    /// قیمت واحد - نمایشی
    /// </summary>
    public string UnitPriceDisplay => $"{UnitPrice:N0} تومان";

    /// <summary>
    /// جمع نهایی - نمایشی
    /// </summary>
    public string TotalDisplay => $"{Total:N0} تومان";

    /// <summary>
    /// مدت زمان - نمایشی
    /// </summary>
    public string DurationDisplay => DurationMonths == 1 
        ? "ماهانه" 
        : $"{DurationMonths} ماهه";

    /// <summary>
    /// تاریخ شروع - فارسی
    /// </summary>
    public string? ServiceStartDatePersian => ServiceStartDate?.ToPersianDate();

    /// <summary>
    /// تاریخ پایان - فارسی
    /// </summary>
    public string? ServiceEndDatePersian => ServiceEndDate?.ToPersianDate();
}

/// <summary>
/// ویومدل لیست سفارشات
/// </summary>
public class OrderListViewModel
{
    public int Id { get; set; }
    public string OrderNumber { get; set; } = "";
    public string? UserFullName { get; set; }
    public string? StatusDisplayName { get; set; }
    public string? StatusColorClass { get; set; }
    public decimal Total { get; set; }
    public int ItemCount { get; set; }
    public DateTime CreatedDate { get; set; }

    public string TotalDisplay => $"{Total:N0} تومان";
    public string CreatedDatePersian => CreatedDate.ToPersianDate();
}

#endregion

#region پرداخت

/// <summary>
/// ویومدل پرداخت
/// </summary>
public class PaymentViewModel
{
    public int Id { get; set; }
    public string TrackingCode { get; set; } = "";
    public int OrderId { get; set; }
    public string? OrderNumber { get; set; }

    public int GatewayId { get; set; }
    public string? GatewayName { get; set; }
    public string? GatewayDisplayName { get; set; }
    public string? GatewayLogo { get; set; }

    public int StatusId { get; set; }
    public string? StatusName { get; set; }
    public string? StatusDisplayName { get; set; }
    public string? StatusColorClass { get; set; }

    public decimal Amount { get; set; }
    public string Currency { get; set; } = "تومان";
    public string? GatewayTransactionId { get; set; }
    public string? ReferenceId { get; set; }
    public string? CardNumber { get; set; }

    public DateTime RequestDate { get; set; }
    public DateTime? ResponseDate { get; set; }
    public DateTime? VerifiedDate { get; set; }

    /// <summary>
    /// مبلغ - نمایشی
    /// </summary>
    public string AmountDisplay => $"{Amount:N0} {Currency}";

    /// <summary>
    /// تاریخ درخواست - فارسی
    /// </summary>
    public string RequestDatePersian => RequestDate.ToPersianDate();

    /// <summary>
    /// تاریخ پاسخ - فارسی
    /// </summary>
    public string? ResponseDatePersian => ResponseDate?.ToPersianDate();
}

/// <summary>
/// ویومدل درگاه پرداخت
/// </summary>
public class PaymentGatewayViewModel
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string DisplayName { get; set; } = "";
    public string Key { get; set; } = "";
    public string? LogoPath { get; set; }
    public string? Description { get; set; }
    public bool IsDefault { get; set; }
    public decimal? MinAmount { get; set; }
    public decimal? MaxAmount { get; set; }
}

/// <summary>
/// DTO ایجاد پرداخت
/// </summary>
public class CreatePaymentDto
{
    public int OrderId { get; set; }
    public int GatewayId { get; set; }
}

/// <summary>
/// نتیجه درخواست پرداخت
/// </summary>
public class PaymentRequestResult
{
    public bool Success { get; set; }
    public string? Message { get; set; }
    public string? TrackingCode { get; set; }
    public string? RedirectUrl { get; set; }
    public string? GatewayTransactionId { get; set; }
}

/// <summary>
/// نتیجه تأیید پرداخت
/// </summary>
public class PaymentVerifyResult
{
    public bool Success { get; set; }
    public string? Message { get; set; }
    public string? ReferenceId { get; set; }
    public string? CardNumber { get; set; }
    public decimal Amount { get; set; }
}

#endregion

#region تأیید سفارش توسط ادمین

/// <summary>
/// DTO تأیید سفارش
/// </summary>
public class ConfirmOrderDto
{
    public int OrderId { get; set; }
    public string? AdminNotes { get; set; }
}

/// <summary>
/// DTO لغو سفارش
/// </summary>
public class CancelOrderDto
{
    public int OrderId { get; set; }
    public required string CancellationReason { get; set; }
}

/// <summary>
/// DTO فعال‌سازی سرویس
/// </summary>
public class ActivateOrderDto
{
    public int OrderId { get; set; }
    public DateTime? ServiceStartDate { get; set; }
}

#endregion
