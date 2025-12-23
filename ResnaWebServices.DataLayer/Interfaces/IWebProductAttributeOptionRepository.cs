using ResnaWebServices.DataLayer.Entities;

namespace ResnaWebServices.DataLayer.Interfaces;

/// <summary>
/// اینترفیس ریپازیتوری گزینه‌های ویژگی
/// </summary>
public interface IWebProductAttributeOptionRepository : IGenericRepository<WebProductAttributeOption>
{
    /// <summary>
    /// دریافت گزینه‌های یک ویژگی
    /// </summary>
    Task<IEnumerable<WebProductAttributeOption>> GetByAttributeIdAsync(int attributeId);

    /// <summary>
    /// دریافت گزینه‌های فعال یک ویژگی
    /// </summary>
    Task<IEnumerable<WebProductAttributeOption>> GetActiveOptionsByAttributeIdAsync(int attributeId);

    /// <summary>
    /// به‌روزرسانی ترتیب نمایش
    /// </summary>
    Task UpdateDisplayOrderAsync(int id, int displayOrder);

    /// <summary>
    /// فعال‌سازی تمام گزینه‌های یک ویژگی
    /// </summary>
    Task ActivateAllOptionsByAttributeIdAsync(int attributeId);
}
