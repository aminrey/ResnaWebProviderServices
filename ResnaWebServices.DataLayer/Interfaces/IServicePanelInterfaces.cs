using ResnaWebServices.DataLayer.Entities;

namespace ResnaWebServices.DataLayer.Interfaces;

/// <summary>
/// اینترفیس ریپازیتوری نوع پنل سرویس
/// </summary>
public interface IWebServicePanelTypeRepository : IGenericRepository<WebServicePanelType>
{
    /// <summary>
    /// دریافت با کلید
    /// </summary>
    Task<WebServicePanelType?> GetByKeyAsync(string key);

    /// <summary>
    /// دریافت همه فعال‌ها
    /// </summary>
    Task<IEnumerable<WebServicePanelType>> GetAllActiveAsync();

    /// <summary>
    /// دریافت با تعداد پنل‌ها
    /// </summary>
    Task<IEnumerable<WebServicePanelType>> GetAllWithCountsAsync();
}

/// <summary>
/// اینترفیس ریپازیتوری پنل سرویس
/// </summary>
public interface IWebServicePanelRepository : IGenericRepository<WebServicePanel>
{
    /// <summary>
    /// دریافت با جزئیات کامل
    /// </summary>
    Task<WebServicePanel?> GetWithDetailsAsync(int id);

    /// <summary>
    /// دریافت همه با جزئیات
    /// </summary>
    Task<IEnumerable<WebServicePanel>> GetAllWithDetailsAsync();

    /// <summary>
    /// دریافت با نام
    /// </summary>
    Task<WebServicePanel?> GetByNameAsync(string name);

    /// <summary>
    /// دریافت بر اساس نوع
    /// </summary>
    Task<IEnumerable<WebServicePanel>> GetByTypeAsync(int typeId);

    /// <summary>
    /// دریافت بر اساس کلید نوع
    /// </summary>
    Task<IEnumerable<WebServicePanel>> GetByTypeKeyAsync(string typeKey);

    /// <summary>
    /// دریافت همه فعال‌ها
    /// </summary>
    Task<IEnumerable<WebServicePanel>> GetAllActiveAsync();

    /// <summary>
    /// دریافت همه پنل‌های فعال (alias)
    /// </summary>
    Task<IEnumerable<WebServicePanel>> GetActivePanelsAsync();

    /// <summary>
    /// دریافت پنل‌های با ظرفیت
    /// </summary>
    Task<IEnumerable<WebServicePanel>> GetWithAvailableCapacityAsync();

    /// <summary>
    /// دریافت پنل‌های مجاز برای یک محصول
    /// </summary>
    Task<IEnumerable<WebServicePanel>> GetForProductItemAsync(int productItemId);

    /// <summary>
    /// دریافت پنل پیش‌فرض
    /// </summary>
    Task<WebServicePanel?> GetDefaultAsync();

    /// <summary>
    /// دریافت پنل پیش‌فرض برای نوع خاص
    /// </summary>
    Task<WebServicePanel?> GetDefaultByTypeAsync(int typeId);

    /// <summary>
    /// بررسی یکتا بودن نام
    /// </summary>
    Task<bool> IsNameUniqueAsync(string name, int? excludeId = null);

    /// <summary>
    /// رزرو ظرفیت
    /// </summary>
    Task<bool> ReserveCapacityAsync(int panelId);

    /// <summary>
    /// تأیید استفاده از ظرفیت
    /// </summary>
    Task CommitCapacityAsync(int panelId);

    /// <summary>
    /// آزاد کردن ظرفیت رزرو شده
    /// </summary>
    Task ReleaseReservedCapacityAsync(int panelId);

    /// <summary>
    /// آزاد کردن ظرفیت استفاده شده
    /// </summary>
    Task ReleaseUsedCapacityAsync(int panelId);

    /// <summary>
    /// به‌روزرسانی وضعیت سلامت
    /// </summary>
    Task UpdateHealthStatusAsync(int panelId, bool isHealthy, string? errorMessage = null);
}

/// <summary>
/// اینترفیس ریپازیتوری نود پنل سرویس
/// </summary>
public interface IWebServicePanelNodeRepository : IGenericRepository<WebServicePanelNode>
{
    /// <summary>
    /// دریافت نودهای یک پنل
    /// </summary>
    Task<IEnumerable<WebServicePanelNode>> GetByPanelIdAsync(int panelId);

    /// <summary>
    /// دریافت نودهای فعال یک پنل
    /// </summary>
    Task<IEnumerable<WebServicePanelNode>> GetActiveByPanelIdAsync(int panelId);

    /// <summary>
    /// دریافت نودهای با ظرفیت
    /// </summary>
    Task<IEnumerable<WebServicePanelNode>> GetWithAvailableCapacityAsync(int panelId);
}

/// <summary>
/// اینترفیس ریپازیتوری اطلاعات احراز هویت پنل سرویس
/// </summary>
public interface IWebServicePanelCredentialRepository : IGenericRepository<WebServicePanelCredential>
{
    /// <summary>
    /// دریافت با شناسه پنل
    /// </summary>
    Task<WebServicePanelCredential?> GetByPanelIdAsync(int panelId);
}

/// <summary>
/// اینترفیس ریپازیتوری مپینگ محصول به پنل سرویس
/// </summary>
public interface IWebProductItemServicePanelRepository : IGenericRepository<WebProductItemServicePanel>
{
    /// <summary>
    /// دریافت با جزئیات
    /// </summary>
    Task<WebProductItemServicePanel?> GetWithDetailsAsync(int id);

    /// <summary>
    /// دریافت مپینگ‌های یک محصول
    /// </summary>
    Task<IEnumerable<WebProductItemServicePanel>> GetByProductItemIdAsync(int productItemId);

    /// <summary>
    /// دریافت شناسه پنل‌های یک محصول
    /// </summary>
    Task<IEnumerable<int>> GetPanelIdsByProductItemIdAsync(int productItemId);

    /// <summary>
    /// دریافت مپینگ‌های فعال یک محصول
    /// </summary>
    Task<IEnumerable<WebProductItemServicePanel>> GetActiveByProductItemIdAsync(int productItemId);

    /// <summary>
    /// دریافت مپینگ‌های یک پنل
    /// </summary>
    Task<IEnumerable<WebProductItemServicePanel>> GetByPanelIdAsync(int panelId);

    /// <summary>
    /// دریافت مپینگ خاص
    /// </summary>
    Task<WebProductItemServicePanel?> GetMappingAsync(int productItemId, int panelId);

    /// <summary>
    /// بررسی وجود مپینگ
    /// </summary>
    Task<bool> MappingExistsAsync(int productItemId, int panelId, int? excludeId = null);

    /// <summary>
    /// حذف مپینگ‌های یک محصول
    /// </summary>
    Task DeleteByProductItemIdAsync(int productItemId);
}
