using Microsoft.EntityFrameworkCore;
using ResnaWebServices.DataLayer.Context;
using ResnaWebServices.DataLayer.Entities;
using ResnaWebServices.DataLayer.Interfaces;

namespace ResnaWebServices.DataLayer.Repositories;

/// <summary>
/// ریپازیتوری نقشه ویژگی‌ها
/// </summary>
public class WebProductAttributeMapRepository : GenericRepository<WebProductAttributeMap>, IWebProductAttributeMapRepository
{
    public WebProductAttributeMapRepository(ApplicationDbContext context) : base(context)
    {
    }

    /// <summary>
    /// دریافت نقشه‌های یک محصول
    /// </summary>
    public async Task<IEnumerable<WebProductAttributeMap>> GetByProductIdAsync(int productId)
    {
        return await _context.Set<WebProductAttributeMap>()
            .Include(am => am.Attribute)
                .ThenInclude(a => a.Options)
            .Where(am => am.WebProductId == productId && !am.IsDeleted)
            .OrderBy(am => am.DisplayOrder)
            .ToListAsync();
    }

    /// <summary>
    /// حذف تمام نقشه‌های یک محصول
    /// </summary>
    public async Task DeleteByProductIdAsync(int productId)
    {
        var maps = await _context.Set<WebProductAttributeMap>()
            .Where(am => am.WebProductId == productId)
            .ToListAsync();

        foreach (var map in maps)
        {
            map.IsDeleted = true;
            map.DeletedDate = DateTime.Now;
        }

        _context.Set<WebProductAttributeMap>().UpdateRange(maps);
    }

    /// <summary>
    /// بررسی وجود نقشه
    /// </summary>
    public async Task<bool> ExistsAsync(int productId, int attributeId)
    {
        return await _context.Set<WebProductAttributeMap>()
            .AnyAsync(am => am.WebProductId == productId 
                         && am.AttributeId == attributeId 
                         && !am.IsDeleted);
    }
}
