using ResnaWebServices.CommonLayer.Enums;
using ResnaWebServices.CommonLayer.PublicClasses;

namespace ResnaWebServices.DataLayer.ViewModels;

/// <summary>
/// ViewModel برای نمایش محصول پایه
/// </summary>
public class WebProductViewModel
{
    public int Id { get; set; }
    public required string Title { get; set; }
    public required string TitleEn { get; set; }
    public required string Slug { get; set; }
    public string? Description { get; set; }
    public string? DescriptionEn { get; set; }
    public string? ImagePath { get; set; }
    public bool IsActive { get; set; }
    public int DisplayOrder { get; set; }
    public DateTime CreatedDate { get; set; }
    public DateTime? ModifiedDate { get; set; }

    /// <summary>
    /// تعداد آیتم‌های این محصول
    /// </summary>
    public int ItemsCount { get; set; }

    /// <summary>
    /// تعداد ویژگی‌های تعریف شده
    /// </summary>
    public int AttributesCount { get; set; }

    /// <summary>
    /// وضعیت فارسی
    /// </summary>
    public string StatusText => IsActive ? "فعال" : "غیرفعال";

    /// <summary>
    /// تاریخ فارسی
    /// </summary>
    public string CreatedDatePersian => CreatedDate.ToPersianDate();
}
