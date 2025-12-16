using Microsoft.EntityFrameworkCore;
using ResnaWebServices.DataLayer.Context;
using ResnaWebServices.DataLayer.Entities;
using ResnaWebServices.DataLayer.Interfaces;

namespace ResnaWebServices.DataLayer.Repositories;

/// <summary>
/// ریپازیتوری آیتم‌های محصول
/// </summary>
public class WebProductItemRepository : GenericRepository<WebProductItem>, IWebProductItemRepository
{
    public WebProductItemRepository(ApplicationDbContext context) : base(context)
    {
    }

    /// <summary>
    /// دریافت آیتم با Slug
    /// </summary>
    public async Task<WebProductItem?> GetBySlugAsync(string slug)
    {
        return await _context.Set<WebProductItem>()
            .Include(pi => pi.WebProduct)
            .FirstOrDefaultAsync(pi => pi.Slug == slug && !pi.IsDeleted);
    }

    /// <summary>
    /// دریافت آیتم‌های یک محصول
    /// </summary>
    public async Task<IEnumerable<WebProductItem>> GetByProductIdAsync(int productId)
    {
        return await _context.Set<WebProductItem>()
            .Include(pi => pi.WebProduct)
            .Where(pi => pi.WebProductId == productId && !pi.IsDeleted)
            .OrderBy(pi => pi.DisplayOrder)
            .ToListAsync();
    }

    /// <summary>
    /// دریافت آیتم‌های فعال
    /// </summary>
    public async Task<IEnumerable<WebProductItem>> GetActiveItemsAsync()
    {
        return await _context.Set<WebProductItem>()
            .Include(pi => pi.WebProduct)
            .Where(pi => pi.IsActive && !pi.IsDeleted)
            .OrderBy(pi => pi.DisplayOrder)
            .ToListAsync();
    }

    /// <summary>
    /// دریافت آیتم‌های ویژه
    /// </summary>
    public async Task<IEnumerable<WebProductItem>> GetFeaturedItemsAsync()
    {
        return await _context.Set<WebProductItem>()
            .Include(pi => pi.WebProduct)
            .Where(pi => pi.IsFeatured && pi.IsActive && !pi.IsDeleted)
            .OrderBy(pi => pi.DisplayOrder)
            .ToListAsync();
    }

    /// <summary>
    /// دریافت آیتم با ویژگی‌ها و تصاویر
    /// </summary>
    public async Task<WebProductItem?> GetWithDetailsAsync(int id)
    {
        return await _context.Set<WebProductItem>()
            .Include(pi => pi.WebProduct)
            .Include(pi => pi.AttributeValues)
                .ThenInclude(av => av.Attribute)
            .Include(pi => pi.AttributeValues)
                .ThenInclude(av => av.Option)
            .Include(pi => pi.Images)
            .FirstOrDefaultAsync(pi => pi.Id == id && !pi.IsDeleted);
    }

    /// <summary>
    /// بررسی یکتا بودن Slug
    /// </summary>
    public async Task<bool> IsSlugUniqueAsync(string slug, int? excludeId = null)
    {
        var query = _context.Set<WebProductItem>()
            .Where(pi => pi.Slug == slug && !pi.IsDeleted);

        if (excludeId.HasValue)
        {
            query = query.Where(pi => pi.Id != excludeId.Value);
        }

        return !await query.AnyAsync();
    }

    /// <summary>
    /// بررسی یکتا بودن SKU
    /// </summary>
    public async Task<bool> IsSKUUniqueAsync(string sku, int? excludeId = null)
    {
        if (string.IsNullOrWhiteSpace(sku))
            return true;

        var query = _context.Set<WebProductItem>()
            .Where(pi => pi.SKU == sku && !pi.IsDeleted);

        if (excludeId.HasValue)
        {
            query = query.Where(pi => pi.Id != excludeId.Value);
        }

        return !await query.AnyAsync();
    }

    /// <summary>
    /// به‌روزرسانی ترتیب نمایش
    /// </summary>
    public async Task UpdateDisplayOrderAsync(int id, int displayOrder)
    {
        var item = await GetByIdAsync(id);
        if (item != null)
        {
            item.DisplayOrder = displayOrder;
            item.ModifiedDate = DateTime.Now;
            Update(item);
        }
    }

    /// <summary>
    /// دریافت محصولات مشابه
    /// </summary>
    public async Task<IEnumerable<WebProductItem>> GetRelatedItemsAsync(int productId, int currentItemId, int count = 4)
    {
        return await _context.Set<WebProductItem>()
            .Where(pi => pi.WebProductId == productId 
                      && pi.Id != currentItemId 
                      && pi.IsActive 
                      && !pi.IsDeleted)
            .OrderBy(pi => pi.DisplayOrder)
            .Take(count)
            .ToListAsync();
    }
}
