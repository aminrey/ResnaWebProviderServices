using System.ComponentModel.DataAnnotations;

namespace ResnaWebServices.DataLayer.DTOs;

/// <summary>
/// DTO برای ویرایش گزینه ویژگی
/// </summary>
public class UpdateAttributeOptionDto
{
    public int Id { get; set; }

    [Required(ErrorMessage = "شناسه ویژگی الزامی است")]
    public int AttributeId { get; set; }

    [Required(ErrorMessage = "مقدار فارسی الزامی است")]
    [StringLength(200, ErrorMessage = "مقدار فارسی نباید بیشتر از 200 کاراکتر باشد")]
    public required string Value { get; set; }

    [Required(ErrorMessage = "مقدار انگلیسی الزامی است")]
    [StringLength(200, ErrorMessage = "مقدار انگلیسی نباید بیشتر از 200 کاراکتر باشد")]
    public required string ValueEn { get; set; }

    public int DisplayOrder { get; set; }

    public bool IsActive { get; set; }
}
