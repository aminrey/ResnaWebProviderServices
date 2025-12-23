using System.ComponentModel.DataAnnotations;

namespace ResnaWebServices.DataLayer.ViewModels;

/// <summary>
/// ویومدل تخفیف پلکانی
/// </summary>
public class WebPricingTierViewModel
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string NameEn { get; set; } = string.Empty;
    public int? WebProductId { get; set; }
    public string? ProductTitle { get; set; }
    public int? CategoryId { get; set; }
    public string? CategoryName { get; set; }
    public int TierTypeId { get; set; }
    public string TierTypeName { get; set; } = string.Empty;
    public int DiscountTypeId { get; set; }
    public string DiscountTypeName { get; set; } = string.Empty;
    public int MinValue { get; set; }
    public int? MaxValue { get; set; }
    public decimal DiscountValue { get; set; }
    public int Priority { get; set; }
    public string? Description { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedDate { get; set; }
    public DateTime? ModifiedDate { get; set; }

    /// <summary>
    /// نمایش بازه (مثلاً "3 تا 5 ماه")
    /// </summary>
    public string RangeDisplay => MaxValue.HasValue
        ? $"{MinValue} تا {MaxValue}"
        : $"{MinValue} و بیشتر";

    /// <summary>
    /// نمایش مقدار تخفیف (مثلاً "10%" یا "50,000 تومان")
    /// </summary>
    public string DiscountDisplay { get; set; } = string.Empty;
}

/// <summary>
/// ویومدل نوع تخفیف
/// </summary>
public class DiscountTypeViewModel
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string NameEn { get; set; } = string.Empty;
    public string Key { get; set; } = string.Empty;
    public string? Description { get; set; }
    public bool IsActive { get; set; }
}

/// <summary>
/// ویومدل نوع پله تخفیف
/// </summary>
public class PricingTierTypeViewModel
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string NameEn { get; set; } = string.Empty;
    public string Key { get; set; } = string.Empty;
    public string? Description { get; set; }
    public bool IsActive { get; set; }
}

/// <summary>
/// DTO ایجاد تخفیف پلکانی
/// </summary>
public class CreatePricingTierDto
{
    [Required(ErrorMessage = "نام الزامی است")]
    [MaxLength(200, ErrorMessage = "نام نمی‌تواند بیشتر از 200 کاراکتر باشد")]
    public required string Name { get; set; }

    [Required(ErrorMessage = "نام انگلیسی الزامی است")]
    [MaxLength(200, ErrorMessage = "نام انگلیسی نمی‌تواند بیشتر از 200 کاراکتر باشد")]
    public required string NameEn { get; set; }

    public int? WebProductId { get; set; }

    public int? CategoryId { get; set; }

    [Required(ErrorMessage = "نوع پله الزامی است")]
    public int TierTypeId { get; set; }

    [Required(ErrorMessage = "نوع تخفیف الزامی است")]
    public int DiscountTypeId { get; set; }

    [Required(ErrorMessage = "حداقل مقدار الزامی است")]
    [Range(1, int.MaxValue, ErrorMessage = "حداقل مقدار باید بزرگتر از صفر باشد")]
    public int MinValue { get; set; }

    public int? MaxValue { get; set; }

    [Required(ErrorMessage = "مقدار تخفیف الزامی است")]
    [Range(0.01, double.MaxValue, ErrorMessage = "مقدار تخفیف باید بزرگتر از صفر باشد")]
    public decimal DiscountValue { get; set; }

    public int Priority { get; set; }

    [MaxLength(500, ErrorMessage = "توضیحات نمی‌تواند بیشتر از 500 کاراکتر باشد")]
    public string? Description { get; set; }

    public bool IsActive { get; set; } = true;
}

/// <summary>
/// DTO ویرایش تخفیف پلکانی
/// </summary>
public class UpdatePricingTierDto : CreatePricingTierDto
{
    public int Id { get; set; }
}
