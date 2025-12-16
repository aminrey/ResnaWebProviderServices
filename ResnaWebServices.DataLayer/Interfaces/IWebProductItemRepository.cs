using ResnaWebServices.DataLayer.Entities;

namespace ResnaWebServices.DataLayer.Interfaces;

/// <summary>
/// اینترفیس ریپازیتوری آیتم‌های محصول
/// </summary>
public interface IWebProductItemRepository : IGenericRepository<WebProductItem>
{
    /// <summary>
    /// دریافت آیتم با Slug
    /// </summary>
    Task<WebProductItem?> GetBySlugAsync(string slug);

    /// <summary>
    /// دریافت آیتم‌های یک محصول
    /// </summary>
    Task<IEnumerable<WebProductItem>> GetByProductIdAsync(int productId);

    /// <summary>
    /// دریافت آیتم‌های فعال
    /// </summary>
    Task<IEnumerable<WebProductItem>> GetActiveItemsAsync();

    /// <summary>
    /// دریافت آیتم‌های ویژه
    /// </summary>
    Task<IEnumerable<WebProductItem>> GetFeaturedItemsAsync();

    /// <summary>
    /// دریافت آیتم با ویژگی‌ها و تصاویر
    /// </summary>
    Task<WebProductItem?> GetWithDetailsAsync(int id);

    /// <summary>
    /// بررسی یکتا بودن Slug
    /// </summary>
    Task<bool> IsSlugUniqueAsync(string slug, int? excludeId = null);

    /// <summary>
    /// بررسی یکتا بودن SKU
    /// </summary>
    Task<bool> IsSKUUniqueAsync(string sku, int? excludeId = null);

    /// <summary>
    /// به‌روزرسانی ترتیب نمایش
    /// </summary>
    Task UpdateDisplayOrderAsync(int id, int displayOrder);

    /// <summary>
    /// دریافت محصولات مشابه
    /// </summary>
    Task<IEnumerable<WebProductItem>> GetRelatedItemsAsync(int productId, int currentItemId, int count = 4);
}
