using ResnaWebServices.DataLayer.Entities;

namespace ResnaWebServices.DataLayer.Interfaces;

/// <summary>
/// اینترفیس ریپازیتوری مقادیر ویژگی‌های آیتم
/// </summary>
public interface IWebProductItemAttributeValueRepository : IGenericRepository<WebProductItemAttributeValue>
{
    /// <summary>
    /// دریافت مقادیر ویژگی‌های یک آیتم
    /// </summary>
    Task<IEnumerable<WebProductItemAttributeValue>> GetByProductItemIdAsync(int productItemId);

    /// <summary>
    /// حذف تمام مقادیر یک آیتم
    /// </summary>
    Task DeleteByProductItemIdAsync(int productItemId);
}
