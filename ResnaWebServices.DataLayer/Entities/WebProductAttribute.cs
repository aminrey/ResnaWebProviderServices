using ResnaWebServices.CommonLayer.Entities;
using ResnaWebServices.CommonLayer.Enums;

namespace ResnaWebServices.DataLayer.Entities;

/// <summary>
/// موجودیت ویژگی پایه محصول
/// </summary>
public class WebProductAttribute : BaseEntity
{
    /// <summary>
    /// نام فارسی
    /// </summary>
    public required string Name { get; set; }

    /// <summary>
    /// نام انگلیسی
    /// </summary>
    public required string NameEn { get; set; }

    /// <summary>
    /// نوع ویژگی (Dropdown, Radio, Checkbox, Text, Number)
    /// </summary>
    public ProductAttributeType AttributeType { get; set; }

    /// <summary>
    /// آیا اجباری است؟
    /// </summary>
    public bool IsRequired { get; set; }

    /// <summary>
    /// ترتیب نمایش
    /// </summary>
    public int DisplayOrder { get; set; }

    /// <summary>
    /// گزینه‌های این ویژگی
    /// </summary>
    public virtual ICollection<WebProductAttributeOption> Options { get; set; } = new List<WebProductAttributeOption>();

    /// <summary>
    /// نقشه‌های محصولاتی که این ویژگی دارند
    /// </summary>
    public virtual ICollection<WebProductAttributeMap> AttributeMaps { get; set; } = new List<WebProductAttributeMap>();
}
