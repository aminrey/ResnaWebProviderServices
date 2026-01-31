using System.ComponentModel.DataAnnotations;
using ResnaWebServices.CommonLayer.Enums;

namespace ResnaWebServices.DataLayer.DTOs;

/// <summary>
/// DTO برای ویرایش محصول پایه
/// </summary>
public class UpdateProductDto
{
    public int Id { get; set; }

    /// <summary>
    /// نوع محصول
    /// </summary>
    [Required(ErrorMessage = "نوع محصول الزامی است")]
    public ProductType ProductType { get; set; }

    [Required(ErrorMessage = "عنوان فارسی الزامی است")]
    [StringLength(200, ErrorMessage = "عنوان فارسی نباید بیشتر از 200 کاراکتر باشد")]
    public required string Title { get; set; }

    [Required(ErrorMessage = "عنوان انگلیسی الزامی است")]
    [StringLength(200, ErrorMessage = "عنوان انگلیسی نباید بیشتر از 200 کاراکتر باشد")]
    public required string TitleEn { get; set; }

    [Required(ErrorMessage = "Slug الزامی است")]
    [StringLength(200, ErrorMessage = "Slug نباید بیشتر از 200 کاراکتر باشد")]
    [RegularExpression(@"^[a-z0-9-]+$", ErrorMessage = "Slug فقط می‌تواند شامل حروف کوچک انگلیسی، اعداد و خط تیره باشد")]
    public required string Slug { get; set; }

    public string? Description { get; set; }

    public string? DescriptionEn { get; set; }

    public string? ImagePath { get; set; }

    public bool IsActive { get; set; }

    public int DisplayOrder { get; set; }
}
