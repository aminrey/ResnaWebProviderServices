namespace ResnaWebServices.DataLayer.ViewModels;

/// <summary>
/// ViewModel برای نمایش جزئیات کامل محصول (برای مشتریان)
/// </summary>
public class ProductDetailViewModel
{
    public int Id { get; set; }
    public int WebProductId { get; set; }
    public required string Title { get; set; }
    public required string TitleEn { get; set; }
    public string? Description { get; set; }
    public string? DescriptionEn { get; set; }
    public string? ShortDescription { get; set; }
    public string? SKU { get; set; }
    public string? ImagePath { get; set; }
    public string? ImageUrl => ImagePath;
    public bool IsFeatured { get; set; }
    
    /// <summary>
    /// مدت زمان (ماه)
    /// </summary>
    public int DurationMonths { get; set; }

    /// <summary>
    /// قیمت پایه
    /// </summary>
    public decimal BasePrice { get; set; }

    /// <summary>
    /// قیمت نهایی
    /// </summary>
    public decimal FinalPrice { get; set; }

    /// <summary>
    /// آیا تخفیف دارد
    /// </summary>
    public bool HasDiscount => FinalPrice < BasePrice;

    /// <summary>
    /// درصد تخفیف
    /// </summary>
    public int DiscountPercent => BasePrice > 0 ? (int)((BasePrice - FinalPrice) / BasePrice * 100) : 0;

    /// <summary>
    /// نمایش قیمت پایه
    /// </summary>
    public string BasePriceDisplay => BasePrice.ToString("N0") + " تومان";

    /// <summary>
    /// نمایش قیمت نهایی
    /// </summary>
    public string FinalPriceDisplay => FinalPrice.ToString("N0") + " تومان";

    /// <summary>
    /// موجودی
    /// </summary>
    public int? StockQuantity { get; set; }

    /// <summary>
    /// نام محصول پایه
    /// </summary>
    public string? ProductName { get; set; }
    public string? ProductTitle => ProductName;

    /// <summary>
    /// ویژگی‌های این محصول
    /// </summary>
    public List<ProductItemAttributeViewModel> Attributes { get; set; } = new();

    /// <summary>
    /// تصاویر گالری
    /// </summary>
    public List<ProductImageViewModel> Images { get; set; } = new();

    /// <summary>
    /// محصولات مشابه
    /// </summary>
    public List<WebProductItemViewModel> RelatedProducts { get; set; } = new();
}

/// <summary>
/// ViewModel برای نمایش تصاویر محصول
/// </summary>
public class ProductImageViewModel
{
    public int Id { get; set; }
    public required string ImagePath { get; set; }
    public string? ImageUrl => ImagePath;
    public string? ImageTitle { get; set; }
    public string? Title => ImageTitle;
    public bool IsPrimary { get; set; }
    public int DisplayOrder { get; set; }
}
