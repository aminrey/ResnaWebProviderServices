using ResnaWebServices.DataLayer.Entities;

namespace ResnaWebServices.DataLayer.Interfaces;

/// <summary>
/// اینترفیس ریپازیتوری نوع CloudProvider
/// </summary>
public interface IWebCloudProviderTypeRepository : IGenericRepository<WebCloudProviderType>
{
    /// <summary>
    /// دریافت با کلید
    /// </summary>
    Task<WebCloudProviderType?> GetByKeyAsync(string key);

    /// <summary>
    /// دریافت همه فعال‌ها
    /// </summary>
    Task<IEnumerable<WebCloudProviderType>> GetAllActiveAsync();

    /// <summary>
    /// دریافت با تعداد Provider ها
    /// </summary>
    Task<IEnumerable<WebCloudProviderType>> GetAllWithCountsAsync();
}

/// <summary>
/// اینترفیس ریپازیتوری CloudProvider
/// </summary>
public interface IWebCloudProviderRepository : IGenericRepository<WebCloudProvider>
{
    /// <summary>
    /// دریافت با جزئیات کامل
    /// </summary>
    Task<WebCloudProvider?> GetWithDetailsAsync(int id);

    /// <summary>
    /// دریافت همه با جزئیات
    /// </summary>
    Task<IEnumerable<WebCloudProvider>> GetAllWithDetailsAsync();

    /// <summary>
    /// دریافت با نام
    /// </summary>
    Task<WebCloudProvider?> GetByNameAsync(string name);

    /// <summary>
    /// دریافت بر اساس نوع
    /// </summary>
    Task<IEnumerable<WebCloudProvider>> GetByTypeAsync(int typeId);

    /// <summary>
    /// دریافت بر اساس کلید نوع
    /// </summary>
    Task<IEnumerable<WebCloudProvider>> GetByTypeKeyAsync(string typeKey);

    /// <summary>
    /// دریافت همه فعال‌ها
    /// </summary>
    Task<IEnumerable<WebCloudProvider>> GetAllActiveAsync();

    /// <summary>
    /// دریافت Provider های با ظرفیت
    /// </summary>
    Task<IEnumerable<WebCloudProvider>> GetWithAvailableCapacityAsync();

    /// <summary>
    /// دریافت Provider های مجاز برای یک محصول
    /// </summary>
    Task<IEnumerable<WebCloudProvider>> GetForProductItemAsync(int productItemId);

    /// <summary>
    /// دریافت Provider پیش‌فرض
    /// </summary>
    Task<WebCloudProvider?> GetDefaultAsync();

    /// <summary>
    /// دریافت Provider پیش‌فرض برای نوع خاص
    /// </summary>
    Task<WebCloudProvider?> GetDefaultByTypeAsync(int typeId);

    /// <summary>
    /// بررسی یکتا بودن نام
    /// </summary>
    Task<bool> IsNameUniqueAsync(string name, int? excludeId = null);

    /// <summary>
    /// رزرو ظرفیت
    /// </summary>
    Task<bool> ReserveCapacityAsync(int providerId);

    /// <summary>
    /// تأیید استفاده از ظرفیت
    /// </summary>
    Task CommitCapacityAsync(int providerId);

    /// <summary>
    /// آزاد کردن ظرفیت رزرو شده
    /// </summary>
    Task ReleaseReservedCapacityAsync(int providerId);

    /// <summary>
    /// آزاد کردن ظرفیت استفاده شده
    /// </summary>
    Task ReleaseUsedCapacityAsync(int providerId);

    /// <summary>
    /// به‌روزرسانی وضعیت سلامت
    /// </summary>
    Task UpdateHealthStatusAsync(int providerId, bool isHealthy, string? errorMessage = null);
}

/// <summary>
/// اینترفیس ریپازیتوری نود CloudProvider
/// </summary>
public interface IWebCloudProviderNodeRepository : IGenericRepository<WebCloudProviderNode>
{
    /// <summary>
    /// دریافت نودهای یک Provider
    /// </summary>
    Task<IEnumerable<WebCloudProviderNode>> GetByProviderIdAsync(int providerId);

    /// <summary>
    /// دریافت نودهای فعال یک Provider
    /// </summary>
    Task<IEnumerable<WebCloudProviderNode>> GetActiveByProviderIdAsync(int providerId);

    /// <summary>
    /// دریافت نودهای با ظرفیت
    /// </summary>
    Task<IEnumerable<WebCloudProviderNode>> GetWithAvailableCapacityAsync(int providerId);
}

/// <summary>
/// اینترفیس ریپازیتوری اطلاعات احراز هویت CloudProvider
/// </summary>
public interface IWebCloudProviderCredentialRepository : IGenericRepository<WebCloudProviderCredential>
{
    /// <summary>
    /// دریافت با شناسه Provider
    /// </summary>
    Task<WebCloudProviderCredential?> GetByProviderIdAsync(int providerId);
}

/// <summary>
/// اینترفیس ریپازیتوری مپینگ محصول به CloudProvider
/// </summary>
public interface IWebProductItemCloudProviderRepository : IGenericRepository<WebProductItemCloudProvider>
{
    /// <summary>
    /// دریافت با جزئیات
    /// </summary>
    Task<WebProductItemCloudProvider?> GetWithDetailsAsync(int id);

    /// <summary>
    /// دریافت مپینگ‌های یک محصول
    /// </summary>
    Task<IEnumerable<WebProductItemCloudProvider>> GetByProductItemIdAsync(int productItemId);

    /// <summary>
    /// دریافت مپینگ‌های فعال یک محصول
    /// </summary>
    Task<IEnumerable<WebProductItemCloudProvider>> GetActiveByProductItemIdAsync(int productItemId);

    /// <summary>
    /// دریافت مپینگ‌های یک Provider
    /// </summary>
    Task<IEnumerable<WebProductItemCloudProvider>> GetByProviderIdAsync(int providerId);

    /// <summary>
    /// دریافت مپینگ خاص
    /// </summary>
    Task<WebProductItemCloudProvider?> GetMappingAsync(int productItemId, int providerId);

    /// <summary>
    /// بررسی وجود مپینگ
    /// </summary>
    Task<bool> MappingExistsAsync(int productItemId, int providerId, int? excludeId = null);
}
