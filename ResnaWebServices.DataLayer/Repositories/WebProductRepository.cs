using Microsoft.EntityFrameworkCore;
using ResnaWebServices.DataLayer.Context;
using ResnaWebServices.DataLayer.Entities;
using ResnaWebServices.DataLayer.Interfaces;

namespace ResnaWebServices.DataLayer.Repositories;

/// <summary>
/// ریپازیتوری محصولات پایه
/// </summary>
public class WebProductRepository : GenericRepository<WebProduct>, IWebProductRepository
{
    public WebProductRepository(ApplicationDbContext context) : base(context)
    {
    }

    /// <summary>
    /// دریافت همه محصولات با navigation properties
    /// </summary>
    public async Task<IEnumerable<WebProduct>> GetAllWithNavigationsAsync()
    {
        return await _context.Set<WebProduct>()
            .Include(p => p.ProductItems)
            .Include(p => p.AttributeMaps)
            .Where(p => !p.IsDeleted)
            .OrderBy(p => p.DisplayOrder)
            .ToListAsync();
    }

    /// <summary>
    /// دریافت محصول با Slug
    /// </summary>
    public async Task<WebProduct?> GetBySlugAsync(string slug)
    {
        return await _context.Set<WebProduct>()
            .FirstOrDefaultAsync(p => p.Slug == slug && !p.IsDeleted);
    }

    /// <summary>
    /// دریافت محصولات فعال
    /// </summary>
    public async Task<IEnumerable<WebProduct>> GetActiveProductsAsync()
    {
        return await _context.Set<WebProduct>()
            .Where(p => p.IsActive && !p.IsDeleted)
            .OrderBy(p => p.DisplayOrder)
            .ToListAsync();
    }

    /// <summary>
    /// دریافت محصول با آیتم‌ها و ویژگی‌ها
    /// </summary>
    public async Task<WebProduct?> GetWithDetailsAsync(int id)
    {
        return await _context.Set<WebProduct>()
            .Include(p => p.ProductItems)
            .Include(p => p.AttributeMaps)
                .ThenInclude(am => am.Attribute)
                    .ThenInclude(a => a.Options)
            .Include(p => p.Images)
            .FirstOrDefaultAsync(p => p.Id == id && !p.IsDeleted);
    }

    /// <summary>
    /// بررسی یکتا بودن Slug
    /// </summary>
    public async Task<bool> IsSlugUniqueAsync(string slug, int? excludeId = null)
    {
        var query = _context.Set<WebProduct>()
            .Where(p => p.Slug == slug && !p.IsDeleted);

        if (excludeId.HasValue)
        {
            query = query.Where(p => p.Id != excludeId.Value);
        }

        return !await query.AnyAsync();
    }

    /// <summary>
    /// به‌روزرسانی ترتیب نمایش
    /// </summary>
    public async Task UpdateDisplayOrderAsync(int id, int displayOrder)
    {
        var product = await GetByIdAsync(id);
        if (product != null)
        {
            product.DisplayOrder = displayOrder;
            product.ModifiedDate = DateTime.Now;
            Update(product);
        }
    }
}
