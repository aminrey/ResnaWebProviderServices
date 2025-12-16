using System.ComponentModel.DataAnnotations;

namespace ResnaWebServices.DataLayer.DTOs;

/// <summary>
/// DTO برای تخصیص نقش به کاربر
/// </summary>
public class AssignRoleDto
{
    [Required(ErrorMessage = "شناسه کاربر الزامی است")]
    public int UserId { get; set; }

    [Required(ErrorMessage = "لطفاً حداقل یک نقش انتخاب کنید")]
    public List<int> RoleIds { get; set; } = [];
}
