using Microsoft.EntityFrameworkCore;
using ResnaWebServices.DataLayer.Context;
using ResnaWebServices.DataLayer.Entities;
using ResnaWebServices.DataLayer.Interfaces;

namespace ResnaWebServices.DataLayer.Repositories;

/// <summary>
/// ریپازیتوری مقادیر ویژگی‌های آیتم
/// </summary>
public class WebProductItemAttributeValueRepository : GenericRepository<WebProductItemAttributeValue>, IWebProductItemAttributeValueRepository
{
    public WebProductItemAttributeValueRepository(ApplicationDbContext context) : base(context)
    {
    }

    /// <summary>
    /// دریافت مقادیر ویژگی‌های یک آیتم
    /// </summary>
    public async Task<IEnumerable<WebProductItemAttributeValue>> GetByProductItemIdAsync(int productItemId)
    {
        return await _context.Set<WebProductItemAttributeValue>()
            .Include(av => av.Attribute)
            .Include(av => av.Option)
            .Where(av => av.ProductItemId == productItemId && !av.IsDeleted)
            .ToListAsync();
    }

    /// <summary>
    /// حذف تمام مقادیر یک آیتم
    /// </summary>
    public async Task DeleteByProductItemIdAsync(int productItemId)
    {
        var values = await _context.Set<WebProductItemAttributeValue>()
            .Where(av => av.ProductItemId == productItemId)
            .ToListAsync();

        foreach (var value in values)
        {
            value.IsDeleted = true;
            value.DeletedDate = DateTime.Now;
        }

        _context.Set<WebProductItemAttributeValue>().UpdateRange(values);
    }
}
