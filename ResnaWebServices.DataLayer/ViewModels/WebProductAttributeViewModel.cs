using ResnaWebServices.CommonLayer.Enums;
using ResnaWebServices.CommonLayer.PublicClasses;

namespace ResnaWebServices.DataLayer.ViewModels;

/// <summary>
/// ViewModel برای نمایش ویژگی محصول
/// </summary>
public class WebProductAttributeViewModel
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public required string NameEn { get; set; }
    public ProductAttributeType AttributeType { get; set; }
    public bool IsRequired { get; set; }
    public int DisplayOrder { get; set; }
    public DateTime CreatedDate { get; set; }

    /// <summary>
    /// تعداد گزینه‌ها
    /// </summary>
    public int OptionsCount { get; set; }

    /// <summary>
    /// گزینه‌های این ویژگی
    /// </summary>
    public List<AttributeOptionViewModel> Options { get; set; } = new();

    /// <summary>
    /// نوع ویژگی به فارسی
    /// </summary>
    public string AttributeTypeText => AttributeType switch
    {
        ProductAttributeType.Dropdown => "لیست کشویی",
        ProductAttributeType.Radio => "دکمه رادیویی",
        ProductAttributeType.Checkbox => "چک‌باکس",
        ProductAttributeType.Text => "متن",
        ProductAttributeType.Number => "عدد",
        _ => "نامشخص"
    };

    /// <summary>
    /// وضعیت اجباری
    /// </summary>
    public string RequiredText => IsRequired ? "بله" : "خیر";

    /// <summary>
    /// تاریخ فارسی
    /// </summary>
    public string CreatedDatePersian => CreatedDate.ToPersianDate();
}

/// <summary>
/// ViewModel برای نمایش گزینه ویژگی
/// </summary>
public class AttributeOptionViewModel
{
    public int Id { get; set; }
    public int AttributeId { get; set; }
    public required string Value { get; set; }
    public required string ValueEn { get; set; }
    public int DisplayOrder { get; set; }
    public bool IsActive { get; set; }

    /// <summary>
    /// وضعیت فارسی
    /// </summary>
    public string StatusText => IsActive ? "فعال" : "غیرفعال";
}
