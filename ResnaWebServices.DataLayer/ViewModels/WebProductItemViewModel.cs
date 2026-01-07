using ResnaWebServices.CommonLayer.Enums;
using ResnaWebServices.CommonLayer.PublicClasses;

namespace ResnaWebServices.DataLayer.ViewModels;

/// <summary>
/// ViewModel برای نمایش آیتم محصول
/// </summary>
public class WebProductItemViewModel
{
    public int Id { get; set; }
    public int WebProductId { get; set; }
    public required string Title { get; set; }
    public required string TitleEn { get; set; }
    public required string Slug { get; set; }
    public string? Description { get; set; }
    public string? DescriptionEn { get; set; }
    public string? ShortDescription { get; set; }
    public string? SKU { get; set; }
    public int Stock { get; set; }
    public int? StockQuantity => Stock;
    
    /// <summary>
    /// مدت زمان (ماه)
    /// </summary>
    public int DurationMonths { get; set; }

    /// <summary>
    /// مدت زمان سرویس به روز
    /// </summary>
    public int ServiceDurationDays { get; set; }

    /// <summary>
    /// حالت فعال‌سازی سرویس
    /// </summary>
    public ServiceActivationMode ActivationMode { get; set; }

    /// <summary>
    /// تأخیر فعال‌سازی خودکار (دقیقه)
    /// </summary>
    public int AutoActivationDelayMinutes { get; set; }
    
    /// <summary>
    /// قیمت پایه ماهانه
    /// </summary>
    public decimal? BasePrice { get; set; }
    
    /// <summary>
    /// قیمت نهایی (بعد از تخفیف)
    /// </summary>
    public decimal? Price { get; set; }
    public string? Currency { get; set; }
    public string? ImagePath { get; set; }
    public string? ImageUrl => ImagePath;
    public bool IsActive { get; set; }
    public bool IsFeatured { get; set; }
    public int DisplayOrder { get; set; }
    public DateTime CreatedDate { get; set; }
    public DateTime? ModifiedDate { get; set; }

    /// <summary>
    /// نام محصول پایه
    /// </summary>
    public string? ProductName { get; set; }
    public string? ProductTitle => ProductName;

    /// <summary>
    /// ویژگی‌های این آیتم
    /// </summary>
    public List<ProductItemAttributeViewModel> Attributes { get; set; } = new();

    /// <summary>
    /// وضعیت فارسی
    /// </summary>
    public string StatusText => IsActive ? "فعال" : "غیرفعال";

    /// <summary>
    /// وضعیت ویژه
    /// </summary>
    public string FeaturedText => IsFeatured ? "بله" : "خیر";

    /// <summary>
    /// تاریخ فارسی
    /// </summary>
    public string CreatedDatePersian => CreatedDate.ToPersianDate();

    /// <summary>
    /// قیمت پایه نمایشی
    /// </summary>
    public string BasePriceDisplay => BasePrice.HasValue ? $"{BasePrice:N0} {Currency ?? "تومان"}" : "تعیین نشده";

    /// <summary>
    /// قیمت نهایی نمایشی
    /// </summary>
    public string PriceDisplay => Price.HasValue ? $"{Price:N0} {Currency ?? "تومان"}" : "تعیین نشده";
    
    /// <summary>
    /// قیمت نهایی نمایشی (Alias)
    /// </summary>
    public string FinalPriceDisplay => PriceDisplay;
    
    /// <summary>
    /// آیا تخفیف دارد
    /// </summary>
    public bool HasDiscount => BasePrice.HasValue && Price.HasValue && BasePrice > Price;
    
    /// <summary>
    /// درصد تخفیف
    /// </summary>
    public decimal DiscountPercent => HasDiscount && BasePrice > 0 
        ? Math.Round((BasePrice.Value - Price!.Value) / BasePrice.Value * 100, 1) 
        : 0;

    /// <summary>
    /// نمایش حالت فعال‌سازی
    /// </summary>
    public string ActivationModeDisplay => ActivationMode == ServiceActivationMode.Auto ? "خودکار" : "دستی";

    /// <summary>
    /// مراحل تأیید مورد نیاز
    /// </summary>
    public OrderApprovalSteps RequiredApprovalSteps { get; set; }

    /// <summary>
    /// نمایش مراحل تأیید مورد نیاز
    /// </summary>
    public string RequiredApprovalStepsDisplay
    {
        get
        {
            if (ActivationMode == ServiceActivationMode.Auto) return "-";
            if (RequiredApprovalSteps == OrderApprovalSteps.None) return "بدون نیاز به تأیید";

            var steps = new List<string>();
            if (RequiredApprovalSteps.HasFlag(OrderApprovalSteps.Accounting)) steps.Add("حسابداری");
            if (RequiredApprovalSteps.HasFlag(OrderApprovalSteps.DocumentReview)) steps.Add("بررسی مدارک");
            if (RequiredApprovalSteps.HasFlag(OrderApprovalSteps.TechnicalManager)) steps.Add("مدیر فنی");
            if (RequiredApprovalSteps.HasFlag(OrderApprovalSteps.Delivery)) steps.Add("تحویل");
            if (RequiredApprovalSteps.HasFlag(OrderApprovalSteps.Supervisor)) steps.Add("ناظر");

            return string.Join(" → ", steps);
        }
    }

    /// <summary>
    /// نمایش تأخیر فعال‌سازی
    /// </summary>
    public string ActivationDelayDisplay
    {
        get
        {
            if (ActivationMode != ServiceActivationMode.Auto) return "-";
            if (AutoActivationDelayMinutes == 0) return "فوری";
            
            var days = AutoActivationDelayMinutes / 1440;
            var hours = (AutoActivationDelayMinutes % 1440) / 60;
            var minutes = AutoActivationDelayMinutes % 60;

            var parts = new List<string>();
            if (days > 0) parts.Add($"{days} روز");
            if (hours > 0) parts.Add($"{hours} ساعت");
            if (minutes > 0) parts.Add($"{minutes} دقیقه");

            return string.Join(" و ", parts);
        }
    }

    /// <summary>
    /// نمایش مدت زمان سرویس
    /// </summary>
    public string ServiceDurationDisplay
    {
        get
        {
            if (ServiceDurationDays >= 365 && ServiceDurationDays % 365 == 0)
                return $"{ServiceDurationDays / 365} سال";
            if (ServiceDurationDays >= 30 && ServiceDurationDays % 30 == 0)
                return $"{ServiceDurationDays / 30} ماه";
            return $"{ServiceDurationDays} روز";
        }
    }
}

/// <summary>
/// ViewModel برای نمایش ویژگی‌های آیتم
/// </summary>
public class ProductItemAttributeViewModel
{
    public int AttributeId { get; set; }
    public required string AttributeName { get; set; }
    public required string AttributeNameEn { get; set; }
    public string? Value { get; set; }
    public string? ValueEn { get; set; }
}
