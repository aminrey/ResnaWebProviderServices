using Microsoft.EntityFrameworkCore;
using ResnaWebServices.DataLayer.Context;
using ResnaWebServices.DataLayer.Entities;
using ResnaWebServices.DataLayer.Interfaces;

namespace ResnaWebServices.DataLayer.Repositories;

/// <summary>
/// ریپازیتوری انواع تخفیف
/// </summary>
public class WebDiscountTypeRepository : GenericRepository<WebDiscountType>, IWebDiscountTypeRepository
{
    public WebDiscountTypeRepository(ApplicationDbContext context) : base(context)
    {
    }

    /// <summary>
    /// دریافت نوع تخفیف با کلید
    /// </summary>
    public async Task<WebDiscountType?> GetByKeyAsync(string key)
    {
        return await _context.Set<WebDiscountType>()
            .FirstOrDefaultAsync(t => t.Key == key && !t.IsDeleted);
    }

    /// <summary>
    /// دریافت انواع فعال
    /// </summary>
    public async Task<IEnumerable<WebDiscountType>> GetActiveAsync()
    {
        return await _context.Set<WebDiscountType>()
            .Where(t => t.IsActive && !t.IsDeleted)
            .ToListAsync();
    }
}
