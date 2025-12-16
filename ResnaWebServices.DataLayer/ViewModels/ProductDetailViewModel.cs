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
    public string? SKU { get; set; }
    public string? ImagePath { get; set; }
    public bool IsFeatured { get; set; }

    /// <summary>
    /// نام محصول پایه
    /// </summary>
    public string? ProductName { get; set; }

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
    public string? ImageTitle { get; set; }
    public bool IsPrimary { get; set; }
    public int DisplayOrder { get; set; }
}
