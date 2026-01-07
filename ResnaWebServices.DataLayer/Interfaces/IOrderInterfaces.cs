using ResnaWebServices.DataLayer.Entities;

namespace ResnaWebServices.DataLayer.Interfaces;

/// <summary>
/// اینترفیس ریپازیتوری وضعیت سفارش
/// </summary>
public interface IWebOrderStatusRepository : IGenericRepository<WebOrderStatus>
{
    /// <summary>
    /// دریافت وضعیت با کلید
    /// </summary>
    Task<WebOrderStatus?> GetByKeyAsync(string key);

    /// <summary>
    /// دریافت وضعیت‌های فعال
    /// </summary>
    Task<IEnumerable<WebOrderStatus>> GetActiveAsync();

    /// <summary>
    /// دریافت همه وضعیت‌های فعال
    /// </summary>
    Task<IEnumerable<WebOrderStatus>> GetAllActiveAsync();
}

/// <summary>
/// اینترفیس ریپازیتوری وضعیت پرداخت
/// </summary>
public interface IWebPaymentStatusRepository : IGenericRepository<WebPaymentStatus>
{
    /// <summary>
    /// دریافت وضعیت با کلید
    /// </summary>
    Task<WebPaymentStatus?> GetByKeyAsync(string key);

    /// <summary>
    /// دریافت وضعیت‌های فعال
    /// </summary>
    Task<IEnumerable<WebPaymentStatus>> GetActiveAsync();
}

/// <summary>
/// اینترفیس ریپازیتوری درگاه پرداخت
/// </summary>
public interface IWebPaymentGatewayRepository : IGenericRepository<WebPaymentGateway>
{
    /// <summary>
    /// دریافت درگاه با کلید
    /// </summary>
    Task<WebPaymentGateway?> GetByKeyAsync(string key);

    /// <summary>
    /// دریافت درگاه‌های فعال
    /// </summary>
    Task<IEnumerable<WebPaymentGateway>> GetActiveAsync();

    /// <summary>
    /// دریافت درگاه پیش‌فرض
    /// </summary>
    Task<WebPaymentGateway?> GetDefaultAsync();

    /// <summary>
    /// تنظیم درگاه پیش‌فرض
    /// </summary>
    Task SetDefaultAsync(int gatewayId);

    /// <summary>
    /// حذف پیش‌فرض از همه درگاه‌ها
    /// </summary>
    Task ClearDefaultAsync();
}

/// <summary>
/// اینترفیس ریپازیتوری سبد خرید
/// </summary>
public interface IWebCartRepository : IGenericRepository<WebCart>
{
    /// <summary>
    /// دریافت سبد خرید فعال کاربر
    /// </summary>
    Task<WebCart?> GetActiveCartByUserIdAsync(int userId);

    /// <summary>
    /// دریافت سبد خرید با آیتم‌ها
    /// </summary>
    Task<WebCart?> GetWithItemsAsync(int cartId);

    /// <summary>
    /// دریافت سبد خرید کاربر با آیتم‌ها
    /// </summary>
    Task<WebCart?> GetActiveCartWithItemsByUserIdAsync(int userId);
}

/// <summary>
/// اینترفیس ریپازیتوری آیتم سبد خرید
/// </summary>
public interface IWebCartItemRepository : IGenericRepository<WebCartItem>
{
    /// <summary>
    /// دریافت آیتم‌های سبد خرید
    /// </summary>
    Task<IEnumerable<WebCartItem>> GetByCartIdAsync(int cartId);

    /// <summary>
    /// دریافت آیتم با جزئیات محصول
    /// </summary>
    Task<WebCartItem?> GetWithProductDetailsAsync(int cartItemId);

    /// <summary>
    /// بررسی وجود آیتم در سبد (بدون در نظر گرفتن مدت زمان)
    /// </summary>
    Task<WebCartItem?> GetByCartAndProductItemAsync(int cartId, int productItemId);

    /// <summary>
    /// بررسی وجود آیتم در سبد (با در نظر گرفتن مدت زمان)
    /// </summary>
    Task<WebCartItem?> GetByCartAndProductItemAsync(int cartId, int productItemId, int durationMonths);

    /// <summary>
    /// حذف آیتم‌های سبد خرید
    /// </summary>
    Task DeleteByCartIdAsync(int cartId);
}

/// <summary>
/// اینترفیس ریپازیتوری سفارش
/// </summary>
public interface IWebOrderRepository : IGenericRepository<WebOrder>
{
    /// <summary>
    /// دریافت سفارش با شماره سفارش
    /// </summary>
    Task<WebOrder?> GetByOrderNumberAsync(string orderNumber);

    /// <summary>
    /// دریافت سفارش با جزئیات
    /// </summary>
    Task<WebOrder?> GetWithDetailsAsync(int orderId);

