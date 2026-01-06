using ResnaWebServices.DataLayer.Entities;
using ResnaWebServices.DataLayer.Interfaces;
using ResnaWebServices.DataLayer.ViewModels;

namespace ResnaWebServices.DataLayer.Services;

/// <summary>
/// اینترفیس سرویس سفارش
/// </summary>
public interface IOrderService
{
    /// <summary>
    /// ایجاد سفارش از سبد خرید
    /// </summary>
    Task<OrderViewModel> CreateOrderFromCartAsync(int userId, string? customerNotes = null);

    /// <summary>
    /// دریافت سفارش با شناسه
    /// </summary>
    Task<OrderViewModel?> GetOrderAsync(int orderId);

    /// <summary>
    /// دریافت سفارش با شماره سفارش
    /// </summary>
    Task<OrderViewModel?> GetOrderByNumberAsync(string orderNumber);

    /// <summary>
    /// دریافت سفارشات کاربر
    /// </summary>
    Task<List<OrderListViewModel>> GetUserOrdersAsync(int userId);

    /// <summary>
    /// دریافت همه سفارشات (ادمین)
    /// </summary>
    Task<List<OrderListViewModel>> GetAllOrdersAsync();

    /// <summary>
    /// دریافت سفارشات با وضعیت خاص (ادمین)
    /// </summary>
    Task<List<OrderListViewModel>> GetOrdersByStatusAsync(string statusKey);

    /// <summary>
    /// تأیید سفارش توسط ادمین
    /// </summary>
    Task<OrderViewModel> ConfirmOrderAsync(int orderId, int adminUserId, string? adminNotes = null);

    /// <summary>
    /// فعال‌سازی سرویس
    /// </summary>
    Task<OrderViewModel> ActivateOrderAsync(int orderId, DateTime? serviceStartDate = null);

    /// <summary>
    /// لغو سفارش
    /// </summary>
    Task<OrderViewModel> CancelOrderAsync(int orderId, string cancellationReason);

    /// <summary>
    /// به‌روزرسانی وضعیت به پرداخت شده
    /// </summary>
    Task<OrderViewModel> MarkAsPaidAsync(int orderId, decimal paidAmount);

    /// <summary>
    /// بررسی مالکیت سفارش
    /// </summary>
    Task<bool> IsOrderOwnerAsync(int orderId, int userId);
}

