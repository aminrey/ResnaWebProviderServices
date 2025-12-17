using ResnaWebServices.DataLayer.Entities;

namespace ResnaWebServices.DataLayer.Interfaces;

/// <summary>
/// اینترفیس ریپازیتوری ویژگی‌های محصول
/// </summary>
public interface IWebProductAttributeRepository : IGenericRepository<WebProductAttribute>
{
    /// <summary>
    /// دریافت همه ویژگی‌ها با گزینه‌ها
    /// </summary>
    Task<IEnumerable<WebProductAttribute>> GetAllWithOptionsAsync();

    /// <summary>
    /// دریافت ویژگی با گزینه‌ها
    /// </summary>
    Task<WebProductAttribute?> GetWithOptionsAsync(int id);

    /// <summary>
    /// دریافت ویژگی‌های یک محصول
    /// </summary>
    Task<IEnumerable<WebProductAttribute>> GetByProductIdAsync(int productId);

    /// <summary>
    /// به‌روزرسانی ترتیب نمایش
    /// </summary>
    Task UpdateDisplayOrderAsync(int id, int displayOrder);
}
