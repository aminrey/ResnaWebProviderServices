using ResnaWebServices.CommonLayer.Entities;
using ResnaWebServices.CommonLayer.Enums;

namespace ResnaWebServices.DataLayer.Entities;

/// <summary>
/// موجودیت کاربر
/// </summary>
public class User : BaseEntity
{
    /// <summary>
    /// نام کاربری
    /// </summary>
    public required string Username { get; set; }

    /// <summary>
    /// ایمیل
    /// </summary>
    public required string Email { get; set; }

    /// <summary>
    /// رمز عبور هش شده
    /// </summary>
    public required string PasswordHash { get; set; }

    /// <summary>
    /// نام
    /// </summary>
    public string? FirstName { get; set; }

    /// <summary>
    /// نام خانوادگی
    /// </summary>
    public string? LastName { get; set; }

    /// <summary>
    /// شماره تلفن
    /// </summary>
    public string? PhoneNumber { get; set; }

    /// <summary>
    /// تصویر پروفایل
    /// </summary>
    public string? ProfileImage { get; set; }

    /// <summary>
    /// وضعیت کاربر
    /// </summary>
    public UserStatus Status { get; set; } = UserStatus.Active;

    /// <summary>
    /// آخرین ورود
    /// </summary>
    public DateTime? LastLoginDate { get; set; }

    /// <summary>
    /// نوع کاربر (سیستمی یا مشتری)
    /// </summary>
    public CustomerType CustomerType { get; set; } = CustomerType.SystemUser;

    /// <summary>
    /// نقش‌های کاربر
    /// </summary>
    public virtual ICollection<UserRole> UserRoles { get; set; } = [];

    /// <summary>
    /// پروفایل مشتری (فقط برای CustomerType = 2)
    /// </summary>
    public virtual UserCustomerProfile? CustomerProfile { get; set; }

    /// <summary>
    /// نام کامل کاربر
    /// </summary>
    public string FullName => $"{FirstName} {LastName}".Trim();
}
