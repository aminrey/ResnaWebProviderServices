using System.Text;
using System.Text.Json;
using ResnaWebServices.DataLayer.Entities;
using ResnaWebServices.DataLayer.Interfaces;

namespace ResnaWebServices.DataLayer.Services.PaymentGateways;

/// <summary>
/// اینترفیس پایه برای درگاه‌های پرداخت
/// </summary>
public interface IPaymentGatewayProvider
{
    /// <summary>
    /// نام درگاه
    /// </summary>
    string GatewayKey { get; }

    /// <summary>
    /// درخواست پرداخت
    /// </summary>
    Task<PaymentRequestResult> RequestPaymentAsync(PaymentRequestModel request);

    /// <summary>
    /// تأیید پرداخت
    /// </summary>
    Task<PaymentVerifyResult> VerifyPaymentAsync(PaymentVerifyModel verify);
}

/// <summary>
/// مدل درخواست پرداخت
/// </summary>
public class PaymentRequestModel
{
    public decimal Amount { get; set; }
    public string CallbackUrl { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string? Mobile { get; set; }
    public string OrderNumber { get; set; } = string.Empty;
}

/// <summary>
/// نتیجه درخواست پرداخت
/// </summary>
public class PaymentRequestResult
{
    public bool IsSuccess { get; set; }
    public string? Authority { get; set; }
    public string? PaymentUrl { get; set; }
    public string? ErrorMessage { get; set; }
    public int ErrorCode { get; set; }
}

/// <summary>
/// مدل تأیید پرداخت
/// </summary>
public class PaymentVerifyModel
{
    public string Authority { get; set; } = string.Empty;
    public decimal Amount { get; set; }
}

/// <summary>
/// نتیجه تأیید پرداخت
/// </summary>
public class PaymentVerifyResult
{
    public bool IsSuccess { get; set; }
    public string? ReferenceId { get; set; }
    public string? CardNumber { get; set; }
    public string? CardHash { get; set; }
    public string? ErrorMessage { get; set; }
    public int ErrorCode { get; set; }
}

/// <summary>
/// پیاده‌سازی درگاه زرین‌پال
/// </summary>
public class ZarinPalGatewayProvider : IPaymentGatewayProvider
{
    private readonly HttpClient _httpClient;
    private readonly string _merchantId;
    private readonly bool _isTestMode;

    private const string RequestUrl = "https://api.zarinpal.com/pg/v4/payment/request.json";
    private const string VerifyUrl = "https://api.zarinpal.com/pg/v4/payment/verify.json";
    private const string SandboxRequestUrl = "https://sandbox.zarinpal.com/pg/v4/payment/request.json";
    private const string SandboxVerifyUrl = "https://sandbox.zarinpal.com/pg/v4/payment/verify.json";
    private const string PaymentUrl = "https://www.zarinpal.com/pg/StartPay/";
    private const string SandboxPaymentUrl = "https://sandbox.zarinpal.com/pg/StartPay/";

    public string GatewayKey => "ZarinPal";

    public ZarinPalGatewayProvider(string merchantId, bool isTestMode = false)
    {
        _merchantId = merchantId;
        _isTestMode = isTestMode;
        _httpClient = new HttpClient();
    }

    public async Task<PaymentRequestResult> RequestPaymentAsync(PaymentRequestModel request)
    {
        try
        {
            var requestData = new
            {
                merchant_id = _merchantId,
                amount = (int)(request.Amount * 10), // تبدیل تومان به ریال
                callback_url = request.CallbackUrl,
                description = request.Description,
                metadata = new
                {
                    email = request.Email,
                    mobile = request.Mobile,
                    order_id = request.OrderNumber
                }
            };

            var url = _isTestMode ? SandboxRequestUrl : RequestUrl;
            var json = JsonSerializer.Serialize(requestData);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync(url, content);
            var responseJson = await response.Content.ReadAsStringAsync();
            var result = JsonSerializer.Deserialize<ZarinPalRequestResponse>(responseJson);

            if (result?.data?.code == 100)
            {
                var paymentBaseUrl = _isTestMode ? SandboxPaymentUrl : PaymentUrl;
                return new PaymentRequestResult
                {
                    IsSuccess = true,
                    Authority = result.data.authority,
                    PaymentUrl = $"{paymentBaseUrl}{result.data.authority}"
                };
            }

            return new PaymentRequestResult
            {
                IsSuccess = false,
                ErrorCode = result?.errors?.code ?? -1,
                ErrorMessage = GetErrorMessage(result?.errors?.code ?? -1)
            };
        }
        catch (Exception ex)
        {
            return new PaymentRequestResult
            {
                IsSuccess = false,
                ErrorMessage = ex.Message
            };
        }
    }

