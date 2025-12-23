using ResnaWebServices.DataLayer.Entities;

namespace ResnaWebServices.DataLayer.Interfaces;

/// <summary>
/// اینترفیس ریپازیتوری دسته‌بندی محصولات
/// </summary>
public interface IWebProductCategoryRepository : IGenericRepository<WebProductCategory>
{
    /// <summary>
    /// دریافت همه دسته‌بندی‌ها با زیردسته‌ها
    /// </summary>
    Task<IEnumerable<WebProductCategory>> GetAllWithChildrenAsync();

    /// <summary>
    /// دریافت دسته‌بندی با Slug
    /// </summary>
    Task<WebProductCategory?> GetBySlugAsync(string slug);

    /// <summary>
    /// دریافت دسته‌بندی‌های فعال
    /// </summary>
    Task<IEnumerable<WebProductCategory>> GetActiveCategoriesAsync();

    /// <summary>
    /// دریافت دسته‌بندی‌های اصلی (بدون والد)
    /// </summary>
    Task<IEnumerable<WebProductCategory>> GetRootCategoriesAsync();

    /// <summary>
    /// دریافت زیردسته‌های یک دسته
    /// </summary>
    Task<IEnumerable<WebProductCategory>> GetChildrenAsync(int parentId);

    /// <summary>
    /// دریافت دسته‌بندی با محصولات
    /// </summary>
    Task<WebProductCategory?> GetWithProductsAsync(int id);

    /// <summary>
    /// بررسی یکتا بودن Slug
    /// </summary>
    Task<bool> IsSlugUniqueAsync(string slug, int? excludeId = null);

    /// <summary>
    /// به‌روزرسانی ترتیب نمایش
    /// </summary>
    Task UpdateDisplayOrderAsync(int id, int displayOrder);
}
