using System.ComponentModel.DataAnnotations;
using ResnaWebServices.CommonLayer.Enums;

namespace ResnaWebServices.DataLayer.DTOs;

/// <summary>
/// DTO برای ویرایش کاربر
/// </summary>
public class UpdateUserDto
{
    public int Id { get; set; }

    [Required(ErrorMessage = "نام کاربری الزامی است")]
    [StringLength(50, MinimumLength = 3, ErrorMessage = "نام کاربری باید بین 3 تا 50 کاراکتر باشد")]
    public required string Username { get; set; }

    [Required(ErrorMessage = "ایمیل الزامی است")]
    [EmailAddress(ErrorMessage = "فرمت ایمیل نامعتبر است")]
    public required string Email { get; set; }

    [StringLength(50, ErrorMessage = "نام نباید بیشتر از 50 کاراکتر باشد")]
    public string? FirstName { get; set; }

    [StringLength(50, ErrorMessage = "نام خانوادگی نباید بیشتر از 50 کاراکتر باشد")]
    public string? LastName { get; set; }

    [Phone(ErrorMessage = "شماره تلفن نامعتبر است")]
    public string? PhoneNumber { get; set; }

    public UserStatus Status { get; set; }

    /// <summary>
    /// رمز عبور جدید (اختیاری)
    /// </summary>
    [StringLength(100, MinimumLength = 6, ErrorMessage = "رمز عبور باید حداقل 6 کاراکتر باشد")]
    [DataType(DataType.Password)]
    public string? NewPassword { get; set; }
}
