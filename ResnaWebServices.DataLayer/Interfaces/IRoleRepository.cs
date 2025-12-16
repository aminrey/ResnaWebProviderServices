using ResnaWebServices.DataLayer.Entities;

namespace ResnaWebServices.DataLayer.Interfaces;

/// <summary>
/// اینترفیس ریپازیتوری نقش
/// </summary>
public interface IRoleRepository : IGenericRepository<Role>
{
    /// <summary>
    /// دریافت نقش با نام
    /// </summary>
    Task<Role?> GetByNameAsync(string name);

    /// <summary>
    /// دریافت نقش‌های سیستمی
    /// </summary>
    Task<IEnumerable<Role>> GetSystemRolesAsync();

    /// <summary>
    /// دریافت نقش با کاربران
    /// </summary>
    Task<Role?> GetWithUsersAsync(int roleId);

    /// <summary>
    /// بررسی تکراری نبودن نام نقش
    /// </summary>
    Task<bool> IsRoleNameUniqueAsync(string name, int? excludeRoleId = null);
}