    public async Task<PaymentVerifyResult> VerifyPaymentAsync(PaymentVerifyModel verify)
    {
        try
        {
            var requestData = new
            {
                merchant_id = _merchantId,
                amount = (int)(verify.Amount * 10), // تبدیل تومان به ریال
                authority = verify.Authority
            };

            var url = _isTestMode ? SandboxVerifyUrl : VerifyUrl;
            var json = JsonSerializer.Serialize(requestData);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync(url, content);
            var responseJson = await response.Content.ReadAsStringAsync();
            var result = JsonSerializer.Deserialize<ZarinPalVerifyResponse>(responseJson);

            if (result?.data?.code == 100 || result?.data?.code == 101)
            {
                return new PaymentVerifyResult
                {
                    IsSuccess = true,
                    ReferenceId = result.data.ref_id?.ToString(),
                    CardNumber = result.data.card_pan,
                    CardHash = result.data.card_hash
                };
            }

            return new PaymentVerifyResult
            {
                IsSuccess = false,
                ErrorCode = result?.errors?.code ?? -1,
                ErrorMessage = GetErrorMessage(result?.errors?.code ?? -1)
            };
        }
        catch (Exception ex)
        {
            return new PaymentVerifyResult
            {
                IsSuccess = false,
                ErrorMessage = ex.Message
            };
        }
    }

    private string GetErrorMessage(int code)
    {
        return code switch
        {
            -1 => "اطلاعات ارسال شده ناقص است",
            -2 => "IP و یا مرچنت کد پذیرنده صحیح نیست",
            -3 => "با توجه به محدودیت‌های شاپرک امکان پرداخت وجود ندارد",
            -4 => "سطح تأیید پذیرنده پایین‌تر از سطح نقره‌ای است",
            -11 => "درخواست مورد نظر یافت نشد",
            -12 => "امکان ویرایش درخواست میسر نمی‌باشد",
            -21 => "هیچ نوع عملیات مالی برای این تراکنش یافت نشد",
            -22 => "تراکنش ناموفق می‌باشد",
            -33 => "مبلغ تراکنش با مبلغ پرداخت شده مطابقت ندارد",
            -34 => "سقف تقسیم تراکنش از لحاظ تعداد یا مبلغ عبور کرده است",
            -40 => "اجازه دسترسی به متد مربوطه وجود ندارد",
            -41 => "اطلاعات ارسال شده مربوط به AdditionalData غیرمعتبر می‌باشد",
            -42 => "مدت زمان معتبر طول عمر شناسه پرداخت باید بین ۳۰ دقیقه تا ۴۵ روز باشد",
            -54 => "درخواست مورد نظر آرشیو شده است",
            100 => "عملیات موفق",
            101 => "تراکنش قبلاً تأیید شده است",
            _ => $"خطای ناشناخته (کد: {code})"
        };
    }

    // کلاس‌های داخلی برای deserialize
    private class ZarinPalRequestResponse
    {
        public ZarinPalRequestData? data { get; set; }
        public ZarinPalError? errors { get; set; }
    }

    private class ZarinPalRequestData
    {
        public int code { get; set; }
        public string? authority { get; set; }
        public string? fee_type { get; set; }
        public int fee { get; set; }
    }

    private class ZarinPalVerifyResponse
    {
        public ZarinPalVerifyData? data { get; set; }
        public ZarinPalError? errors { get; set; }
    }

    private class ZarinPalVerifyData
    {
        public int code { get; set; }
        public long? ref_id { get; set; }
        public string? card_pan { get; set; }
        public string? card_hash { get; set; }
        public string? fee_type { get; set; }
        public int fee { get; set; }
    }

    private class ZarinPalError
    {
        public int code { get; set; }
        public string? message { get; set; }
    }
}

/// <summary>
/// درگاه تست (همیشه موفق)
/// </summary>
public class TestGatewayProvider : IPaymentGatewayProvider
{
    public string GatewayKey => "Test";

    public Task<PaymentRequestResult> RequestPaymentAsync(PaymentRequestModel request)
    {
        var authority = Guid.NewGuid().ToString("N");
        return Task.FromResult(new PaymentRequestResult
        {
            IsSuccess = true,
            Authority = authority,
            PaymentUrl = $"/CustomerArea/Checkout/TestCallback?Authority={authority}&Status=OK"
        });
    }

    public Task<PaymentVerifyResult> VerifyPaymentAsync(PaymentVerifyModel verify)
    {
        return Task.FromResult(new PaymentVerifyResult
        {
            IsSuccess = true,
            ReferenceId = new Random().Next(100000, 999999).ToString(),
            CardNumber = "6219-****-****-1234"
        });
    }
}

/// <summary>
/// فکتوری برای ایجاد درگاه پرداخت
/// </summary>
public class PaymentGatewayFactory
{
    private readonly IUnitOfWork _unitOfWork;

    public PaymentGatewayFactory(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    /// <summary>
    /// دریافت Provider درگاه
    /// </summary>
    public async Task<IPaymentGatewayProvider?> GetProviderAsync(string gatewayKey)
    {
        var gateway = await _unitOfWork.PaymentGateways.GetByKeyAsync(gatewayKey);
        if (gateway == null || !gateway.IsActive)
            return null;

        return CreateProvider(gateway);
    }

    /// <summary>
    /// دریافت Provider درگاه پیش‌فرض
    /// </summary>
    public async Task<IPaymentGatewayProvider?> GetDefaultProviderAsync()
    {
        var gateway = await _unitOfWork.PaymentGateways.GetDefaultAsync();
        if (gateway == null)
            return null;

        return CreateProvider(gateway);
    }

    private IPaymentGatewayProvider? CreateProvider(WebPaymentGateway gateway)
    {
        return gateway.Key switch
        {
            "ZarinPal" => new ZarinPalGatewayProvider(gateway.MerchantId ?? "", gateway.IsTestMode),
            "Test" => new TestGatewayProvider(),
            _ => null
        };
    }
}