    /// <summary>
    /// دریافت سفارشات کاربر
    /// </summary>
    Task<IEnumerable<WebOrder>> GetByUserIdAsync(int userId);

    /// <summary>
    /// دریافت سفارشات با وضعیت خاص
    /// </summary>
    Task<IEnumerable<WebOrder>> GetByStatusAsync(int statusId);

    /// <summary>
    /// دریافت همه سفارشات با جزئیات
    /// </summary>
    Task<IEnumerable<WebOrder>> GetAllWithDetailsAsync();

    /// <summary>
    /// تولید شماره سفارش یکتا
    /// </summary>
    Task<string> GenerateOrderNumberAsync();
}

/// <summary>
/// اینترفیس ریپازیتوری آیتم سفارش
/// </summary>
public interface IWebOrderItemRepository : IGenericRepository<WebOrderItem>
{
    /// <summary>
    /// دریافت آیتم‌های سفارش
    /// </summary>
    Task<IEnumerable<WebOrderItem>> GetByOrderIdAsync(int orderId);

    /// <summary>
    /// دریافت آیتم با جزئیات محصول
    /// </summary>
    Task<WebOrderItem?> GetWithProductDetailsAsync(int orderItemId);
}

/// <summary>
/// اینترفیس ریپازیتوری پرداخت
/// </summary>
public interface IWebPaymentRepository : IGenericRepository<WebPayment>
{
    /// <summary>
    /// دریافت پرداخت با کد پیگیری
    /// </summary>
    Task<WebPayment?> GetByTrackingCodeAsync(string trackingCode);

    /// <summary>
    /// دریافت پرداخت‌های سفارش
    /// </summary>
    Task<IEnumerable<WebPayment>> GetByOrderIdAsync(int orderId);

    /// <summary>
    /// دریافت پرداخت با جزئیات
    /// </summary>
    Task<WebPayment?> GetWithDetailsAsync(int paymentId);

    /// <summary>
    /// دریافت پرداخت موفق سفارش
    /// </summary>
    Task<WebPayment?> GetSuccessfulPaymentByOrderIdAsync(int orderId);

    /// <summary>
    /// تولید کد پیگیری یکتا
    /// </summary>
    Task<string> GenerateTrackingCodeAsync();

    /// <summary>
    /// بررسی وجود پرداخت برای درگاه
    /// </summary>
    Task<bool> HasPaymentsByGatewayAsync(int gatewayId);

    /// <summary>
    /// دریافت پرداخت با شناسه تراکنش درگاه
    /// </summary>
    Task<WebPayment?> GetByAuthorityAsync(string authority);
}

/// <summary>
/// اینترفیس ریپازیتوری تأییدات سفارش
/// </summary>
public interface IWebOrderApprovalRepository : IGenericRepository<WebOrderApproval>
{
    /// <summary>
    /// دریافت تأییدات سفارش
    /// </summary>
    Task<IEnumerable<WebOrderApproval>> GetByOrderIdAsync(int orderId);

    /// <summary>
    /// دریافت تأیید با سفارش و مرحله
    /// </summary>
    Task<WebOrderApproval?> GetByOrderAndStepAsync(int orderId, CommonLayer.Enums.OrderApprovalSteps step);

    /// <summary>
    /// دریافت تأییدات در انتظار برای یک نقش
    /// </summary>
    Task<IEnumerable<WebOrderApproval>> GetPendingByStepAsync(CommonLayer.Enums.OrderApprovalSteps step);

    /// <summary>
    /// دریافت تأییدات در انتظار برای چند مرحله
    /// </summary>
    Task<IEnumerable<WebOrderApproval>> GetPendingByStepsAsync(IEnumerable<CommonLayer.Enums.OrderApprovalSteps> steps);

    /// <summary>
    /// بررسی آیا همه مراحل تأیید شده‌اند
    /// </summary>
    Task<bool> AreAllStepsApprovedAsync(int orderId);

    /// <summary>
    /// دریافت مرحله فعلی (اولین مرحله در انتظار)
    /// </summary>
    Task<WebOrderApproval?> GetCurrentPendingStepAsync(int orderId);

    /// <summary>
    /// دریافت تأییدات با جزئیات سفارش
    /// </summary>
    Task<IEnumerable<WebOrderApproval>> GetPendingWithOrderDetailsAsync(CommonLayer.Enums.OrderApprovalSteps step);

    /// <summary>
    /// حذف تأییدات سفارش
    /// </summary>
    Task DeleteByOrderIdAsync(int orderId);

    /// <summary>
    /// شمارش تأییدات در انتظار برای هر مرحله
    /// </summary>
    Task<Dictionary<CommonLayer.Enums.OrderApprovalSteps, int>> GetPendingCountsByStepAsync();
}
