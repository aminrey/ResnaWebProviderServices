using ResnaWebServices.DataLayer.Entities;

namespace ResnaWebServices.DataLayer.Interfaces;

/// <summary>
/// اینترفیس ریپازیتوری انواع پله تخفیف
/// </summary>
public interface IWebPricingTierTypeRepository : IGenericRepository<WebPricingTierType>
{
    /// <summary>
    /// دریافت نوع پله با کلید
    /// </summary>
    Task<WebPricingTierType?> GetByKeyAsync(string key);

    /// <summary>
    /// دریافت انواع فعال
    /// </summary>
    Task<IEnumerable<WebPricingTierType>> GetActiveAsync();
}
