using System.ComponentModel.DataAnnotations;
using ResnaWebServices.CommonLayer.Enums;

namespace ResnaWebServices.DataLayer.DTOs;

/// <summary>
/// DTO برای ایجاد کاربر جدید
/// </summary>
public class CreateUserDto
{
    [Required(ErrorMessage = "نام کاربری الزامی است")]
    [StringLength(50, MinimumLength = 3, ErrorMessage = "نام کاربری باید بین 3 تا 50 کاراکتر باشد")]
    public required string Username { get; set; }

    [Required(ErrorMessage = "ایمیل الزامی است")]
    [EmailAddress(ErrorMessage = "فرمت ایمیل نامعتبر است")]
    public required string Email { get; set; }

    [Required(ErrorMessage = "رمز عبور الزامی است")]
    [StringLength(100, MinimumLength = 6, ErrorMessage = "رمز عبور باید حداقل 6 کاراکتر باشد")]
    [DataType(DataType.Password)]
    public required string Password { get; set; }

    [Compare("Password", ErrorMessage = "رمز عبور و تکرار آن یکسان نیستند")]
    [DataType(DataType.Password)]
    public required string ConfirmPassword { get; set; }

    [StringLength(50, ErrorMessage = "نام نباید بیشتر از 50 کاراکتر باشد")]
    public string? FirstName { get; set; }

    [StringLength(50, ErrorMessage = "نام خانوادگی نباید بیشتر از 50 کاراکتر باشد")]
    public string? LastName { get; set; }

    [Phone(ErrorMessage = "شماره تلفن نامعتبر است")]
    public string? PhoneNumber { get; set; }

    /// <summary>
    /// نوع کاربر
    /// </summary>
    public CustomerType CustomerType { get; set; } = CustomerType.SystemUser;

    /// <summary>
    /// شناسه‌های نقش‌های اولیه
    /// </summary>
    public List<int> RoleIds { get; set; } = [];
}
