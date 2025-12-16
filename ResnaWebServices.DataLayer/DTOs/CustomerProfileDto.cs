using System.ComponentModel.DataAnnotations;

namespace ResnaWebServices.DataLayer.DTOs;

/// <summary>
/// DTO ایجاد/ویرایش پروفایل مشتری
/// </summary>
public class CustomerProfileDto
{
    public int Id { get; set; }
    public int UserId { get; set; }

    [Display(Name = "کد ملی")]
    [StringLength(10, MinimumLength = 10, ErrorMessage = "کد ملی باید 10 رقم باشد")]
    public string? NationalCode { get; set; }

    [Display(Name = "آدرس کامل")]
    [StringLength(500, ErrorMessage = "آدرس نباید بیشتر از 500 کاراکتر باشد")]
    public string? Address { get; set; }

    [Display(Name = "شهر")]
    [StringLength(100, ErrorMessage = "شهر نباید بیشتر از 100 کاراکتر باشد")]
    public string? City { get; set; }

    [Display(Name = "استان")]
    [StringLength(100, ErrorMessage = "استان نباید بیشتر از 100 کاراکتر باشد")]
    public string? Province { get; set; }

    [Display(Name = "کد پستی")]
    [StringLength(10, ErrorMessage = "کد پستی باید 10 رقم باشد")]
    public string? PostalCode { get; set; }

    [Display(Name = "تاریخ تولد")]
    public DateTime? BirthDate { get; set; }

    [Display(Name = "نام شرکت")]
    [StringLength(200, ErrorMessage = "نام شرکت نباید بیشتر از 200 کاراکتر باشد")]
    public string? CompanyName { get; set; }

    [Display(Name = "شماره ثبت شرکت")]
    [StringLength(50, ErrorMessage = "شماره ثبت شرکت نباید بیشتر از 50 کاراکتر باشد")]
    public string? CompanyRegistrationNumber { get; set; }

    [Display(Name = "کد اقتصادی")]
    [StringLength(50, ErrorMessage = "کد اقتصادی نباید بیشتر از 50 کاراکتر باشد")]
    public string? EconomicCode { get; set; }

    [Display(Name = "توضیحات")]
    public string? Notes { get; set; }
}
