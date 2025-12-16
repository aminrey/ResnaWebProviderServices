using ResnaWebServices.DataLayer.Entities;

namespace ResnaWebServices.DataLayer.Interfaces;

/// <summary>
/// اینترفیس ریپازیتوری کاربر
/// </summary>
public interface IUserRepository : IGenericRepository<User>
{
    /// <summary>
    /// دریافت کاربر با نام کاربری
    /// </summary>
    Task<User?> GetByUsernameAsync(string username);

    /// <summary>
    /// دریافت کاربر با ایمیل
    /// </summary>
    Task<User?> GetByEmailAsync(string email);

    /// <summary>
    /// دریافت کاربر با نقش‌ها
    /// </summary>
    Task<User?> GetWithRolesAsync(int userId);

    /// <summary>
    /// دریافت کاربران فعال
    /// </summary>
    Task<IEnumerable<User>> GetActiveUsersAsync();

    /// <summary>
    /// دریافت کاربران با نقش خاص
    /// </summary>
    Task<IEnumerable<User>> GetUsersByRoleAsync(int roleId);

    /// <summary>
    /// بررسی تکراری نبودن نام کاربری
    /// </summary>
    Task<bool> IsUsernameUniqueAsync(string username, int? excludeUserId = null);

    /// <summary>
    /// بررسی تکراری نبودن ایمیل
    /// </summary>
    Task<bool> IsEmailUniqueAsync(string email, int? excludeUserId = null);

    /// <summary>
    /// بررسی تکراری نبودن شماره موبایل
    /// </summary>
    Task<bool> IsPhoneNumberUniqueAsync(string phoneNumber, int? excludeUserId = null);
}
