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
