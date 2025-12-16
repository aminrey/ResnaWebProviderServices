using System.Linq.Expressions;
using ResnaWebServices.CommonLayer.Entities;

namespace ResnaWebServices.DataLayer.Interfaces;

/// <summary>
/// اینترفیس ریپازیتوری عمومی
/// </summary>
/// <typeparam name="T">نوع Entity</typeparam>
public interface IGenericRepository<T> where T : BaseEntity
{
    /// <summary>
    /// دریافت تمام موجودیت‌ها
    /// </summary>
    Task<IEnumerable<T>> GetAllAsync();

    /// <summary>
    /// دریافت موجودیت با شرط
    /// </summary>
    Task<IEnumerable<T>> GetAsync(Expression<Func<T, bool>> predicate);

    /// <summary>
    /// دریافت یک موجودیت با شناسه
    /// </summary>
    Task<T?> GetByIdAsync(int id);

    /// <summary>
    /// دریافت اولین موجودیت با شرط
    /// </summary>
    Task<T?> FirstOrDefaultAsync(Expression<Func<T, bool>> predicate);

    /// <summary>
    /// افزودن موجودیت جدید
    /// </summary>
    Task<T> AddAsync(T entity);

    /// <summary>
    /// افزودن چند موجودیت
    /// </summary>
    Task AddRangeAsync(IEnumerable<T> entities);

    /// <summary>
    /// به‌روزرسانی موجودیت
    /// </summary>
    void Update(T entity);

    /// <summary>
    /// حذف موجودیت
    /// </summary>
    void Delete(T entity);

    /// <summary>
    /// حذف نرم (Soft Delete)
    /// </summary>
    void SoftDelete(T entity);

    /// <summary>
    /// بررسی وجود موجودیت
    /// </summary>
    Task<bool> ExistsAsync(Expression<Func<T, bool>> predicate);

    /// <summary>
    /// شمارش موجودیت‌ها
    /// </summary>
    Task<int> CountAsync(Expression<Func<T, bool>>? predicate = null);
}
