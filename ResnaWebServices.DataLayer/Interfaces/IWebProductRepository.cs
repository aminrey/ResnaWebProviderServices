using ResnaWebServices.DataLayer.Entities;

namespace ResnaWebServices.DataLayer.Interfaces;

/// <summary>
/// اینترفیس ریپازیتوری محصولات پایه
/// </summary>
public interface IWebProductRepository : IGenericRepository<WebProduct>
{
    /// <summary>
    /// دریافت همه محصولات با navigation properties
    /// </summary>
    Task<IEnumerable<WebProduct>> GetAllWithNavigationsAsync();

    /// <summary>
    /// دریافت محصول با Slug
    /// </summary>
    Task<WebProduct?> GetBySlugAsync(string slug);

    /// <summary>
    /// دریافت محصولات فعال
    /// </summary>
    Task<IEnumerable<WebProduct>> GetActiveProductsAsync();

    /// <summary>
    /// دریافت محصول با آیتم‌ها و ویژگی‌ها
    /// </summary>
    Task<WebProduct?> GetWithDetailsAsync(int id);

    /// <summary>
    /// بررسی یکتا بودن Slug
    /// </summary>
    Task<bool> IsSlugUniqueAsync(string slug, int? excludeId = null);

    /// <summary>
    /// به‌روزرسانی ترتیب نمایش
    /// </summary>
    Task UpdateDisplayOrderAsync(int id, int displayOrder);
}
