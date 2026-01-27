using System.ComponentModel.DataAnnotations;
using ResnaWebServices.CommonLayer.Enums;

namespace ResnaWebServices.DataLayer.DTOs;

/// <summary>
/// DTO برای ویرایش آیتم محصول
/// </summary>
public class UpdateProductItemDto
{
    public int Id { get; set; }

    [Required(ErrorMessage = "محصول پایه الزامی است")]
    public int WebProductId { get; set; }

    [Required(ErrorMessage = "عنوان فارسی الزامی است")]
    [StringLength(300, ErrorMessage = "عنوان فارسی نباید بیشتر از 300 کاراکتر باشد")]
    public required string Title { get; set; }

    [Required(ErrorMessage = "عنوان انگلیسی الزامی است")]
    [StringLength(300, ErrorMessage = "عنوان انگلیسی نباید بیشتر از 300 کاراکتر باشد")]
    public required string TitleEn { get; set; }

    [Required(ErrorMessage = "Slug الزامی است")]
    [StringLength(300, ErrorMessage = "Slug نباید بیشتر از 300 کاراکتر باشد")]
    [RegularExpression(@"^[a-z0-9-]+$", ErrorMessage = "Slug فقط می‌تواند شامل حروف کوچک انگلیسی، اعداد و خط تیره باشد")]
    public required string Slug { get; set; }

    public string? Description { get; set; }

    public string? DescriptionEn { get; set; }

    [StringLength(50, ErrorMessage = "SKU نباید بیشتر از 50 کاراکتر باشد")]
    public string? SKU { get; set; }

    [Range(0, int.MaxValue, ErrorMessage = "موجودی باید عدد مثبت باشد")]
    public int Stock { get; set; }

    /// <summary>
    /// قیمت پایه ماهانه (قبل از تخفیف)
    /// </summary>
    [Range(0, double.MaxValue, ErrorMessage = "قیمت پایه باید عدد مثبت باشد")]
    [Display(Name = "قیمت پایه ماهانه")]
    public decimal? BasePrice { get; set; }

    /// <summary>
    /// مدت زمان اشتراک (ماه) - برای سازگاری با سیستم قبلی
    /// </summary>
    [Range(1, 120, ErrorMessage = "مدت زمان باید بین 1 تا 120 ماه باشد")]
    [Display(Name = "مدت زمان (ماه)")]
    public int DurationMonths { get; set; } = 1;

    /// <summary>
    /// مدت زمان سرویس به روز
    /// </summary>
    [Range(1, 3650, ErrorMessage = "مدت زمان باید بین 1 تا 3650 روز باشد")]
    [Display(Name = "مدت زمان سرویس (روز)")]
    public int ServiceDurationDays { get; set; } = 30;

    /// <summary>
    /// حالت فعال‌سازی سرویس (دستی/خودکار)
    /// </summary>
    [Display(Name = "حالت فعال‌سازی")]
    public ServiceActivationMode ActivationMode { get; set; } = ServiceActivationMode.Manual;

    /// <summary>
    /// تأخیر فعال‌سازی خودکار (دقیقه) - 0 یعنی فوری
    /// </summary>
    [Range(0, 525600, ErrorMessage = "تأخیر باید بین 0 تا 525600 دقیقه (یک سال) باشد")]
    [Display(Name = "تأخیر فعال‌سازی (دقیقه)")]
    public int AutoActivationDelayMinutes { get; set; } = 0;

    /// <summary>
    /// مراحل تأیید مورد نیاز برای حالت دستی (Flags)
    /// </summary>
    [Display(Name = "مراحل تأیید مورد نیاز")]
    public OrderApprovalSteps RequiredApprovalSteps { get; set; } = OrderApprovalSteps.None;

    /// <summary>
    /// قیمت نهایی (بعد از تخفیف - محاسبه خودکار)
    /// </summary>
    [Range(0, double.MaxValue, ErrorMessage = "قیمت باید عدد مثبت باشد")]
    public decimal? Price { get; set; }

    [StringLength(10, ErrorMessage = "واحد پول نباید بیشتر از 10 کاراکتر باشد")]
    public string? Currency { get; set; }

    public string? ImagePath { get; set; }

    public bool IsActive { get; set; }

    public bool IsFeatured { get; set; }

    public int DisplayOrder { get; set; }

    /// <summary>
    /// مقادیر ویژگی‌ها (Dictionary: AttributeId => OptionId یا CustomValue)
    /// </summary>
    public Dictionary<int, string>? AttributeValues { get; set; }

    /// <summary>
    /// شناسه پنل‌های سرویس انتخاب شده
    /// </summary>
    public List<int>? SelectedServicePanelIds { get; set; }
}
