using ResnaWebServices.DataLayer.Entities;
using ResnaWebServices.DataLayer.Interfaces;
using ResnaWebServices.DataLayer.ViewModels;

namespace ResnaWebServices.DataLayer.Services;

/// <summary>
/// اینترفیس سرویس پرداخت
/// </summary>
public interface IPaymentService
{
    /// <summary>
    /// دریافت درگاه‌های پرداخت فعال
    /// </summary>
    Task<List<PaymentGatewayViewModel>> GetActiveGatewaysAsync();

    /// <summary>
    /// دریافت درگاه پیش‌فرض
    /// </summary>
    Task<PaymentGatewayViewModel?> GetDefaultGatewayAsync();

    /// <summary>
    /// ایجاد درخواست پرداخت
    /// </summary>
    Task<PaymentRequestResult> CreatePaymentRequestAsync(int orderId, int gatewayId, string callbackUrl, string? userIp = null, string? userAgent = null);

    /// <summary>
    /// تأیید پرداخت
    /// </summary>
    Task<PaymentVerifyResult> VerifyPaymentAsync(string trackingCode, string? authority = null);

    /// <summary>
    /// دریافت پرداخت با کد پیگیری
    /// </summary>
    Task<PaymentViewModel?> GetPaymentByTrackingCodeAsync(string trackingCode);

    /// <summary>
    /// دریافت پرداخت‌های سفارش
    /// </summary>
    Task<List<PaymentViewModel>> GetOrderPaymentsAsync(int orderId);

    /// <summary>
    /// به‌روزرسانی وضعیت پرداخت به ناموفق
    /// </summary>
    Task MarkPaymentAsFailedAsync(string trackingCode, string? responseCode = null, string? responseMessage = null);

    /// <summary>
    /// به‌روزرسانی وضعیت پرداخت به لغو شده
    /// </summary>
    Task MarkPaymentAsCancelledAsync(string trackingCode);

    /// <summary>
    /// دریافت پرداخت با شناسه تراکنش درگاه
    /// </summary>
    Task<PaymentViewModel?> GetPaymentByAuthorityAsync(string authority);
}

