using Microsoft.EntityFrameworkCore;
using ResnaWebServices.DataLayer.Context;
using ResnaWebServices.DataLayer.Entities;
using ResnaWebServices.DataLayer.Interfaces;

namespace ResnaWebServices.DataLayer.Repositories;

/// <summary>
/// ریپازیتوری گزینه‌های ویژگی
/// </summary>
public class WebProductAttributeOptionRepository : GenericRepository<WebProductAttributeOption>, IWebProductAttributeOptionRepository
{
    public WebProductAttributeOptionRepository(ApplicationDbContext context) : base(context)
    {
    }

    /// <summary>
    /// دریافت گزینه‌های یک ویژگی
    /// </summary>
    public async Task<IEnumerable<WebProductAttributeOption>> GetByAttributeIdAsync(int attributeId)
    {
        return await _context.Set<WebProductAttributeOption>()
            .Where(o => o.AttributeId == attributeId && !o.IsDeleted)
            .OrderBy(o => o.DisplayOrder)
            .ToListAsync();
    }

    /// <summary>
    /// دریافت گزینه‌های فعال یک ویژگی
    /// </summary>
    public async Task<IEnumerable<WebProductAttributeOption>> GetActiveOptionsByAttributeIdAsync(int attributeId)
    {
        return await _context.Set<WebProductAttributeOption>()
            .Where(o => o.AttributeId == attributeId && o.IsActive && !o.IsDeleted)
            .OrderBy(o => o.DisplayOrder)
            .ToListAsync();
    }

    /// <summary>
    /// به‌روزرسانی ترتیب نمایش
    /// </summary>
    public async Task UpdateDisplayOrderAsync(int id, int displayOrder)
    {
        var option = await GetByIdAsync(id);
        if (option != null)
        {
            option.DisplayOrder = displayOrder;
            option.ModifiedDate = DateTime.Now;
            Update(option);
        }
    }

    /// <summary>
    /// فعال‌سازی تمام گزینه‌های یک ویژگی
    /// </summary>
    public async Task ActivateAllOptionsByAttributeIdAsync(int attributeId)
    {
        var options = await _context.Set<WebProductAttributeOption>()
            .Where(o => o.AttributeId == attributeId && !o.IsActive && !o.IsDeleted)
            .ToListAsync();

        foreach (var option in options)
        {
            option.IsActive = true;
            option.ModifiedDate = DateTime.Now;
            Update(option);
        }
    }
}
