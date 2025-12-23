using ResnaWebServices.DataLayer.Entities;

namespace ResnaWebServices.DataLayer.Interfaces;

/// <summary>
/// اینترفیس ریپازیتوری تخفیف‌های عمومی
/// </summary>
public interface IWebDiscountRepository : IGenericRepository<WebDiscount>
{
    /// <summary>
    /// دریافت همه تخفیف‌ها با جزئیات
    /// </summary>
    Task<IEnumerable<WebDiscount>> GetAllWithDetailsAsync();

    /// <summary>
    /// دریافت تخفیف با کد
    /// </summary>
    Task<WebDiscount?> GetByCodeAsync(string code);

    /// <summary>
    /// دریافت تخفیف‌های فعال
    /// </summary>
    Task<IEnumerable<WebDiscount>> GetActiveAsync();

    /// <summary>
    /// دریافت تخفیف‌های معتبر (در بازه زمانی)
    /// </summary>
    Task<IEnumerable<WebDiscount>> GetValidDiscountsAsync();

    /// <summary>
    /// دریافت تخفیف با محدوده‌ها
    /// </summary>
    Task<WebDiscount?> GetWithScopesAsync(int id);

    /// <summary>
    /// بررسی یکتا بودن کد تخفیف
    /// </summary>
    Task<bool> IsCodeUniqueAsync(string code, int? excludeId = null);

    /// <summary>
    /// افزایش تعداد استفاده
    /// </summary>
    Task IncrementUsageCountAsync(int id);

    /// <summary>
    /// بررسی اعتبار تخفیف
    /// </summary>
    Task<bool> IsValidAsync(int id);
}