/// <summary>
/// سرویس پرداخت
/// </summary>
public class PaymentService : IPaymentService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IOrderService _orderService;

    public PaymentService(IUnitOfWork unitOfWork, IOrderService orderService)
    {
        _unitOfWork = unitOfWork;
        _orderService = orderService;
    }

    /// <summary>
    /// دریافت درگاه‌های پرداخت فعال
    /// </summary>
    public async Task<List<PaymentGatewayViewModel>> GetActiveGatewaysAsync()
    {
        var gateways = await _unitOfWork.PaymentGateways.GetActiveAsync();
        return gateways.Select(g => new PaymentGatewayViewModel
        {
            Id = g.Id,
            Name = g.Name,
            DisplayName = g.DisplayName,
            Key = g.Key,
            LogoPath = g.LogoPath,
            Description = g.Description,
            IsDefault = g.IsDefault,
            MinAmount = g.MinAmount,
            MaxAmount = g.MaxAmount
        }).ToList();
    }

    /// <summary>
    /// دریافت درگاه پیش‌فرض
    /// </summary>
    public async Task<PaymentGatewayViewModel?> GetDefaultGatewayAsync()
    {
        var gateway = await _unitOfWork.PaymentGateways.GetDefaultAsync();
        if (gateway == null)
            return null;

        return new PaymentGatewayViewModel
        {
            Id = gateway.Id,
            Name = gateway.Name,
            DisplayName = gateway.DisplayName,
            Key = gateway.Key,
            LogoPath = gateway.LogoPath,
            Description = gateway.Description,
            IsDefault = gateway.IsDefault,
            MinAmount = gateway.MinAmount,
            MaxAmount = gateway.MaxAmount
        };
    }

    /// <summary>
    /// ایجاد درخواست پرداخت
    /// </summary>
    public async Task<PaymentRequestResult> CreatePaymentRequestAsync(
        int orderId, 
        int gatewayId, 
        string callbackUrl,
        string? userIp = null, 
        string? userAgent = null)
    {
        // دریافت سفارش
        var order = await _unitOfWork.Orders.GetWithDetailsAsync(orderId);
        if (order == null)
            return new PaymentRequestResult { Success = false, Message = "سفارش یافت نشد" };

        // بررسی وضعیت سفارش
        if (order.Status?.Key != OrderStatusKeys.Pending)
            return new PaymentRequestResult { Success = false, Message = "این سفارش قابل پرداخت نیست" };

        // دریافت درگاه
        var gateway = await _unitOfWork.PaymentGateways.GetByIdAsync(gatewayId);
        if (gateway == null || !gateway.IsActive)
            return new PaymentRequestResult { Success = false, Message = "درگاه پرداخت یافت نشد" };

        // بررسی محدودیت مبلغ
        if (gateway.MinAmount.HasValue && order.Total < gateway.MinAmount)
            return new PaymentRequestResult { Success = false, Message = $"حداقل مبلغ قابل پرداخت {gateway.MinAmount:N0} تومان است" };

        if (gateway.MaxAmount.HasValue && order.Total > gateway.MaxAmount)
            return new PaymentRequestResult { Success = false, Message = $"حداکثر مبلغ قابل پرداخت {gateway.MaxAmount:N0} تومان است" };

        // دریافت وضعیت "در انتظار"
        var pendingStatus = await _unitOfWork.PaymentStatuses.GetByKeyAsync(PaymentStatusKeys.Pending);
        if (pendingStatus == null)
            return new PaymentRequestResult { Success = false, Message = "خطای سیستمی" };

        // تولید کد پیگیری
        var trackingCode = await _unitOfWork.Payments.GenerateTrackingCodeAsync();

        // ایجاد رکورد پرداخت
        var payment = new WebPayment
        {
            TrackingCode = trackingCode,
            OrderId = orderId,
            GatewayId = gatewayId,
            StatusId = pendingStatus.Id,
            Amount = order.Total,
            RequestDate = DateTime.Now,
            IpAddress = userIp,
            UserAgent = userAgent,
            Description = $"پرداخت سفارش {order.OrderNumber}"
        };

        await _unitOfWork.Payments.AddAsync(payment);
        await _unitOfWork.SaveChangesAsync();

        // فراخوانی API درگاه پرداخت
        var gatewayResult = await CallPaymentGatewayAsync(gateway, payment, callbackUrl);

        if (gatewayResult.Success)
        {
            // ذخیره شناسه تراکنش درگاه
            payment.GatewayTransactionId = gatewayResult.GatewayTransactionId;
            _unitOfWork.Payments.Update(payment);
            await _unitOfWork.SaveChangesAsync();
        }
        else
        {
            // به‌روزرسانی وضعیت به ناموفق
            var failedStatus = await _unitOfWork.PaymentStatuses.GetByKeyAsync(PaymentStatusKeys.Failed);
            if (failedStatus != null)
            {
                payment.StatusId = failedStatus.Id;
                payment.GatewayResponseMessage = gatewayResult.Message;
                _unitOfWork.Payments.Update(payment);
                await _unitOfWork.SaveChangesAsync();
            }
        }

        gatewayResult.TrackingCode = trackingCode;
        return gatewayResult;
    }

    /// <summary>
    /// تأیید پرداخت
    /// </summary>
    public async Task<PaymentVerifyResult> VerifyPaymentAsync(string trackingCode, string? authority = null)
    {
        // دریافت پرداخت
        var payment = await _unitOfWork.Payments.GetByTrackingCodeAsync(trackingCode);
        if (payment == null)
            return new PaymentVerifyResult { Success = false, Message = "پرداخت یافت نشد" };

        // بررسی وضعیت فعلی
        if (payment.Status?.Key != PaymentStatusKeys.Pending)
            return new PaymentVerifyResult { Success = false, Message = "این پرداخت قبلاً پردازش شده است" };

        // دریافت درگاه
        var gateway = await _unitOfWork.PaymentGateways.GetByIdAsync(payment.GatewayId);
        if (gateway == null)
            return new PaymentVerifyResult { Success = false, Message = "درگاه پرداخت یافت نشد" };

        // فراخوانی API تأیید درگاه
        var verifyResult = await VerifyWithGatewayAsync(gateway, payment, authority);

        payment.ResponseDate = DateTime.Now;
        payment.GatewayResponseCode = verifyResult.Success ? "0" : "-1";
        payment.GatewayResponseMessage = verifyResult.Message;

        if (verifyResult.Success)
        {
            // دریافت وضعیت "موفق"
            var successStatus = await _unitOfWork.PaymentStatuses.GetByKeyAsync(PaymentStatusKeys.Success);
            if (successStatus != null)
            {
                payment.StatusId = successStatus.Id;
                payment.VerifiedDate = DateTime.Now;
                payment.ReferenceId = verifyResult.ReferenceId;
                payment.CardNumber = verifyResult.CardNumber;

                _unitOfWork.Payments.Update(payment);
                await _unitOfWork.SaveChangesAsync();

                // به‌روزرسانی وضعیت سفارش
                await _orderService.MarkAsPaidAsync(payment.OrderId, payment.Amount);
            }
        }
        else
        {
            // دریافت وضعیت "ناموفق"
            var failedStatus = await _unitOfWork.PaymentStatuses.GetByKeyAsync(PaymentStatusKeys.Failed);
            if (failedStatus != null)
            {
                payment.StatusId = failedStatus.Id;
                _unitOfWork.Payments.Update(payment);
                await _unitOfWork.SaveChangesAsync();
            }
        }

        return verifyResult;
    }

    /// <summary>
    /// دریافت پرداخت با کد پیگیری
    /// </summary>
    public async Task<PaymentViewModel?> GetPaymentByTrackingCodeAsync(string trackingCode)
    {
        var payment = await _unitOfWork.Payments.GetByTrackingCodeAsync(trackingCode);
        if (payment == null)
            return null;

        return MapToViewModel(payment);
    }

    /// <summary>
    /// دریافت پرداخت‌های سفارش
    /// </summary>
    public async Task<List<PaymentViewModel>> GetOrderPaymentsAsync(int orderId)
    {
        var payments = await _unitOfWork.Payments.GetByOrderIdAsync(orderId);
        return payments.Select(MapToViewModel).ToList();
    }

    /// <summary>
    /// به‌روزرسانی وضعیت پرداخت به ناموفق
    /// </summary>
    public async Task MarkPaymentAsFailedAsync(string trackingCode, string? responseCode = null, string? responseMessage = null)
    {
        var payment = await _unitOfWork.Payments.GetByTrackingCodeAsync(trackingCode);
        if (payment == null || payment.Status?.Key != PaymentStatusKeys.Pending)
            return;

        var failedStatus = await _unitOfWork.PaymentStatuses.GetByKeyAsync(PaymentStatusKeys.Failed);
        if (failedStatus != null)
        {
            payment.StatusId = failedStatus.Id;
            payment.ResponseDate = DateTime.Now;
            payment.GatewayResponseCode = responseCode;
            payment.GatewayResponseMessage = responseMessage;

            _unitOfWork.Payments.Update(payment);
            await _unitOfWork.SaveChangesAsync();
        }
    }

    /// <summary>
    /// به‌روزرسانی وضعیت پرداخت به لغو شده
    /// </summary>
    public async Task MarkPaymentAsCancelledAsync(string trackingCode)
    {
        var payment = await _unitOfWork.Payments.GetByTrackingCodeAsync(trackingCode);
        if (payment == null || payment.Status?.Key != PaymentStatusKeys.Pending)
            return;

        var cancelledStatus = await _unitOfWork.PaymentStatuses.GetByKeyAsync(PaymentStatusKeys.Cancelled);
        if (cancelledStatus != null)
        {
            payment.StatusId = cancelledStatus.Id;
            payment.ResponseDate = DateTime.Now;

            _unitOfWork.Payments.Update(payment);
            await _unitOfWork.SaveChangesAsync();
        }
    }

    /// <summary>
    /// دریافت پرداخت با شناسه تراکنش درگاه
    /// </summary>
    public async Task<PaymentViewModel?> GetPaymentByAuthorityAsync(string authority)
    {
        var payment = await _unitOfWork.Payments.GetByAuthorityAsync(authority);
        if (payment == null)
            return null;

        return MapToViewModel(payment);
    }

    #region Private Methods

    /// <summary>
    /// فراخوانی API درگاه پرداخت
    /// </summary>
    private async Task<PaymentRequestResult> CallPaymentGatewayAsync(
        WebPaymentGateway gateway, 
        WebPayment payment, 
        string callbackUrl)
    {
        // TODO: پیاده‌سازی واقعی API درگاه‌ها
        // این بخش باید بر اساس نوع درگاه پیاده‌سازی شود
        
        switch (gateway.Key)
        {
            case PaymentGatewayKeys.ZarinPal:
                return await CallZarinPalAsync(gateway, payment, callbackUrl);

            case PaymentGatewayKeys.Mellat:
                return await CallMellatAsync(gateway, payment, callbackUrl);

            case PaymentGatewayKeys.IdPay:
                return await CallIdPayAsync(gateway, payment, callbackUrl);

            default:
                // حالت تست - ریدایرکت به صفحه تست
                if (gateway.IsTestMode || gateway.Key == "Test")
                {
                    var testAuthority = Guid.NewGuid().ToString("N");
                    var testCallbackUrl = callbackUrl.Replace("/Checkout/Callback", "/Checkout/TestCallback");
                    return new PaymentRequestResult
                    {
                        Success = true,
                        Message = "درخواست پرداخت موفق (حالت تست)",
                        GatewayTransactionId = testAuthority,
                        RedirectUrl = $"/CustomerArea/Checkout/TestGateway?authority={testAuthority}&amount={payment.Amount}&description={Uri.EscapeDataString(payment.Description ?? "پرداخت")}&callbackUrl={Uri.EscapeDataString(testCallbackUrl)}"
                    };
                }

                return new PaymentRequestResult
                {
                    Success = false,
                    Message = "درگاه پرداخت پشتیبانی نمی‌شود"
                };
        }
    }

    /// <summary>
    /// تأیید با درگاه
    /// </summary>
    private async Task<PaymentVerifyResult> VerifyWithGatewayAsync(
        WebPaymentGateway gateway, 
        WebPayment payment, 
        string? authority)
    {
        // TODO: پیاده‌سازی واقعی API تأیید درگاه‌ها

        switch (gateway.Key)
        {
            case PaymentGatewayKeys.ZarinPal:
                return await VerifyZarinPalAsync(gateway, payment, authority);

            case PaymentGatewayKeys.Mellat:
                return await VerifyMellatAsync(gateway, payment, authority);

            case PaymentGatewayKeys.IdPay:
                return await VerifyIdPayAsync(gateway, payment, authority);

            default:
                // حالت تست - همیشه موفق
                if (gateway.IsTestMode || gateway.Key == "Test")
                {
                    return new PaymentVerifyResult
                    {
                        Success = true,
                        Message = "پرداخت موفق (حالت تست)",
                        ReferenceId = DateTime.Now.Ticks.ToString().Substring(0, 10),
                        CardNumber = "6219-****-****-1234",
                        Amount = payment.Amount
                    };
                }

                return new PaymentVerifyResult
                {
                    Success = false,
                    Message = "درگاه پرداخت پشتیبانی نمی‌شود"
                };
        }
    }

    #region درگاه‌های پرداخت

    /// <summary>
    /// زرین‌پال - درخواست پرداخت
    /// </summary>
    private async Task<PaymentRequestResult> CallZarinPalAsync(WebPaymentGateway gateway, WebPayment payment, string callbackUrl)
    {
        // TODO: پیاده‌سازی واقعی API زرین‌پال
        await Task.CompletedTask;
        
        return new PaymentRequestResult
        {
            Success = false,
            Message = "درگاه زرین‌پال هنوز پیاده‌سازی نشده است"
        };
    }

    /// <summary>
    /// زرین‌پال - تأیید پرداخت
    /// </summary>
    private async Task<PaymentVerifyResult> VerifyZarinPalAsync(WebPaymentGateway gateway, WebPayment payment, string? authority)
    {
        await Task.CompletedTask;
        return new PaymentVerifyResult { Success = false, Message = "هنوز پیاده‌سازی نشده است" };
    }

    /// <summary>
    /// ملت - درخواست پرداخت
    /// </summary>
    private async Task<PaymentRequestResult> CallMellatAsync(WebPaymentGateway gateway, WebPayment payment, string callbackUrl)
    {
        await Task.CompletedTask;
        return new PaymentRequestResult { Success = false, Message = "هنوز پیاده‌سازی نشده است" };
    }

    /// <summary>
    /// ملت - تأیید پرداخت
    /// </summary>
    private async Task<PaymentVerifyResult> VerifyMellatAsync(WebPaymentGateway gateway, WebPayment payment, string? authority)
    {
        await Task.CompletedTask;
        return new PaymentVerifyResult { Success = false, Message = "هنوز پیاده‌سازی نشده است" };
    }

    /// <summary>
    /// آیدی‌پی - درخواست پرداخت
    /// </summary>
    private async Task<PaymentRequestResult> CallIdPayAsync(WebPaymentGateway gateway, WebPayment payment, string callbackUrl)
    {
        await Task.CompletedTask;
        return new PaymentRequestResult { Success = false, Message = "هنوز پیاده‌سازی نشده است" };
    }

    /// <summary>
    /// آیدی‌پی - تأیید پرداخت
    /// </summary>
    private async Task<PaymentVerifyResult> VerifyIdPayAsync(WebPaymentGateway gateway, WebPayment payment, string? authority)
    {
        await Task.CompletedTask;
        return new PaymentVerifyResult { Success = false, Message = "هنوز پیاده‌سازی نشده است" };
    }

    #endregion

    /// <summary>
    /// تبدیل به ویومدل
    /// </summary>
    private PaymentViewModel MapToViewModel(WebPayment payment)
    {
        return new PaymentViewModel
        {
            Id = payment.Id,
            TrackingCode = payment.TrackingCode,
            OrderId = payment.OrderId,
            OrderNumber = payment.Order?.OrderNumber,
            GatewayId = payment.GatewayId,
            GatewayName = payment.Gateway?.Name,
            GatewayDisplayName = payment.Gateway?.DisplayName,
            GatewayLogo = payment.Gateway?.LogoPath,
            StatusId = payment.StatusId,
            StatusName = payment.Status?.Name,
            StatusDisplayName = payment.Status?.DisplayName,
            StatusColorClass = payment.Status?.ColorClass,
            Amount = payment.Amount,
            Currency = payment.Currency,
            GatewayTransactionId = payment.GatewayTransactionId,
            ReferenceId = payment.ReferenceId,
            CardNumber = payment.CardNumber,
            RequestDate = payment.RequestDate,
            ResponseDate = payment.ResponseDate,
            VerifiedDate = payment.VerifiedDate
        };
    }

    #endregion
}
