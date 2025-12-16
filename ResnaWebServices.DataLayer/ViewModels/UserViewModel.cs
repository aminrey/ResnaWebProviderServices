using ResnaWebServices.CommonLayer.Enums;

namespace ResnaWebServices.DataLayer.ViewModels;

/// <summary>
/// ViewModel برای نمایش کاربر
/// </summary>
public class UserViewModel
{
    public int Id { get; set; }
    public required string Username { get; set; }
    public required string Email { get; set; }
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public string? PhoneNumber { get; set; }
    public string? ProfileImage { get; set; }
    public UserStatus Status { get; set; }
    public CustomerType CustomerType { get; set; }
    public DateTime? LastLoginDate { get; set; }
    public DateTime CreatedDate { get; set; }

    /// <summary>
    /// نام کامل
    /// </summary>
    public string FullName => $"{FirstName} {LastName}".Trim();

    /// <summary>
    /// نقش‌های کاربر
    /// </summary>
    public List<string> Roles { get; set; } = [];

    /// <summary>
    /// وضعیت فارسی
    /// </summary>
    public string StatusText => Status switch
    {
        UserStatus.Active => "فعال",
        UserStatus.Inactive => "غیرفعال",
        UserStatus.Suspended => "معلق",
        UserStatus.Deleted => "حذف شده",
        _ => "نامشخص"
    };

    /// <summary>
    /// نوع کاربر فارسی
    /// </summary>
    public string CustomerTypeText => CustomerType switch
    {
        CustomerType.SystemUser => "کاربر سیستم",
        CustomerType.Customer => "مشتری",
        _ => "نامشخص"
    };
}
