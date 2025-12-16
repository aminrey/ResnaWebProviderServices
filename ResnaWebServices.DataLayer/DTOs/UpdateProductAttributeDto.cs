using System.ComponentModel.DataAnnotations;
using ResnaWebServices.CommonLayer.Enums;

namespace ResnaWebServices.DataLayer.DTOs;

/// <summary>
/// DTO برای ویرایش ویژگی محصول
/// </summary>
public class UpdateProductAttributeDto
{
    public int Id { get; set; }

    [Required(ErrorMessage = "نام فارسی الزامی است")]
    [StringLength(100, ErrorMessage = "نام فارسی نباید بیشتر از 100 کاراکتر باشد")]
    public required string Name { get; set; }

    [Required(ErrorMessage = "نام انگلیسی الزامی است")]
    [StringLength(100, ErrorMessage = "نام انگلیسی نباید بیشتر از 100 کاراکتر باشد")]
    public required string NameEn { get; set; }

    [Required(ErrorMessage = "نوع ویژگی الزامی است")]
    public ProductAttributeType AttributeType { get; set; }

    public bool IsRequired { get; set; }

    public int DisplayOrder { get; set; }
}
