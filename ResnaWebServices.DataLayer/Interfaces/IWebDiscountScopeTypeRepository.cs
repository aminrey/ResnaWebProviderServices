using ResnaWebServices.DataLayer.Entities;

namespace ResnaWebServices.DataLayer.Interfaces;

/// <summary>
/// اینترفیس ریپازیتوری انواع محدوده تخفیف
/// </summary>
public interface IWebDiscountScopeTypeRepository : IGenericRepository<WebDiscountScopeType>
{
    /// <summary>
    /// دریافت نوع محدوده با کلید
    /// </summary>
    Task<WebDiscountScopeType?> GetByKeyAsync(string key);

    /// <summary>
    /// دریافت انواع فعال
    /// </summary>
    Task<IEnumerable<WebDiscountScopeType>> GetActiveAsync();
}
