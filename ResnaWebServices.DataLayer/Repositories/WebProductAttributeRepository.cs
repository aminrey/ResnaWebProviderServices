using Microsoft.EntityFrameworkCore;
using ResnaWebServices.DataLayer.Context;
using ResnaWebServices.DataLayer.Entities;
using ResnaWebServices.DataLayer.Interfaces;

namespace ResnaWebServices.DataLayer.Repositories;

/// <summary>
/// ریپازیتوری ویژگی‌های محصول
/// </summary>
public class WebProductAttributeRepository : GenericRepository<WebProductAttribute>, IWebProductAttributeRepository
{
    public WebProductAttributeRepository(ApplicationDbContext context) : base(context)
    {
    }

    /// <summary>
    /// دریافت همه ویژگی‌ها با گزینه‌ها
    /// </summary>
    public async Task<IEnumerable<WebProductAttribute>> GetAllWithOptionsAsync()
    {
        return await _context.Set<WebProductAttribute>()
            .Include(a => a.Options.Where(o => !o.IsDeleted))
            .Where(a => !a.IsDeleted)
            .OrderBy(a => a.DisplayOrder)
            .ToListAsync();
    }

    /// <summary>
    /// دریافت ویژگی با گزینه‌ها
    /// </summary>
    public async Task<WebProductAttribute?> GetWithOptionsAsync(int id)
    {
        return await _context.Set<WebProductAttribute>()
            .Include(a => a.Options.Where(o => !o.IsDeleted))
            .FirstOrDefaultAsync(a => a.Id == id && !a.IsDeleted);
    }

    /// <summary>
    /// دریافت ویژگی‌های یک محصول
    /// </summary>
    public async Task<IEnumerable<WebProductAttribute>> GetByProductIdAsync(int productId)
    {
        var maps = await _context.Set<WebProductAttributeMap>()
            .Where(am => am.WebProductId == productId && !am.IsDeleted)
            .Include(am => am.Attribute)
                .ThenInclude(a => a.Options.Where(o => o.IsActive && !o.IsDeleted))
            .OrderBy(am => am.DisplayOrder)
            .ToListAsync();

        // کپی IsRequired از Map به Attribute
        foreach (var map in maps)
        {
            if (map.Attribute != null)
            {
                map.Attribute.IsRequired = map.IsRequired;
            }
        }

        return maps.Select(am => am.Attribute).ToList();
    }

    /// <summary>
    /// به‌روزرسانی ترتیب نمایش
    /// </summary>
    public async Task UpdateDisplayOrderAsync(int id, int displayOrder)
    {
        var attribute = await GetByIdAsync(id);
        if (attribute != null)
        {
            attribute.DisplayOrder = displayOrder;
            attribute.ModifiedDate = DateTime.Now;
            Update(attribute);
        }
    }
}
