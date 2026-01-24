using ResnaWebServices.CommonLayer.Enums;
using ResnaWebServices.CommonLayer.PublicClasses;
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

    /// <summary>
    /// بررسی مراحل تأیید نشده کارتابل
    /// </summary>
    Task<ApprovalCheckResult> CheckPendingApprovalsAsync(int orderId);

    /// <summary>
    /// فعال‌سازی سرویس با بررسی مراحل کارتابل
    /// </summary>
    Task<ActivationResult> ActivateOrderWithCheckAsync(int orderId, int adminUserId, DateTime? serviceStartDate = null);

    /// <summary>
    /// غیرفعال‌سازی سفارش و تعلیق سرویس‌ها
    /// </summary>
    Task<DeactivationResult> DeactivateOrderAsync(int orderId, int adminUserId, string reason);

    /// <summary>
    /// فعال‌سازی مجدد سفارش تعلیق شده
    /// </summary>
    Task<ReactivationResult> ReactivateOrderAsync(int orderId, int adminUserId, string? notes = null);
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

        return await MapToViewModelAsync(order);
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
        var result = new List<OrderListViewModel>();
        
        foreach (var order in orders)
        {
            var viewModel = await MapToListViewModelWithApprovalsAsync(order);
            result.Add(viewModel);
        }
        
        return result;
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
        var result = new List<OrderListViewModel>();
        
        foreach (var order in orders)
        {
            var viewModel = await MapToListViewModelWithApprovalsAsync(order);
            result.Add(viewModel);
        }
        
        return result;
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

        // لیست سرویس‌های ایجاد شده برای ثبت لاگ بعداً
        var createdServices = new List<WebService>();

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
                createdServices.Add(service);
            }
        }

        _unitOfWork.Orders.Update(order);
        
        // ذخیره سرویس‌ها برای دریافت Id
        await _unitOfWork.SaveChangesAsync();

        // ثبت لاگ برای هر سرویس (بعد از SaveChanges برای داشتن Id معتبر)
        foreach (var service in createdServices)
        {
            var log = new WebServiceLog
            {
                ServiceId = service.Id,
                Action = ServiceLogAction.Created,
                Message = $"سرویس در حال استفاده از سفارش {order.OrderNumber} ایجاد شد",
                IsSuccess = true
            };
            await _unitOfWork.ServiceLogs.AddAsync(log);
        }

        // ذخیره لاگ‌ها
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

        // بررسی فعال‌سازی خودکار یا ایجاد مراحل تأیید
        await CheckAndScheduleAutoActivationAsync(order);

        _unitOfWork.Orders.Update(order);
        await _unitOfWork.SaveChangesAsync();

        // اگر فعال‌سازی فوری خودکار باشد
        if (order.IsAutoConfirmed && order.ScheduledActivationDate.HasValue && 
            order.ScheduledActivationDate.Value <= DateTime.Now)
        {
            return await ProcessAutoActivationAsync(orderId);
        }

        // اگر حالت دستی باشد و مراحل تأیید لازم باشد
        if (!order.IsAutoConfirmed)
        {
            await CreateApprovalStepsForOrderAsync(order);
        }

        return await GetOrderAsync(orderId) ?? throw new InvalidOperationException("خطا");
    }

    /// <summary>
    /// ایجاد مراحل تأیید برای سفارش در حالت دستی
    /// </summary>
    private async Task CreateApprovalStepsForOrderAsync(WebOrder order)
    {
        // جمع‌آوری مراحل تأیید از همه آیتم‌ها
        var requiredSteps = CommonLayer.Enums.OrderApprovalSteps.None;

        foreach (var item in order.Items)
        {
            if (item.ProductItem == null)
            {
                item.ProductItem = await _unitOfWork.ProductItems.GetByIdAsync(item.ProductItemId);
            }

            if (item.ProductItem != null && 
                item.ProductItem.ActivationMode == CommonLayer.Enums.ServiceActivationMode.Manual)
            {
                requiredSteps |= item.ProductItem.RequiredApprovalSteps;
            }
        }

        // ایجاد رکوردهای تأیید
        if (requiredSteps != CommonLayer.Enums.OrderApprovalSteps.None)
        {
            // ترتیب مراحل
            var stepOrderMapping = new Dictionary<CommonLayer.Enums.OrderApprovalSteps, int>
            {
                { CommonLayer.Enums.OrderApprovalSteps.Accounting, 1 },
                { CommonLayer.Enums.OrderApprovalSteps.DocumentReview, 2 },
                { CommonLayer.Enums.OrderApprovalSteps.TechnicalManager, 3 },
                { CommonLayer.Enums.OrderApprovalSteps.Delivery, 4 },
                { CommonLayer.Enums.OrderApprovalSteps.Supervisor, 5 }
            };

            foreach (CommonLayer.Enums.OrderApprovalSteps step in Enum.GetValues<CommonLayer.Enums.OrderApprovalSteps>())
            {
                if (step == CommonLayer.Enums.OrderApprovalSteps.None)
                    continue;

                if (requiredSteps.HasFlag(step))
                {
                    var approval = new WebOrderApproval
                    {
                        OrderId = order.Id,
                        Step = step,
                        Status = CommonLayer.Enums.ApprovalStatus.Pending,
                        StepOrder = stepOrderMapping.GetValueOrDefault(step, 99),
                        DueDateHours = GetDefaultDueDateHours(step),
                        CreatedDate = DateTime.Now
                    };

                    // محاسبه تاریخ سررسید
                    if (approval.DueDateHours.HasValue)
                    {
                        approval.DueDate = DateTime.Now.AddHours(approval.DueDateHours.Value);
                    }

                    await _unitOfWork.OrderApprovals.AddAsync(approval);
                }
            }

            await _unitOfWork.SaveChangesAsync();
        }
    }

    /// <summary>
    /// دریافت مهلت پیش‌فرض برای هر مرحله
    /// </summary>
    private static int GetDefaultDueDateHours(CommonLayer.Enums.OrderApprovalSteps step)
    {
        return step switch
        {
            CommonLayer.Enums.OrderApprovalSteps.Accounting => 24,
            CommonLayer.Enums.OrderApprovalSteps.DocumentReview => 48,
            CommonLayer.Enums.OrderApprovalSteps.TechnicalManager => 48,
            CommonLayer.Enums.OrderApprovalSteps.Delivery => 24,
            CommonLayer.Enums.OrderApprovalSteps.Supervisor => 72,
            _ => 48
        };
    }

    /// <summary>
    /// بررسی و زمان‌بندی فعال‌سازی خودکار
    /// </summary>
    private async Task CheckAndScheduleAutoActivationAsync(WebOrder order)
    {
        // بررسی آیتم‌های سفارش برای حالت فعال‌سازی
        foreach (var item in order.Items)
        {
            if (item.ProductItem == null)
            {
                item.ProductItem = await _unitOfWork.ProductItems.GetByIdAsync(item.ProductItemId);
            }
        }

        // اگر همه محصولات حالت خودکار داشته باشند
        var allAutoActivation = order.Items.All(i => 
            i.ProductItem?.ActivationMode == CommonLayer.Enums.ServiceActivationMode.Auto);

        if (allAutoActivation && order.Items.Any())
        {
            // یافتن بیشترین تأخیر
            var maxDelayMinutes = order.Items.Max(i => i.ProductItem?.AutoActivationDelayMinutes ?? 0);
            
            order.IsAutoConfirmed = true;
            order.ScheduledActivationDate = DateTime.Now.AddMinutes(maxDelayMinutes);
        }
    }

    /// <summary>
    /// پردازش فعال‌سازی خودکار
    /// </summary>
    private async Task<OrderViewModel> ProcessAutoActivationAsync(int orderId)
    {
        var order = await _unitOfWork.Orders.GetWithDetailsAsync(orderId);
        if (order == null)
            throw new InvalidOperationException("سفارش یافت نشد");

        // دریافت وضعیت‌ها
        var confirmedStatus = await _unitOfWork.OrderStatuses.GetByKeyAsync(OrderStatusKeys.Confirmed);
        var activeStatus = await _unitOfWork.OrderStatuses.GetByKeyAsync(OrderStatusKeys.Active);
        var pendingProviderStatus = await _unitOfWork.ServiceStatuses.GetByKeyAsync(ServiceStatusKeys.PendingProvider);

        if (confirmedStatus == null || activeStatus == null || pendingProviderStatus == null)
            throw new InvalidOperationException("وضعیت‌ها یافت نشدند");

        var startDate = DateTime.Now;

        // محاسبه تاریخ انقضا بر اساس بیشترین مدت زمان (روز)
        var maxDurationDays = order.Items.Max(i => i.ProductItem?.ServiceDurationDays ?? 30);
        var expiryDate = startDate.AddDays(maxDurationDays);

        // به‌روزرسانی سفارش - مستقیماً به Active
        order.StatusId = activeStatus.Id;
        order.ConfirmedDate = DateTime.Now;
        order.ActivatedDate = startDate;
        order.ExpiryDate = expiryDate;
        order.AdminNotes = "[فعال‌سازی خودکار]";
        order.ModifiedDate = DateTime.Now;

        // لیست سرویس‌های ایجاد شده برای ثبت لاگ
        var createdServices = new List<WebService>();

        // ایجاد سرویس‌ها
        foreach (var item in order.Items)
        {
            var itemDurationDays = item.ProductItem?.ServiceDurationDays ?? 30;
            item.ServiceStartDate = startDate;
            item.ServiceEndDate = startDate.AddDays(itemDurationDays);
            _unitOfWork.OrderItems.Update(item);

            // ایجاد سرویس‌های در حال استفاده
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
                    ProvisioningMode = item.ProductItem?.ActivationMode == CommonLayer.Enums.ServiceActivationMode.Auto 
                        ? ProvisioningMode.Auto 
                        : ProvisioningMode.Manual,
                    DurationMonths = (int)Math.Ceiling(itemDurationDays / 30.0),
                    DurationDays = itemDurationDays,
                    PaidAmount = item.UnitPrice,
                    Currency = order.Currency,
                    StartDate = startDate,
                    ExpiryDate = startDate.AddDays(itemDurationDays),
                    CustomerNotes = order.CustomerNotes
                };

                await _unitOfWork.Services.AddAsync(service);
                createdServices.Add(service);
            }
        }

        _unitOfWork.Orders.Update(order);
        
        // ذخیره سرویس‌ها برای دریافت Id
        await _unitOfWork.SaveChangesAsync();

        // ثبت لاگ برای هر سرویس (بعد از SaveChanges)
        foreach (var service in createdServices)
        {
            var log = new WebServiceLog
            {
                ServiceId = service.Id,
                Action = ServiceLogAction.Created,
                Message = $"سرویس از سفارش {order.OrderNumber} با فعال‌سازی خودکار ایجاد شد",
                IsSuccess = true
            };
            await _unitOfWork.ServiceLogs.AddAsync(log);
        }

        // ذخیره لاگ‌ها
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

    /// <summary>
    /// بررسی مراحل تأیید نشده کارتابل
    /// </summary>
    public async Task<ApprovalCheckResult> CheckPendingApprovalsAsync(int orderId)
    {
        var result = new ApprovalCheckResult();
        
        // دریافت تأییدات سفارش
        var approvals = await _unitOfWork.OrderApprovals.GetByOrderIdAsync(orderId);
        var approvalList = approvals.ToList();

        // اگر تأییدی وجود ندارد، نیازی به تأیید نیست
        if (!approvalList.Any())
        {
            result.RequiresApproval = false;
            result.AllApproved = true;
            result.Message = "این سفارش نیاز به تأیید کارتابل ندارد";
            return result;
        }

        result.RequiresApproval = true;

        // بررسی مراحل تأیید نشده
        var pendingApprovals = approvalList
            .Where(a => a.Status == ApprovalStatus.Pending || a.Status == ApprovalStatus.Rejected)
            .ToList();

        if (!pendingApprovals.Any())
        {
            result.AllApproved = true;
            result.Message = "تمام مراحل کارتابل تأیید شده‌اند";
            return result;
        }

        result.AllApproved = false;
        result.PendingSteps = pendingApprovals.Select(a => new PendingApprovalInfo
        {
            ApprovalId = a.Id,
            Step = a.Step,
            StepDisplayName = GetStepDisplayName(a.Step),
            Status = a.Status,
            DueDate = a.DueDate,
            IsOverdue = a.DueDate.HasValue && a.DueDate.Value < DateTime.Now
        }).ToList();

        // ساخت پیام
        var stepNames = result.PendingSteps.Select(s => s.StepDisplayName);
        result.Message = $"مراحل زیر تأیید نشده‌اند: {string.Join("، ", stepNames)}";

        return result;
    }

    /// <summary>
    /// فعال‌سازی سرویس با بررسی مراحل کارتابل
    /// </summary>
    public async Task<ActivationResult> ActivateOrderWithCheckAsync(int orderId, int adminUserId, DateTime? serviceStartDate = null)
    {
        var result = new ActivationResult { OrderId = orderId };

        try
        {
            var order = await _unitOfWork.Orders.GetWithDetailsAsync(orderId);
            if (order == null)
            {
                result.Success = false;
                result.Message = "سفارش یافت نشد";
                return result;
            }

            result.OrderNumber = order.OrderNumber;

            // بررسی وضعیت فعلی
            if (order.Status?.Key != OrderStatusKeys.Confirmed)
            {
                result.Success = false;
                result.Message = "فقط سفارشات تأیید شده قابل فعال‌سازی هستند";
                return result;
            }

            // بررسی مراحل کارتابل
            var approvalCheck = await CheckPendingApprovalsAsync(orderId);
            if (approvalCheck.RequiresApproval && !approvalCheck.AllApproved)
            {
                result.HasWarning = true;
                result.WarningMessage = approvalCheck.Message;
            }

            // دریافت وضعیت‌ها
            var activeStatus = await _unitOfWork.OrderStatuses.GetByKeyAsync(OrderStatusKeys.Active);
            var pendingProviderStatus = await _unitOfWork.ServiceStatuses.GetByKeyAsync(ServiceStatusKeys.PendingProvider);

            if (activeStatus == null || pendingProviderStatus == null)
            {
                result.Success = false;
                result.Message = "وضعیت‌های مورد نیاز یافت نشدند";
                return result;
            }

            var startDate = serviceStartDate ?? DateTime.Now;
            var maxDuration = order.Items.Max(i => i.DurationMonths);
            var expiryDate = startDate.AddMonths(maxDuration);

            // به‌روزرسانی سفارش
            order.StatusId = activeStatus.Id;
            order.ActivatedDate = startDate;
            order.ExpiryDate = expiryDate;
            order.ModifiedDate = DateTime.Now;

            // لیست سرویس‌های ایجاد شده
            var createdServices = new List<WebService>();

            // ایجاد سرویس‌ها
            foreach (var item in order.Items)
            {
                item.ServiceStartDate = startDate;
                item.ServiceEndDate = startDate.AddMonths(item.DurationMonths);
                _unitOfWork.OrderItems.Update(item);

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
                    createdServices.Add(service);
                }
            }

            _unitOfWork.Orders.Update(order);
            await _unitOfWork.SaveChangesAsync();

            // ثبت لاگ برای هر سرویس
            foreach (var service in createdServices)
            {
                var log = new WebServiceLog
                {
                    ServiceId = service.Id,
                    Action = ServiceLogAction.Created,
                    Message = $"سرویس از سفارش {order.OrderNumber} توسط ادمین فعال شد" + 
                              (result.HasWarning ? " (با اخطار مراحل کارتابل)" : ""),
                    IsSuccess = true,
                    UserId = adminUserId
                };
                await _unitOfWork.ServiceLogs.AddAsync(log);
                result.ServiceNumbers.Add(service.ServiceNumber);
            }

            await _unitOfWork.SaveChangesAsync();

            result.Success = true;
            result.ServicesCreated = createdServices.Count;
            result.Message = $"{createdServices.Count} سرویس با موفقیت ایجاد شد";

            return result;
        }
        catch (Exception ex)
        {
            result.Success = false;
            result.Message = $"خطا در فعال‌سازی: {ex.Message}";
            return result;
        }
    }

    /// <summary>
    /// غیرفعال‌سازی سفارش و تعلیق سرویس‌های مرتبط
    /// </summary>
    public async Task<DeactivationResult> DeactivateOrderAsync(int orderId, int adminUserId, string reason)
    {
        var result = new DeactivationResult { OrderId = orderId, Reason = reason };

        try
        {
            var order = await _unitOfWork.Orders.GetWithDetailsAsync(orderId);
            if (order == null)
            {
                result.Success = false;
                result.Message = "سفارش یافت نشد";
                return result;
            }

            result.OrderNumber = order.OrderNumber;

            // بررسی وضعیت فعلی - فقط سفارشات فعال قابل غیرفعال‌سازی هستند
            if (order.Status?.Key != OrderStatusKeys.Active)
            {
                result.Success = false;
                result.Message = "فقط سفارشات فعال قابل غیرفعال‌سازی هستند";
                return result;
            }

            // دریافت وضعیت تعلیق شده برای سفارش
            var suspendedOrderStatus = await _unitOfWork.OrderStatuses.GetByKeyAsync(OrderStatusKeys.Suspended);
            if (suspendedOrderStatus == null)
            {
                // اگر وضعیت تعلیق وجود ندارد، از وضعیت تأیید شده استفاده می‌کنیم
                suspendedOrderStatus = await _unitOfWork.OrderStatuses.GetByKeyAsync(OrderStatusKeys.Confirmed);
            }

            // دریافت وضعیت تعلیق برای سرویس
            var suspendedServiceStatus = await _unitOfWork.ServiceStatuses.GetByKeyAsync(ServiceStatusKeys.Suspended);
            if (suspendedServiceStatus == null)
            {
                result.Success = false;
                result.Message = "وضعیت تعلیق سرویس یافت نشد";
                return result;
            }

            // به‌روزرسانی وضعیت سفارش
            var previousStatus = order.StatusId;
            order.StatusId = suspendedOrderStatus?.Id ?? order.StatusId;
            order.AdminNotes = $"[غیرفعال‌سازی توسط ادمین] {reason}\n{order.AdminNotes}";
            order.ModifiedDate = DateTime.Now;

            _unitOfWork.Orders.Update(order);

            // تعلیق سرویس‌های مرتبط
            var services = await _unitOfWork.Services.GetByOrderIdAsync(orderId);
            var servicesList = services.ToList();

            foreach (var service in servicesList)
            {
                // فقط سرویس‌های فعال را تعلیق کن
                if (service.Status?.Key == ServiceStatusKeys.Active || 
                    service.Status?.Key == ServiceStatusKeys.PendingProvider)
                {
                    service.StatusId = suspendedServiceStatus.Id;
                    service.SuspendedDate = DateTime.Now;
                    service.ModifiedDate = DateTime.Now;

                    _unitOfWork.Services.Update(service);

                    // ثبت لاگ تعلیق سرویس
                    var log = new WebServiceLog
                    {
                        ServiceId = service.Id,
                        Action = ServiceLogAction.Suspended,
                        Message = $"سرویس توسط ادمین غیرفعال شد - دلیل: {reason}",
                        IsSuccess = true,
                        UserId = adminUserId
                    };
                    await _unitOfWork.ServiceLogs.AddAsync(log);

                    result.SuspendedServiceNumbers.Add(service.ServiceNumber);
                }
            }

            await _unitOfWork.SaveChangesAsync();

            result.Success = true;
            result.SuspendedServicesCount = result.SuspendedServiceNumbers.Count;
            result.Message = $"سفارش غیرفعال شد و {result.SuspendedServicesCount} سرویس تعلیق شد";

            return result;
        }
        catch (Exception ex)
        {
            result.Success = false;
            result.Message = $"خطا در غیرفعال‌سازی: {ex.Message}";
            return result;
        }
    }

    /// <summary>
    /// فعال‌سازی مجدد سفارش تعلیق شده و سرویس‌های مرتبط
    /// </summary>
    public async Task<ReactivationResult> ReactivateOrderAsync(int orderId, int adminUserId, string? notes = null)
    {
        var result = new ReactivationResult { OrderId = orderId, Notes = notes };

        try
        {
            var order = await _unitOfWork.Orders.GetWithDetailsAsync(orderId);
            if (order == null)
            {
                result.Success = false;
                result.Message = "سفارش یافت نشد";
                return result;
            }

            result.OrderNumber = order.OrderNumber;

            // بررسی وضعیت فعلی - فقط سفارشات تعلیق شده قابل فعال‌سازی مجدد هستند
            if (order.Status?.Key != OrderStatusKeys.Suspended)
            {
                result.Success = false;
                result.Message = "فقط سفارشات تعلیق شده قابل فعال‌سازی مجدد هستند";
                return result;
            }

            // دریافت وضعیت فعال برای سفارش
            var activeOrderStatus = await _unitOfWork.OrderStatuses.GetByKeyAsync(OrderStatusKeys.Active);
            if (activeOrderStatus == null)
            {
                result.Success = false;
                result.Message = "وضعیت فعال سفارش یافت نشد";
                return result;
            }

            // دریافت وضعیت فعال برای سرویس
            var activeServiceStatus = await _unitOfWork.ServiceStatuses.GetByKeyAsync(ServiceStatusKeys.Active);
            if (activeServiceStatus == null)
            {
                result.Success = false;
                result.Message = "وضعیت فعال سرویس یافت نشد";
                return result;
            }

            // به‌روزرسانی وضعیت سفارش
            order.StatusId = activeOrderStatus.Id;
            order.AdminNotes = $"[فعال‌سازی مجدد توسط ادمین] {notes}\n{order.AdminNotes}";
            order.ModifiedDate = DateTime.Now;

            _unitOfWork.Orders.Update(order);

            // فعال‌سازی مجدد سرویس‌های تعلیق شده
            var services = await _unitOfWork.Services.GetByOrderIdAsync(orderId);
            var servicesList = services.ToList();

            foreach (var service in servicesList)
            {
                // فقط سرویس‌های تعلیق شده را فعال کن
                if (service.Status?.Key == ServiceStatusKeys.Suspended)
                {
                    service.StatusId = activeServiceStatus.Id;
                    service.SuspendedDate = null;
                    service.ModifiedDate = DateTime.Now;

                    _unitOfWork.Services.Update(service);

                    // ثبت لاگ فعال‌سازی مجدد سرویس
                    var log = new WebServiceLog
                    {
                        ServiceId = service.Id,
                        Action = ServiceLogAction.Activated,
                        Message = $"سرویس توسط ادمین مجدداً فعال شد" + (!string.IsNullOrEmpty(notes) ? $" - توضیحات: {notes}" : ""),
                        IsSuccess = true,
                        UserId = adminUserId
                    };
                    await _unitOfWork.ServiceLogs.AddAsync(log);

                    result.ReactivatedServiceNumbers.Add(service.ServiceNumber);
                }
            }

            await _unitOfWork.SaveChangesAsync();

            result.Success = true;
            result.ReactivatedServicesCount = result.ReactivatedServiceNumbers.Count;
            result.Message = $"سفارش فعال شد و {result.ReactivatedServicesCount} سرویس فعال شد";

            return result;
        }
        catch (Exception ex)
        {
            result.Success = false;
            result.Message = $"خطا در فعال‌سازی مجدد: {ex.Message}";
            return result;
        }
    }

    /// <summary>
    /// دریافت نام نمایشی مرحله تأیید
    /// </summary>
    private static string GetStepDisplayName(OrderApprovalSteps step)
    {
        return step switch
        {
            OrderApprovalSteps.Accounting => "حسابداری",
            OrderApprovalSteps.DocumentReview => "بررسی مدارک",
            OrderApprovalSteps.TechnicalManager => "مدیر فنی",
            OrderApprovalSteps.Delivery => "تحویل",
            OrderApprovalSteps.Supervisor => "ناظر",
            _ => step.ToString()
        };
    }

    #region Private Methods

    /// <summary>
    /// تبدیل به ویومدل
    /// </summary>
    private async Task<OrderViewModel> MapToViewModelAsync(WebOrder order)
    {
        var viewModel = new OrderViewModel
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
            IsAutoConfirmed = order.IsAutoConfirmed,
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

        // دریافت مراحل تأیید
        var approvals = await _unitOfWork.OrderApprovals.GetByOrderIdAsync(order.Id);
        if (approvals.Any())
        {
            viewModel.Approvals = approvals.OrderBy(a => a.StepOrder).Select(a => new OrderApprovalDetailInfo
            {
                Id = a.Id,
                Step = a.Step,
                StepName = GetStepDisplayName(a.Step),
                Status = a.Status,
                StatusName = GetStatusDisplayName(a.Status),
                StepOrder = a.StepOrder,
                ActionByUserId = a.ActionByUserId,
                ActionByUserName = a.ActionByUser?.FullName,
                ActionDate = a.ActionDate,
                ActionDatePersian = a.ActionDate.HasValue ? $"{a.ActionDate.Value.ToPersianDate()} {a.ActionDate.Value:HH:mm}" : null,
                Comments = a.Comments,
                DueDate = a.DueDate,
                DueDatePersian = a.DueDate?.ToPersianDate(),
                ReminderSent = a.ReminderSent
            }).ToList();
        }

        return viewModel;
    }

    /// <summary>
    /// نام نمایشی وضعیت تأیید
    /// </summary>
    private static string GetStatusDisplayName(ResnaWebServices.CommonLayer.Enums.ApprovalStatus status)
    {
        return status switch
        {
            ResnaWebServices.CommonLayer.Enums.ApprovalStatus.Pending => "در انتظار",
            ResnaWebServices.CommonLayer.Enums.ApprovalStatus.Approved => "تأیید شده",
            ResnaWebServices.CommonLayer.Enums.ApprovalStatus.Rejected => "رد شده",
            ResnaWebServices.CommonLayer.Enums.ApprovalStatus.Skip => "رد شده",
            _ => status.ToString()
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
            StatusKey = order.Status?.Key,
            StatusDisplayName = order.Status?.DisplayName,
            StatusColorClass = order.Status?.ColorClass,
            Total = order.Total,
            ItemCount = order.Items.Count,
            CreatedDate = order.CreatedDate,
            IsAutoConfirmed = order.IsAutoConfirmed
        };
    }

    /// <summary>
    /// تبدیل به ویومدل لیست با اطلاعات تأیید
    /// </summary>
    private async Task<OrderListViewModel> MapToListViewModelWithApprovalsAsync(WebOrder order)
    {
        var viewModel = MapToListViewModel(order);
        
        // دریافت مراحل تأیید
        var approvals = await _unitOfWork.OrderApprovals.GetByOrderIdAsync(order.Id);
        
        if (approvals.Any())
        {
            // پیدا کردن مرحله فعلی (اولین Pending)
            var currentStep = approvals
                .Where(a => a.Status == CommonLayer.Enums.ApprovalStatus.Pending)
                .OrderBy(a => a.StepOrder)
                .FirstOrDefault();

            viewModel.ApprovalSteps = approvals.OrderBy(a => a.StepOrder).Select(a => new OrderApprovalStepInfo
            {
                Id = a.Id,
                Step = a.Step,
                StepName = GetStepDisplayName(a.Step),
                StepShortName = GetStepShortName(a.Step),
                Status = a.Status,
                StepOrder = a.StepOrder,
                IsCurrent = currentStep != null && a.Id == currentStep.Id
            }).ToList();
        }

        return viewModel;
    }

    /// <summary>
    /// نام کوتاه مرحله
    /// </summary>
    private static string GetStepShortName(CommonLayer.Enums.OrderApprovalSteps step)
    {
        return step switch
        {
            CommonLayer.Enums.OrderApprovalSteps.Accounting => "حسابداری",
            CommonLayer.Enums.OrderApprovalSteps.DocumentReview => "مدارک",
            CommonLayer.Enums.OrderApprovalSteps.TechnicalManager => "فنی",
            CommonLayer.Enums.OrderApprovalSteps.Delivery => "تحویل",
            CommonLayer.Enums.OrderApprovalSteps.Supervisor => "ناظر",
            _ => step.ToString()
        };
    }

    #endregion
}
