using ResnaWebServices.CommonLayer.Entities;

namespace ResnaWebServices.DataLayer.Entities;

/// <summary>
/// مقادیر ویژگی‌های آیتم محصول
/// </summary>
public class WebProductItemAttributeValue : BaseEntity
{
    /// <summary>
    /// شناسه آیتم محصول
    /// </summary>
    public int ProductItemId { get; set; }

    /// <summary>
    /// شناسه ویژگی
    /// </summary>
    public int AttributeId { get; set; }

    /// <summary>
    /// شناسه گزینه انتخاب شده (برای Dropdown/Radio/Checkbox)
    /// </summary>
    public int? OptionId { get; set; }

    /// <summary>
    /// مقدار سفارشی (برای Text/Number)
    /// </summary>
    public string? CustomValue { get; set; }

    /// <summary>
    /// آیتم محصول
    /// </summary>
    public virtual WebProductItem ProductItem { get; set; } = null!;

    /// <summary>
    /// ویژگی
    /// </summary>
    public virtual WebProductAttribute Attribute { get; set; } = null!;

    /// <summary>
    /// گزینه انتخاب شده
    /// </summary>
    public virtual WebProductAttributeOption? Option { get; set; }
}
