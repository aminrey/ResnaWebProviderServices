using ResnaWebServices.DataLayer.Entities;

namespace ResnaWebServices.DataLayer.Interfaces;

/// <summary>
/// اینترفیس ریپازیتوری نقشه ویژگی‌ها
/// </summary>
public interface IWebProductAttributeMapRepository : IGenericRepository<WebProductAttributeMap>
{
    /// <summary>
    /// دریافت نقشه‌های یک محصول
    /// </summary>
    Task<IEnumerable<WebProductAttributeMap>> GetByProductIdAsync(int productId);

    /// <summary>
    /// حذف تمام نقشه‌های یک محصول
    /// </summary>
    Task DeleteByProductIdAsync(int productId);

    /// <summary>
    /// بررسی وجود نقشه
    /// </summary>
    Task<bool> ExistsAsync(int productId, int attributeId);
}
