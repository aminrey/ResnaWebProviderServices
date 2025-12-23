using ResnaWebServices.DataLayer.Entities;

namespace ResnaWebServices.DataLayer.Interfaces;

/// <summary>
/// اینترفیس ریپازیتوری محدوده تخفیف
/// </summary>
public interface IWebDiscountScopeRepository : IGenericRepository<WebDiscountScope>
{
    /// <summary>
    /// دریافت محدوده‌های یک تخفیف
    /// </summary>
    Task<IEnumerable<WebDiscountScope>> GetByDiscountIdAsync(int discountId);

    /// <summary>
    /// دریافت محدوده‌ها با جزئیات
    /// </summary>
    Task<IEnumerable<WebDiscountScope>> GetWithDetailsAsync(int discountId);

    /// <summary>
    /// حذف همه محدوده‌های یک تخفیف
    /// </summary>
    Task DeleteByDiscountIdAsync(int discountId);
}
