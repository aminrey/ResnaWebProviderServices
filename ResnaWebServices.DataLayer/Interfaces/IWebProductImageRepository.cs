using ResnaWebServices.DataLayer.Entities;

namespace ResnaWebServices.DataLayer.Interfaces;

/// <summary>
/// اینترفیس ریپازیتوری تصاویر محصولات
/// </summary>
public interface IWebProductImageRepository : IGenericRepository<WebProductImage>
{
    /// <summary>
    /// دریافت تصاویر یک محصول پایه
    /// </summary>
    Task<IEnumerable<WebProductImage>> GetByProductIdAsync(int productId);

    /// <summary>
    /// دریافت تصاویر یک آیتم محصول
    /// </summary>
    Task<IEnumerable<WebProductImage>> GetByProductItemIdAsync(int productItemId);

    /// <summary>
    /// حذف تمام تصاویر یک محصول پایه
    /// </summary>
    Task DeleteByProductIdAsync(int productId);

    /// <summary>
    /// حذف تمام تصاویر یک آیتم محصول
    /// </summary>
    Task DeleteByProductItemIdAsync(int productItemId);

    /// <summary>
    /// تنظیم عکس اصلی
    /// </summary>
    Task SetPrimaryImageAsync(int imageId, int? productId, int? productItemId);
}