/// <summary>
/// سرویس سفارش
/// </summary>
public class OrderService : IOrderService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICartService _cartService;

    public OrderService(IUnitOfWork unitOfWork, ICartService cartService)
    {
        _unitOfWork = unitOfWork;
        _cartService = cartService;
    }

    /// <summary>
    /// ایجاد سفارش از سبد خرید
    /// </summary>
    public async Task<OrderViewModel> CreateOrderFromCartAsync(int userId, string? customerNotes = null)
    {
        var cart = await _unitOfWork.Carts.GetActiveCartWithItemsByUserIdAsync(userId);
        if (cart == null || !cart.Items.Any())
            throw new InvalidOperationException("سبد خرید خالی است");

        // دریافت وضعیت "در انتظار پرداخت"
        var pendingStatus = await _unitOfWork.OrderStatuses.GetByKeyAsync(OrderStatusKeys.Pending);
        if (pendingStatus == null)
            throw new InvalidOperationException("وضعیت سفارش یافت نشد");

        // تولید شماره سفارش
        var orderNumber = await _unitOfWork.Orders.GenerateOrderNumberAsync();

        // ایجاد سفارش
        var order = new WebOrder
        {
            OrderNumber = orderNumber,
            UserId = userId,
            StatusId = pendingStatus.Id,
            DiscountId = cart.DiscountId,
            DiscountCode = cart.DiscountCode,
            DiscountAmount = cart.DiscountAmount,
            SubTotal = cart.SubTotal,
            TierDiscountTotal = cart.TierDiscountTotal,
            Total = cart.Total,
            CustomerNotes = customerNotes
        };

        await _unitOfWork.Orders.AddAsync(order);
        await _unitOfWork.SaveChangesAsync();

        // ایجاد آیتم‌های سفارش
        foreach (var cartItem in cart.Items)
        {
            var orderItem = new WebOrderItem
            {
                OrderId = order.Id,
                ProductItemId = cartItem.ProductItemId,
                ProductTitle = cartItem.ProductItem?.Title ?? "محصول",
                ProductTitleEn = cartItem.ProductItem?.TitleEn,
                ProductSKU = cartItem.ProductItem?.SKU,
                Quantity = cartItem.Quantity,
                DurationMonths = cartItem.DurationMonths,
                UnitPrice = cartItem.UnitPrice,
                SubTotal = cartItem.SubTotal,
                TierDiscountPercent = cartItem.TierDiscountPercent,
                TierDiscountAmount = cartItem.TierDiscountAmount,
                Total = cartItem.Total
            };

            await _unitOfWork.OrderItems.AddAsync(orderItem);
        }

        // افزایش تعداد استفاده کد تخفیف
        if (cart.DiscountId.HasValue)
        {
            await _unitOfWork.Discounts.IncrementUsageCountAsync(cart.DiscountId.Value);
        }

        await _unitOfWork.SaveChangesAsync();

        // خالی کردن سبد خرید
        await _cartService.ClearCartAsync(userId);

        return await GetOrderAsync(order.Id) ?? throw new InvalidOperationException("خطا در ایجاد سفارش");
    }

    /// <summary>
    /// دریافت سفارش با شناسه
    /// </summary>
    public async Task<OrderViewModel?> GetOrderAsync(int orderId)
    {
        var order = await _unitOfWork.Orders.GetWithDetailsAsync(orderId);
        if (order == null)
            return null;

        return MapToViewModel(order);
    }

    /// <summary>
    /// دریافت سفارش با شماره سفارش
    /// </summary>
    public async Task<OrderViewModel?> GetOrderByNumberAsync(string orderNumber)
    {
        var order = await _unitOfWork.Orders.GetByOrderNumberAsync(orderNumber);
        if (order == null)
            return null;

        // دریافت جزئیات کامل
        return await GetOrderAsync(order.Id);
    }

    /// <summary>
    /// دریافت سفارشات کاربر
    /// </summary>
    public async Task<List<OrderListViewModel>> GetUserOrdersAsync(int userId)
    {
        var orders = await _unitOfWork.Orders.GetByUserIdAsync(userId);
        return orders.Select(MapToListViewModel).ToList();
    }

    /// <summary>
    /// دریافت همه سفارشات (ادمین)
    /// </summary>
    public async Task<List<OrderListViewModel>> GetAllOrdersAsync()
    {
        var orders = await _unitOfWork.Orders.GetAllWithDetailsAsync();
        return orders.Select(MapToListViewModel).ToList();
    }

    /// <summary>
    /// دریافت سفارشات با وضعیت خاص (ادمین)
    /// </summary>
    public async Task<List<OrderListViewModel>> GetOrdersByStatusAsync(string statusKey)
    {
        var status = await _unitOfWork.OrderStatuses.GetByKeyAsync(statusKey);
        if (status == null)
            return new List<OrderListViewModel>();

        var orders = await _unitOfWork.Orders.GetByStatusAsync(status.Id);
        return orders.Select(MapToListViewModel).ToList();
    }

    /// <summary>
    /// تأیید سفارش توسط ادمین
    /// </summary>
    public async Task<OrderViewModel> ConfirmOrderAsync(int orderId, int adminUserId, string? adminNotes = null)
    {
        var order = await _unitOfWork.Orders.GetWithDetailsAsync(orderId);
        if (order == null)
            throw new InvalidOperationException("سفارش یافت نشد");

        // بررسی وضعیت فعلی
        if (order.Status?.Key != OrderStatusKeys.Paid)
            throw new InvalidOperationException("فقط سفارشات پرداخت شده قابل تأیید هستند");

        // دریافت وضعیت "تأیید شده"
        var confirmedStatus = await _unitOfWork.OrderStatuses.GetByKeyAsync(OrderStatusKeys.Confirmed);
        if (confirmedStatus == null)
            throw new InvalidOperationException("وضعیت یافت نشد");

        order.StatusId = confirmedStatus.Id;
        order.ConfirmedDate = DateTime.Now;
        order.ConfirmedByUserId = adminUserId;
        order.AdminNotes = adminNotes;
        order.ModifiedDate = DateTime.Now;

        _unitOfWork.Orders.Update(order);
        await _unitOfWork.SaveChangesAsync();

        return await GetOrderAsync(orderId) ?? throw new InvalidOperationException("خطا");
    }

    /// <summary>
    /// فعال‌سازی سرویس - ایجاد سرویس‌های در حال استفاده برای هر آیتم سفارش
    /// </summary>
    public async Task<OrderViewModel> ActivateOrderAsync(int orderId, DateTime? serviceStartDate = null)
    {
        var order = await _unitOfWork.Orders.GetWithDetailsAsync(orderId);
        if (order == null)
            throw new InvalidOperationException("سفارش یافت نشد");

        // بررسی وضعیت فعلی
        if (order.Status?.Key != OrderStatusKeys.Confirmed)
            throw new InvalidOperationException("فقط سفارشات تأیید شده قابل فعال‌سازی هستند");

        // دریافت وضعیت "فعال"
        var activeStatus = await _unitOfWork.OrderStatuses.GetByKeyAsync(OrderStatusKeys.Active);
        if (activeStatus == null)
            throw new InvalidOperationException("وضعیت یافت نشد");

        // دریافت وضعیت سرویس "در انتظار تخصیص سرور"
        var pendingProviderStatus = await _unitOfWork.ServiceStatuses.GetByKeyAsync(ServiceStatusKeys.PendingProvider);
        if (pendingProviderStatus == null)
            throw new InvalidOperationException("وضعیت سرویس یافت نشد");

        var startDate = serviceStartDate ?? DateTime.Now;
        
        // محاسبه تاریخ انقضا بر اساس بیشترین مدت زمان آیتم‌ها
        var maxDuration = order.Items.Max(i => i.DurationMonths);
        var expiryDate = startDate.AddMonths(maxDuration);

        order.StatusId = activeStatus.Id;
        order.ActivatedDate = startDate;
        order.ExpiryDate = expiryDate;
        order.ModifiedDate = DateTime.Now;

        // ایجاد سرویس در حال استفاده برای هر آیتم سفارش
        foreach (var item in order.Items)
        {
            item.ServiceStartDate = startDate;
            item.ServiceEndDate = startDate.AddMonths(item.DurationMonths);
            _unitOfWork.OrderItems.Update(item);

            // ایجاد سرویس‌های در حال استفاده (یک سرویس برای هر تعداد)
            for (int i = 0; i < item.Quantity; i++)
            {
                var serviceNumber = await GenerateServiceNumberAsync();
                var service = new WebService
                {
                    ServiceNumber = serviceNumber,
                    UserId = order.UserId,
                    ProductItemId = item.ProductItemId,
                    OrderItemId = item.Id,
                    StatusId = pendingProviderStatus.Id,
                    ProvisioningMode = ProvisioningMode.Manual,
                    DurationMonths = item.DurationMonths,
                    PaidAmount = item.UnitPrice,
                    Currency = order.Currency,
                    StartDate = startDate,
                    ExpiryDate = startDate.AddMonths(item.DurationMonths),
                    CustomerNotes = order.CustomerNotes
                };

                await _unitOfWork.Services.AddAsync(service);

                // ثبت لاگ ایجاد سرویس
                var log = new WebServiceLog
                {
                    ServiceId = service.Id,
                    Action = ServiceLogAction.Created,
                    Message = $"سرویس در حال استفاده از سفارش {order.OrderNumber} ایجاد شد",
                    IsSuccess = true
                };
                await _unitOfWork.ServiceLogs.AddAsync(log);
            }
        }

        _unitOfWork.Orders.Update(order);
        await _unitOfWork.SaveChangesAsync();

        return await GetOrderAsync(orderId) ?? throw new InvalidOperationException("خطا");
    }

    /// <summary>
    /// تولید شماره سرویس یکتا
    /// </summary>
    private async Task<string> GenerateServiceNumberAsync()
    {
        var date = DateTime.Now.ToString("yyyyMMdd");
        var random = new Random();
        string serviceNumber;
        
        do
        {
            var randomPart = random.Next(1000, 9999);
            serviceNumber = $"SRV-{date}-{randomPart}";
        }
        while (await _unitOfWork.Services.ExistsByServiceNumberAsync(serviceNumber));

        return serviceNumber;
    }

    /// <summary>
    /// لغو سفارش
    /// </summary>
    public async Task<OrderViewModel> CancelOrderAsync(int orderId, string cancellationReason)
    {
        var order = await _unitOfWork.Orders.GetWithDetailsAsync(orderId);
        if (order == null)
            throw new InvalidOperationException("سفارش یافت نشد");

        // بررسی وضعیت فعلی - فقط سفارشات در انتظار پرداخت یا پرداخت شده قابل لغو هستند
        if (order.Status?.Key != OrderStatusKeys.Pending && order.Status?.Key != OrderStatusKeys.Paid)
            throw new InvalidOperationException("این سفارش قابل لغو نیست");

        // دریافت وضعیت "لغو شده"
        var cancelledStatus = await _unitOfWork.OrderStatuses.GetByKeyAsync(OrderStatusKeys.Cancelled);
        if (cancelledStatus == null)
            throw new InvalidOperationException("وضعیت یافت نشد");

        order.StatusId = cancelledStatus.Id;
        order.CancelledDate = DateTime.Now;
        order.CancellationReason = cancellationReason;
        order.ModifiedDate = DateTime.Now;

        _unitOfWork.Orders.Update(order);
        await _unitOfWork.SaveChangesAsync();

        return await GetOrderAsync(orderId) ?? throw new InvalidOperationException("خطا");
    }

    /// <summary>
    /// به‌روزرسانی وضعیت به پرداخت شده
    /// </summary>
    public async Task<OrderViewModel> MarkAsPaidAsync(int orderId, decimal paidAmount)
    {
        var order = await _unitOfWork.Orders.GetWithDetailsAsync(orderId);
        if (order == null)
            throw new InvalidOperationException("سفارش یافت نشد");

        // دریافت وضعیت "پرداخت شده"
        var paidStatus = await _unitOfWork.OrderStatuses.GetByKeyAsync(OrderStatusKeys.Paid);
        if (paidStatus == null)
            throw new InvalidOperationException("وضعیت یافت نشد");

        order.StatusId = paidStatus.Id;
        order.PaidAmount = paidAmount;
        order.PaidDate = DateTime.Now;
        order.ModifiedDate = DateTime.Now;

        _unitOfWork.Orders.Update(order);
        await _unitOfWork.SaveChangesAsync();

        return await GetOrderAsync(orderId) ?? throw new InvalidOperationException("خطا");
    }

    /// <summary>
    /// بررسی مالکیت سفارش
    /// </summary>
    public async Task<bool> IsOrderOwnerAsync(int orderId, int userId)
    {
        var order = await _unitOfWork.Orders.GetByIdAsync(orderId);
        return order?.UserId == userId;
    }

    #region Private Methods

    /// <summary>
    /// تبدیل به ویومدل
    /// </summary>
    private OrderViewModel MapToViewModel(WebOrder order)
    {
        return new OrderViewModel
        {
            Id = order.Id,
            OrderNumber = order.OrderNumber,
            UserId = order.UserId,
            UserFullName = order.User?.FullName,
            UserEmail = order.User?.Email,
            UserPhone = order.User?.PhoneNumber,
            StatusId = order.StatusId,
            StatusName = order.Status?.Name,
            StatusDisplayName = order.Status?.DisplayName,
            StatusColorClass = order.Status?.ColorClass,
            StatusIconClass = order.Status?.IconClass,
            DiscountCode = order.DiscountCode,
            DiscountAmount = order.DiscountAmount,
            SubTotal = order.SubTotal,
            TierDiscountTotal = order.TierDiscountTotal,
            Total = order.Total,
            PaidAmount = order.PaidAmount,
            Currency = order.Currency,
            CreatedDate = order.CreatedDate,
            PaidDate = order.PaidDate,
            ConfirmedDate = order.ConfirmedDate,
            ConfirmedByUserName = order.ConfirmedByUser?.FullName,
            ActivatedDate = order.ActivatedDate,
            ExpiryDate = order.ExpiryDate,
            CancelledDate = order.CancelledDate,
            CancellationReason = order.CancellationReason,
            CustomerIp = order.CustomerIp,
            CustomerNotes = order.CustomerNotes,
            AdminNotes = order.AdminNotes,
            Items = order.Items.Select(i => new OrderItemViewModel
            {
                Id = i.Id,
                ProductItemId = i.ProductItemId,
                ProductTitle = i.ProductTitle,
                ProductTitleEn = i.ProductTitleEn,
                ProductSKU = i.ProductSKU,
                Quantity = i.Quantity,
                DurationMonths = i.DurationMonths,
                UnitPrice = i.UnitPrice,
                SubTotal = i.SubTotal,
                TierDiscountPercent = i.TierDiscountPercent,
                TierDiscountAmount = i.TierDiscountAmount,
                Total = i.Total,
                ServiceStartDate = i.ServiceStartDate,
                ServiceEndDate = i.ServiceEndDate
            }).ToList(),
            Payments = order.Payments.Select(p => new PaymentViewModel
            {
                Id = p.Id,
                TrackingCode = p.TrackingCode,
                OrderId = p.OrderId,
                GatewayId = p.GatewayId,
                GatewayName = p.Gateway?.Name,
                GatewayDisplayName = p.Gateway?.DisplayName,
                GatewayLogo = p.Gateway?.LogoPath,
                StatusId = p.StatusId,
                StatusName = p.Status?.Name,
                StatusDisplayName = p.Status?.DisplayName,
                StatusColorClass = p.Status?.ColorClass,
                Amount = p.Amount,
                Currency = p.Currency,
                GatewayTransactionId = p.GatewayTransactionId,
                ReferenceId = p.ReferenceId,
                CardNumber = p.CardNumber,
                RequestDate = p.RequestDate,
                ResponseDate = p.ResponseDate,
                VerifiedDate = p.VerifiedDate
            }).ToList()
        };
    }

    /// <summary>
    /// تبدیل به ویومدل لیست
    /// </summary>
    private OrderListViewModel MapToListViewModel(WebOrder order)
    {
        return new OrderListViewModel
        {
            Id = order.Id,
            OrderNumber = order.OrderNumber,
            UserFullName = order.User?.FullName,
            StatusDisplayName = order.Status?.DisplayName,
            StatusColorClass = order.Status?.ColorClass,
            Total = order.Total,
            ItemCount = order.Items.Count,
            CreatedDate = order.CreatedDate
        };
    }

    #endregion
}
