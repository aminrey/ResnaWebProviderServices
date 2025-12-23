using Microsoft.EntityFrameworkCore;
using ResnaWebServices.DataLayer.Context;
using ResnaWebServices.DataLayer.Entities;
using ResnaWebServices.DataLayer.Interfaces;

namespace ResnaWebServices.DataLayer.Repositories;

/// <summary>
/// ریپازیتوری دسته‌بندی محصولات
/// </summary>
public class WebProductCategoryRepository : GenericRepository<WebProductCategory>, IWebProductCategoryRepository
{
    public WebProductCategoryRepository(ApplicationDbContext context) : base(context)
    {
    }

    /// <summary>
    /// دریافت همه دسته‌بندی‌ها با زیردسته‌ها
    /// </summary>
    public async Task<IEnumerable<WebProductCategory>> GetAllWithChildrenAsync()
    {
        return await _context.Set<WebProductCategory>()
            .Include(c => c.Children)
            .Include(c => c.Parent)
            .Where(c => !c.IsDeleted)
            .OrderBy(c => c.DisplayOrder)
            .ToListAsync();
    }

    /// <summary>
    /// دریافت دسته‌بندی با Slug
    /// </summary>
    public async Task<WebProductCategory?> GetBySlugAsync(string slug)
    {
        return await _context.Set<WebProductCategory>()
            .FirstOrDefaultAsync(c => c.Slug == slug && !c.IsDeleted);
    }

    /// <summary>
    /// دریافت دسته‌بندی‌های فعال
    /// </summary>
    public async Task<IEnumerable<WebProductCategory>> GetActiveCategoriesAsync()
    {
        return await _context.Set<WebProductCategory>()
            .Where(c => c.IsActive && !c.IsDeleted)
            .OrderBy(c => c.DisplayOrder)
            .ToListAsync();
    }

    /// <summary>
    /// دریافت دسته‌بندی‌های اصلی (بدون والد)
    /// </summary>
    public async Task<IEnumerable<WebProductCategory>> GetRootCategoriesAsync()
    {
        return await _context.Set<WebProductCategory>()
            .Include(c => c.Children.Where(ch => !ch.IsDeleted))
            .Where(c => c.ParentId == null && !c.IsDeleted)
            .OrderBy(c => c.DisplayOrder)
            .ToListAsync();
    }

    /// <summary>
    /// دریافت زیردسته‌های یک دسته
    /// </summary>
    public async Task<IEnumerable<WebProductCategory>> GetChildrenAsync(int parentId)
    {
        return await _context.Set<WebProductCategory>()
            .Where(c => c.ParentId == parentId && !c.IsDeleted)
            .OrderBy(c => c.DisplayOrder)
            .ToListAsync();
    }

    /// <summary>
    /// دریافت دسته‌بندی با محصولات
    /// </summary>
    public async Task<WebProductCategory?> GetWithProductsAsync(int id)
    {
        return await _context.Set<WebProductCategory>()
            .Include(c => c.Products.Where(p => !p.IsDeleted))
            .Include(c => c.Children.Where(ch => !ch.IsDeleted))
            .FirstOrDefaultAsync(c => c.Id == id && !c.IsDeleted);
    }

    /// <summary>
    /// بررسی یکتا بودن Slug
    /// </summary>
    public async Task<bool> IsSlugUniqueAsync(string slug, int? excludeId = null)
    {
        var query = _context.Set<WebProductCategory>()
            .Where(c => c.Slug == slug && !c.IsDeleted);

        if (excludeId.HasValue)
        {
            query = query.Where(c => c.Id != excludeId.Value);
        }

        return !await query.AnyAsync();
    }

    /// <summary>
    /// به‌روزرسانی ترتیب نمایش
    /// </summary>
    public async Task UpdateDisplayOrderAsync(int id, int displayOrder)
    {
        var category = await GetByIdAsync(id);
        if (category != null)
        {
            category.DisplayOrder = displayOrder;
            category.ModifiedDate = DateTime.Now;
            Update(category);
        }
    }
}
