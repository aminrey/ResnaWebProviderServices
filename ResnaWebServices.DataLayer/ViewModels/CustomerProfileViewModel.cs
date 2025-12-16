using ResnaWebServices.CommonLayer.Enums;
using ResnaWebServices.CommonLayer.PublicClasses;

namespace ResnaWebServices.DataLayer.ViewModels;

/// <summary>
/// ViewModel پروفایل مشتری
/// </summary>
public class CustomerProfileViewModel
{
    public int Id { get; set; }
    public int UserId { get; set; }
    
    // اطلاعات کاربر
    public string Username { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public string? PhoneNumber { get; set; }
    public UserStatus Status { get; set; }
    
    // اطلاعات پروفایل
    public string? NationalCode { get; set; }
    public string? Address { get; set; }
    public string? City { get; set; }
    public string? Province { get; set; }
    public string? PostalCode { get; set; }
    public DateTime? BirthDate { get; set; }
    public string? CompanyName { get; set; }
    public string? CompanyRegistrationNumber { get; set; }
    public string? EconomicCode { get; set; }
    public string? Notes { get; set; }
    
    public DateTime CreatedDate { get; set; }
    public DateTime? ModifiedDate { get; set; }
    
    public string FullName => $"{FirstName} {LastName}".Trim();
    public string BirthDatePersian => BirthDate?.ToPersianDate() ?? "-";
}
