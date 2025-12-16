using ResnaWebServices.CommonLayer.Entities;

namespace ResnaWebServices.DataLayer.Entities;

/// <summary>
/// نقشه ویژگی‌ها به محصولات پایه (تعیین می‌کند هر محصول چه ویژگی‌هایی می‌تواند داشته باشد)
/// </summary>
public class WebProductAttributeMap : BaseEntity
{
    /// <summary>
    /// شناسه محصول پایه
    /// </summary>
    public int WebProductId { get; set; }

    /// <summary>
    /// شناسه ویژگی
    /// </summary>
    public int AttributeId { get; set; }

    /// <summary>
    /// آیا این ویژگی برای این محصول اجباری است؟
    /// </summary>
    public bool IsRequired { get; set; }

    /// <summary>
    /// ترتیب نمایش
    /// </summary>
    public int DisplayOrder { get; set; }

    /// <summary>
    /// محصول پایه
    /// </summary>
    public virtual WebProduct WebProduct { get; set; } = null!;

    /// <summary>
    /// ویژگی
    /// </summary>
    public virtual WebProductAttribute Attribute { get; set; } = null!;
}
