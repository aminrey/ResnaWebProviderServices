using System.ComponentModel.DataAnnotations;

namespace ResnaWebServices.DataLayer.DTOs;

/// <summary>
/// DTO برای ویرایش نقش
/// </summary>
public class UpdateRoleDto
{
    public int Id { get; set; }

    [Required(ErrorMessage = "نام نقش الزامی است")]
    [StringLength(50, MinimumLength = 2, ErrorMessage = "نام نقش باید بین 2 تا 50 کاراکتر باشد")]
    public required string Name { get; set; }

    [Required(ErrorMessage = "نام نمایشی الزامی است")]
    [StringLength(100, ErrorMessage = "نام نمایشی نباید بیشتر از 100 کاراکتر باشد")]
    public required string DisplayName { get; set; }

    [StringLength(500, ErrorMessage = "توضیحات نباید بیشتر از 500 کاراکتر باشد")]
    public string? Description { get; set; }
}
