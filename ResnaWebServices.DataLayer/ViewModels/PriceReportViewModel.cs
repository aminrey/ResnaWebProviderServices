using System.ComponentModel.DataAnnotations;

namespace ResnaWebServices.DataLayer.ViewModels;

/// <summary>
/// ویومدل گزارش قیمت‌ها
/// </summary>
public class PriceReportViewModel
{
    /// <summary>
    /// لیست آیتم‌ها با قیمت‌ها
    /// </summary>
    public List<PriceReportItemViewModel> Items { get; set; } = new();

    /// <summary>
    /// فیلترهای اعمال شده
    /// </summary>
    public PriceReportFilterViewModel Filter { get; set; } = new();

    /// <summary>
    /// آمار کلی
    /// </summary>
    public PriceReportSummaryViewModel Summary { get; set; } = new();
}

/// <summary>
/// ویومدل هر آیتم در گزارش قیمت
/// </summary>
public class PriceReportItemViewModel
{
    public int ProductItemId { get; set; }
    public int ProductId { get; set; }
    
    /// <summary>
    /// نام آیتم محصول
    /// </summary>
    public string ItemTitle { get; set; } = string.Empty;
    
    /// <summary>
    /// نام آیتم محصول انگلیسی
    /// </summary>
    public string ItemTitleEn { get; set; } = string.Empty;
    
    /// <summary>
    /// نام محصول پایه
    /// </summary>
    public string ProductTitle { get; set; } = string.Empty;
    
    /// <summary>
    /// نام دسته‌بندی
    /// </summary>
    public string? CategoryName { get; set; }
    
    /// <summary>
    /// کد SKU
    /// </summary>
    public string? SKU { get; set; }
    
    /// <summary>
    /// قیمت پایه (ماهانه)
    /// </summary>
    public decimal BasePrice { get; set; }
    
    /// <summary>
    /// واحد پول
    /// </summary>
    public string Currency { get; set; } = "تومان";
    
    /// <summary>
    /// وضعیت فعال
    /// </summary>
    public bool IsActive { get; set; }
    
    /// <summary>
    /// قیمت‌های محاسبه شده برای بازه‌های مختلف
    /// </summary>
    public List<PriceTierCalculationViewModel> TierPrices { get; set; } = new();
    
    /// <summary>
    /// حداکثر درصد تخفیف
    /// </summary>
    public decimal MaxDiscountPercent { get; set; }
    
    /// <summary>
    /// تعداد تخفیف‌های پلکانی فعال
    /// </summary>
    public int ActiveTiersCount { get; set; }
    
    /// <summary>
    /// نمایش قیمت پایه با فرمت
    /// </summary>
    public string BasePriceDisplay => $"{BasePrice:N0} {Currency}";
    
    /// <summary>
    /// نمایش حداکثر تخفیف
    /// </summary>
    public string MaxDiscountDisplay => $"{MaxDiscountPercent:N1}%";
}

/// <summary>
/// ویومدل محاسبه قیمت برای هر بازه
/// </summary>
public class PriceTierCalculationViewModel
{
    /// <summary>
    /// تعداد ماه/واحد
    /// </summary>
    public int Duration { get; set; }
    
    /// <summary>
    /// برچسب نمایشی (مثلاً "3 ماهه")
    /// </summary>
    public string Label { get; set; } = string.Empty;
    
    /// <summary>
    /// قیمت کل بدون تخفیف
    /// </summary>
    public decimal OriginalTotal { get; set; }
    
    /// <summary>
    /// درصد تخفیف
    /// </summary>
    public decimal DiscountPercent { get; set; }
    
    /// <summary>
    /// مبلغ تخفیف
    /// </summary>
    public decimal DiscountAmount { get; set; }
    
    /// <summary>
    /// قیمت نهایی
    /// </summary>
    public decimal FinalPrice { get; set; }
    
    /// <summary>
    /// قیمت ماهانه پس از تخفیف
    /// </summary>
    public decimal MonthlyPrice { get; set; }
    
    /// <summary>
    /// نام تخفیف اعمال شده
    /// </summary>
    public string? AppliedTierName { get; set; }
    
    /// <summary>
    /// نمایش قیمت اصلی
    /// </summary>
    public string OriginalTotalDisplay => $"{OriginalTotal:N0}";
    
    /// <summary>
    /// نمایش قیمت نهایی
    /// </summary>
    public string FinalPriceDisplay => $"{FinalPrice:N0}";
    
    /// <summary>
    /// نمایش تخفیف
    /// </summary>
    public string DiscountDisplay => DiscountPercent > 0 ? $"{DiscountPercent:N1}%" : "-";
    
    /// <summary>
    /// آیا تخفیف دارد
    /// </summary>
    public bool HasDiscount => DiscountPercent > 0;
}

/// <summary>
/// ویومدل فیلترهای گزارش
/// </summary>
public class PriceReportFilterViewModel
{
    /// <summary>
    /// فیلتر محصول پایه
    /// </summary>
    public int? ProductId { get; set; }
    
    /// <summary>
    /// فیلتر دسته‌بندی
    /// </summary>
    public int? CategoryId { get; set; }
    
    /// <summary>
    /// فیلتر وضعیت
    /// </summary>
    public bool? IsActive { get; set; }
    
    /// <summary>
    /// فیلتر فقط آیتم‌های دارای تخفیف
    /// </summary>
    public bool OnlyWithDiscount { get; set; }
    
    /// <summary>
    /// جستجو در نام
    /// </summary>
    public string? SearchTerm { get; set; }
}

/// <summary>
/// ویومدل خلاصه گزارش
/// </summary>
public class PriceReportSummaryViewModel
{
    /// <summary>
    /// تعداد کل آیتم‌ها
    /// </summary>
    public int TotalItems { get; set; }
    
    /// <summary>
    /// تعداد آیتم‌های فعال
    /// </summary>
    public int ActiveItems { get; set; }
    
    /// <summary>
    /// تعداد آیتم‌های دارای تخفیف
    /// </summary>
    public int ItemsWithDiscount { get; set; }
    
    /// <summary>
    /// میانگین درصد تخفیف
    /// </summary>
    public decimal AverageDiscountPercent { get; set; }
    
    /// <summary>
    /// بیشترین تخفیف
    /// </summary>
    public decimal MaxDiscountPercent { get; set; }
    
    /// <summary>
    /// تعداد تخفیف‌های پلکانی فعال
    /// </summary>
    public int ActivePricingTiers { get; set; }
    
    /// <summary>
    /// تعداد کدهای تخفیف فعال
    /// </summary>
    public int ActiveDiscountCodes { get; set; }
}
