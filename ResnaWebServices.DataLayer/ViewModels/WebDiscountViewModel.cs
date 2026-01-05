using System.ComponentModel.DataAnnotations;

namespace ResnaWebServices.DataLayer.ViewModels;

/// <summary>
/// ویومدل تخفیف عمومی
/// </summary>
public class WebDiscountViewModel
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string NameEn { get; set; } = string.Empty;
    public string? Code { get; set; }
    public int DiscountTypeId { get; set; }
    public string DiscountTypeName { get; set; } = string.Empty;
    public decimal DiscountValue { get; set; }
    public decimal? MinPurchaseAmount { get; set; }
    public decimal? MaxDiscountAmount { get; set; }
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public int? MaxUsageCount { get; set; }
    public int UsageCount { get; set; }
    public int? MaxUsagePerUser { get; set; }
    public bool IsFirstPurchaseOnly { get; set; }
    public int Priority { get; set; }
    public string? Description { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedDate { get; set; }
    public DateTime? ModifiedDate { get; set; }
    public List<WebDiscountScopeViewModel> Scopes { get; set; } = new();

    /// <summary>
    /// نمایش مقدار تخفیف
    /// </summary>
    public string DiscountDisplay { get; set; } = string.Empty;

    /// <summary>
    /// وضعیت اعتبار
    /// </summary>
    public string StatusDisplay
    {
        get
        {
            if (!IsActive) return "غیرفعال";
            
            var now = DateTime.Now;
            if (StartDate.HasValue && StartDate > now) return "شروع نشده";
            if (EndDate.HasValue && EndDate < now) return "منقضی شده";
            if (MaxUsageCount.HasValue && UsageCount >= MaxUsageCount) return "تمام شده";
            
            return "فعال";
        }
    }

    /// <summary>
    /// کلاس CSS برای وضعیت
    /// </summary>
    public string StatusCssClass
    {
        get
        {
            return StatusDisplay switch
            {
                "فعال" => "success",
                "شروع نشده" => "warning",
                "منقضی شده" => "danger",
                "تمام شده" => "secondary",
                _ => "secondary"
            };
        }
    }

    /// <summary>
    /// نمایش تعداد استفاده
    /// </summary>
    public string UsageDisplay => MaxUsageCount.HasValue
        ? $"{UsageCount} از {MaxUsageCount}"
        : $"{UsageCount}";
}

/// <summary>
/// ویومدل محدوده تخفیف
/// </summary>
public class WebDiscountScopeViewModel
{
    public int Id { get; set; }
    public int DiscountId { get; set; }
    public int ScopeTypeId { get; set; }
    public string ScopeTypeName { get; set; } = string.Empty;
    public int? EntityId { get; set; }
    public string? EntityName { get; set; }
}

/// <summary>
/// ویومدل نوع محدوده تخفیف
/// </summary>
public class DiscountScopeTypeViewModel
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string NameEn { get; set; } = string.Empty;
    public string Key { get; set; } = string.Empty;
    public string? Description { get; set; }
    public bool IsActive { get; set; }
}

/// <summary>
/// DTO ایجاد تخفیف عمومی
/// </summary>
public class CreateDiscountDto
{
    [Required(ErrorMessage = "نام الزامی است")]
    [MaxLength(200, ErrorMessage = "نام نمی‌تواند بیشتر از 200 کاراکتر باشد")]
    public required string Name { get; set; }

    [Required(ErrorMessage = "نام انگلیسی الزامی است")]
    [MaxLength(200, ErrorMessage = "نام انگلیسی نمی‌تواند بیشتر از 200 کاراکتر باشد")]
    public required string NameEn { get; set; }

    [MaxLength(50, ErrorMessage = "کد تخفیف نمی‌تواند بیشتر از 50 کاراکتر باشد")]
    public string? Code { get; set; }

    [Required(ErrorMessage = "نوع تخفیف الزامی است")]
    public int DiscountTypeId { get; set; }

    [Required(ErrorMessage = "مقدار تخفیف الزامی است")]
    [Range(0.01, double.MaxValue, ErrorMessage = "مقدار تخفیف باید بزرگتر از صفر باشد")]
    public decimal DiscountValue { get; set; }

    [Range(0, double.MaxValue, ErrorMessage = "حداقل مبلغ خرید نمی‌تواند منفی باشد")]
    public decimal? MinPurchaseAmount { get; set; }

    [Range(0, double.MaxValue, ErrorMessage = "حداکثر مبلغ تخفیف نمی‌تواند منفی باشد")]
    public decimal? MaxDiscountAmount { get; set; }

    public DateTime? StartDate { get; set; }

    public DateTime? EndDate { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "حداکثر استفاده باید بزرگتر از صفر باشد")]
    public int? MaxUsageCount { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "حداکثر استفاده توسط هر کاربر باید بزرگتر از صفر باشد")]
    public int? MaxUsagePerUser { get; set; }

    public bool IsFirstPurchaseOnly { get; set; }

    public int Priority { get; set; }

    [MaxLength(500, ErrorMessage = "توضیحات نمی‌تواند بیشتر از 500 کاراکتر باشد")]
    public string? Description { get; set; }

    public bool IsActive { get; set; } = true;

    /// <summary>
    /// محدوده‌های اعمال تخفیف
    /// </summary>
    public List<CreateDiscountScopeDto> Scopes { get; set; } = new();
}

/// <summary>
/// DTO ویرایش تخفیف عمومی
/// </summary>
public class UpdateDiscountDto : CreateDiscountDto
{
    public int Id { get; set; }
}

/// <summary>
/// DTO ایجاد محدوده تخفیف
/// </summary>
public class CreateDiscountScopeDto
{
    [Required(ErrorMessage = "نوع محدوده الزامی است")]
    public int ScopeTypeId { get; set; }

    public int? EntityId { get; set; }
}

