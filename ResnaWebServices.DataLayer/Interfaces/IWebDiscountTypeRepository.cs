using ResnaWebServices.DataLayer.Entities;

namespace ResnaWebServices.DataLayer.Interfaces;

/// <summary>
/// اینترفیس ریپازیتوری انواع تخفیف
/// </summary>
public interface IWebDiscountTypeRepository : IGenericRepository<WebDiscountType>
{
    /// <summary>
    /// دریافت نوع تخفیف با کلید
    /// </summary>
    Task<WebDiscountType?> GetByKeyAsync(string key);

    /// <summary>
    /// دریافت انواع فعال
    /// </summary>
    Task<IEnumerable<WebDiscountType>> GetActiveAsync();
}
