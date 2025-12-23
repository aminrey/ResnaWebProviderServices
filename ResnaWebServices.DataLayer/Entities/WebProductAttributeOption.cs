using ResnaWebServices.CommonLayer.Entities;

namespace ResnaWebServices.DataLayer.Entities;

/// <summary>
/// موجودیت گزینه‌های ویژگی
/// </summary>
public class WebProductAttributeOption : BaseEntity
{
    /// <summary>
    /// شناسه ویژگی
    /// </summary>
    public int AttributeId { get; set; }

    /// <summary>
    /// مقدار فارسی
    /// </summary>
    public required string Value { get; set; }

    /// <summary>
    /// مقدار انگلیسی
    /// </summary>
    public required string ValueEn { get; set; }

    /// <summary>
    /// ترتیب نمایش
    /// </summary>
    public int DisplayOrder { get; set; }

    /// <summary>
    /// مقدار عددی (برای محاسبات - مثلاً مدت زمان به ماه)
    /// </summary>
    public int? NumericValue { get; set; }

    /// <summary>
    /// آیا فعال است؟
    /// </summary>
    public bool IsActive { get; set; } = true;

    /// <summary>
    /// ویژگی مربوطه
    /// </summary>
    public virtual WebProductAttribute Attribute { get; set; } = null!;
}
