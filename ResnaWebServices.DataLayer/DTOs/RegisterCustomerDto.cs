using System.ComponentModel.DataAnnotations;

namespace ResnaWebServices.DataLayer.DTOs;

/// <summary>
/// DTO برای ثبت‌نام مشتری جدید
/// </summary>
public class RegisterCustomerDto
{
    [Required(ErrorMessage = "ایمیل الزامی است")]
    [EmailAddress(ErrorMessage = "فرمت ایمیل نامعتبر است")]
    [Display(Name = "ایمیل")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "نام الزامی است")]
    [StringLength(50, ErrorMessage = "نام نباید بیشتر از 50 کاراکتر باشد")]
    [Display(Name = "نام")]
    public string FirstName { get; set; } = string.Empty;

    [Required(ErrorMessage = "نام خانوادگی الزامی است")]
    [StringLength(50, ErrorMessage = "نام خانوادگی نباید بیشتر از 50 کاراکتر باشد")]
    [Display(Name = "نام خانوادگی")]
    public string LastName { get; set; } = string.Empty;

    [Required(ErrorMessage = "شماره همراه الزامی است")]
    [RegularExpression(@"^09[0-9]{9}$", ErrorMessage = "شماره همراه باید با 09 شروع شود و 11 رقم باشد")]
    [Display(Name = "شماره همراه")]
    public string PhoneNumber { get; set; } = string.Empty;

    [Required(ErrorMessage = "رمز عبور الزامی است")]
    [StringLength(100, MinimumLength = 6, ErrorMessage = "رمز عبور باید حداقل 6 کاراکتر باشد")]
    [DataType(DataType.Password)]
    [Display(Name = "رمز عبور")]
    public string Password { get; set; } = string.Empty;

    [Required(ErrorMessage = "تکرار رمز عبور الزامی است")]
    [Compare("Password", ErrorMessage = "رمز عبور و تکرار آن یکسان نیستند")]
    [DataType(DataType.Password)]
    [Display(Name = "تکرار رمز عبور")]
    public string ConfirmPassword { get; set; } = string.Empty;

    [Required(ErrorMessage = "پذیرش شرایط الزامی است")]
    [Range(typeof(bool), "true", "true", ErrorMessage = "برای ثبت‌نام باید شرایط استفاده از خدمات را بپذیرید")]
    [Display(Name = "موافقت با شرایط")]
    public bool AcceptTerms { get; set; }
}
