using ResnaWebServices.DataLayer.Entities;

namespace ResnaWebServices.DataLayer.Interfaces;

/// <summary>
/// اینترفیس ریپازیتوری پروفایل مشتریان
/// </summary>
public interface IUserCustomerProfileRepository : IGenericRepository<UserCustomerProfile>
{
    /// <summary>
    /// دریافت پروفایل بر اساس UserId
    /// </summary>
    Task<UserCustomerProfile?> GetByUserIdAsync(int userId);

    /// <summary>
    /// دریافت پروفایل با اطلاعات کاربر
    /// </summary>
    Task<UserCustomerProfile?> GetByUserIdWithUserAsync(int userId);

    /// <summary>
    /// بررسی وجود پروفایل برای کاربر
    /// </summary>
    Task<bool> ExistsForUserAsync(int userId);

    /// <summary>
    /// دریافت لیست پروفایل‌ها با اطلاعات کاربران
    /// </summary>
    Task<List<UserCustomerProfile>> GetAllWithUsersAsync();
}
