using ResnaWebServices.DataLayer.Interfaces;
using ResnaWebServices.DataLayer.ViewModels;
using ResnaWebServices.DataLayer.Entities;

namespace ResnaWebServices.DataLayer.Services;

/// <summary>
/// اینترفیس سرویس گزارش قیمت
/// </summary>
public interface IPriceReportService
{
    /// <summary>
    /// دریافت گزارش کامل قیمت‌ها
    /// </summary>
    Task<PriceReportViewModel> GetPriceReportAsync(PriceReportFilterViewModel filter);
    
    /// <summary>
    /// دریافت خلاصه گزارش
    /// </summary>
    Task<PriceReportSummaryViewModel> GetSummaryAsync();
    
    /// <summary>
    /// محاسبه قیمت برای یک آیتم با تمام بازه‌ها
    /// </summary>
    Task<PriceReportItemViewModel> CalculateItemPricesAsync(int productItemId);
}

/// <summary>
/// سرویس گزارش قیمت
/// </summary>
public class PriceReportService : IPriceReportService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IPricingService _pricingService;
    
    // بازه‌های زمانی پیش‌فرض برای محاسبه (ماه)
    private readonly int[] _defaultDurations = { 1, 3, 6, 12 };

    public PriceReportService(IUnitOfWork unitOfWork, IPricingService pricingService)
    {
        _unitOfWork = unitOfWork;
        _pricingService = pricingService;
    }

    /// <summary>
    /// دریافت گزارش کامل قیمت‌ها
    /// </summary>
    public async Task<PriceReportViewModel> GetPriceReportAsync(PriceReportFilterViewModel filter)
    {
        var report = new PriceReportViewModel
        {
            Filter = filter
        };

        // دریافت آیتم‌های محصول فعال
        var productItems = await _unitOfWork.ProductItems.GetActiveItemsAsync();
        
        // تبدیل به لیست برای فیلتر کردن
        var itemsList = productItems.ToList();

        // فیلتر محصول پایه
        if (filter.ProductId.HasValue)
        {
            itemsList = itemsList.Where(x => x.WebProductId == filter.ProductId.Value).ToList();
        }

        // فیلتر دسته‌بندی
        if (filter.CategoryId.HasValue)
        {
            itemsList = itemsList.Where(x => x.WebProduct != null && x.WebProduct.CategoryId == filter.CategoryId.Value).ToList();
        }

        // فیلتر وضعیت
        if (filter.IsActive.HasValue)
        {
            itemsList = itemsList.Where(x => x.IsActive == filter.IsActive.Value).ToList();
        }

        // فیلتر جستجو
        if (!string.IsNullOrWhiteSpace(filter.SearchTerm))
        {
            var searchTerm = filter.SearchTerm.ToLower();
            itemsList = itemsList.Where(x => 
                x.Title.ToLower().Contains(searchTerm) ||
                x.TitleEn.ToLower().Contains(searchTerm) ||
                (x.SKU != null && x.SKU.ToLower().Contains(searchTerm))).ToList();
        }

        // محاسبه قیمت‌ها برای هر آیتم
        foreach (var item in itemsList)
        {
            var reportItem = await CalculateItemPricesInternalAsync(item);
            
            // فیلتر فقط آیتم‌های دارای تخفیف
            if (filter.OnlyWithDiscount && reportItem.MaxDiscountPercent == 0)
                continue;
                
            report.Items.Add(reportItem);
        }

        // محاسبه خلاصه
        report.Summary = await CalculateSummaryAsync(report.Items);

        return report;
    }

    /// <summary>
    /// دریافت خلاصه گزارش
    /// </summary>
    public async Task<PriceReportSummaryViewModel> GetSummaryAsync()
    {
        var summary = new PriceReportSummaryViewModel();

        // تعداد آیتم‌ها
        var allItems = await _unitOfWork.ProductItems.GetAllAsync();
        var itemsList = allItems.ToList();
        summary.TotalItems = itemsList.Count;
        summary.ActiveItems = itemsList.Count(x => x.IsActive);

        // تخفیف‌های پلکانی فعال
        var pricingTiers = await _unitOfWork.PricingTiers.GetActiveAsync();
        summary.ActivePricingTiers = pricingTiers.Count();

        // کدهای تخفیف فعال
        var discounts = await _unitOfWork.Discounts.GetActiveAsync();
        summary.ActiveDiscountCodes = discounts.Count();

        // محاسبه آیتم‌های دارای تخفیف و میانگین
        var itemsWithDiscount = 0;
        var totalDiscountPercent = 0m;
        var maxDiscount = 0m;

        foreach (var item in itemsList.Where(x => x.IsActive))
        {
            var basePrice = item.BasePrice ?? 0;
            if (basePrice == 0) continue;
            
            // محاسبه برای 12 ماه (معمولاً بیشترین تخفیف)
            var result = await _pricingService.CalculateProductItemPriceAsync(basePrice, item.WebProductId, 12);
            if (result.DiscountPercent > 0)
            {
                itemsWithDiscount++;
                totalDiscountPercent += result.DiscountPercent;
                if (result.DiscountPercent > maxDiscount)
                    maxDiscount = result.DiscountPercent;
            }
        }

        summary.ItemsWithDiscount = itemsWithDiscount;
        summary.AverageDiscountPercent = itemsWithDiscount > 0 
            ? totalDiscountPercent / itemsWithDiscount 
            : 0;
        summary.MaxDiscountPercent = maxDiscount;

        return summary;
    }

    /// <summary>
    /// محاسبه قیمت برای یک آیتم با تمام بازه‌ها
    /// </summary>
    public async Task<PriceReportItemViewModel> CalculateItemPricesAsync(int productItemId)
    {
        var item = await _unitOfWork.ProductItems.GetWithDetailsAsync(productItemId);
        if (item == null)
            throw new ArgumentException("آیتم محصول یافت نشد", nameof(productItemId));

        return await CalculateItemPricesInternalAsync(item);
    }

    /// <summary>
    /// محاسبه داخلی قیمت‌ها
    /// </summary>
    private async Task<PriceReportItemViewModel> CalculateItemPricesInternalAsync(WebProductItem item)
    {
        var basePrice = item.BasePrice ?? 0;
        
        var reportItem = new PriceReportItemViewModel
        {
            ProductItemId = item.Id,
            ProductId = item.WebProductId,
            ItemTitle = item.Title,
            ItemTitleEn = item.TitleEn,
            ProductTitle = item.WebProduct?.Title ?? "",
            CategoryName = item.WebProduct?.Category?.Name,
            SKU = item.SKU,
            BasePrice = basePrice,
            Currency = item.Currency ?? "تومان",
            IsActive = item.IsActive
        };

        // محاسبه قیمت برای هر بازه
        var maxDiscount = 0m;
        var activeTiers = 0;

        foreach (var duration in _defaultDurations)
        {
            var result = await _pricingService.CalculateProductItemPriceAsync(basePrice, item.WebProductId, duration);
            
            var tierCalc = new PriceTierCalculationViewModel
            {
                Duration = duration,
                Label = GetDurationLabel(duration),
                OriginalTotal = result.OriginalPrice,
                DiscountPercent = result.DiscountPercent,
                DiscountAmount = result.DiscountAmount,
                FinalPrice = result.FinalPrice,
                MonthlyPrice = duration > 0 ? result.FinalPrice / duration : result.FinalPrice,
                AppliedTierName = result.AppliedDiscounts.FirstOrDefault()
            };
            
            reportItem.TierPrices.Add(tierCalc);
            
            if (result.DiscountPercent > maxDiscount)
                maxDiscount = result.DiscountPercent;
                
            if (result.DiscountPercent > 0)
                activeTiers++;
        }

        reportItem.MaxDiscountPercent = maxDiscount;
        reportItem.ActiveTiersCount = activeTiers;

        return reportItem;
    }

    /// <summary>
    /// محاسبه خلاصه از لیست آیتم‌ها
    /// </summary>
    private async Task<PriceReportSummaryViewModel> CalculateSummaryAsync(List<PriceReportItemViewModel> items)
    {
        var summary = new PriceReportSummaryViewModel
        {
            TotalItems = items.Count,
            ActiveItems = items.Count(x => x.IsActive),
            ItemsWithDiscount = items.Count(x => x.MaxDiscountPercent > 0),
            MaxDiscountPercent = items.Any() ? items.Max(x => x.MaxDiscountPercent) : 0,
            AverageDiscountPercent = items.Where(x => x.MaxDiscountPercent > 0).Any()
                ? items.Where(x => x.MaxDiscountPercent > 0).Average(x => x.MaxDiscountPercent)
                : 0
        };

        // تخفیف‌های پلکانی فعال
        var pricingTiers = await _unitOfWork.PricingTiers.GetActiveAsync();
        summary.ActivePricingTiers = pricingTiers.Count();

        // کدهای تخفیف فعال
        var discounts = await _unitOfWork.Discounts.GetActiveAsync();
        summary.ActiveDiscountCodes = discounts.Count();

        return summary;
    }

    /// <summary>
    /// دریافت برچسب بازه زمانی
    /// </summary>
    private string GetDurationLabel(int duration)
    {
        return duration switch
        {
            1 => "۱ ماهه",
            3 => "۳ ماهه",
            6 => "۶ ماهه",
            12 => "۱۲ ماهه (سالانه)",
            _ => $"{duration} ماهه"
        };
    }
}
