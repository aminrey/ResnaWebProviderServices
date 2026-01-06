using ResnaWebServices.DataLayer.Entities;

namespace ResnaWebServices.DataLayer.Interfaces;

/// <summary>
/// اینترفیس ریپازیتوری وضعیت سرویس
/// </summary>
public interface IWebServiceStatusRepository : IGenericRepository<WebServiceStatus>
{
    /// <summary>
    /// دریافت با کلید
    /// </summary>
    Task<WebServiceStatus?> GetByKeyAsync(string key);

    /// <summary>
    /// دریافت همه فعال‌ها
    /// </summary>
    Task<IEnumerable<WebServiceStatus>> GetAllActiveAsync();
}

/// <summary>
/// اینترفیس ریپازیتوری سرویس
/// </summary>
public interface IWebServiceRepository : IGenericRepository<WebService>
{
    /// <summary>
    /// دریافت با جزئیات کامل
    /// </summary>
    Task<WebService?> GetWithDetailsAsync(int id);

    /// <summary>
    /// دریافت با شماره سرویس
    /// </summary>
    Task<WebService?> GetByServiceNumberAsync(string serviceNumber);

    /// <summary>
    /// دریافت همه با جزئیات
    /// </summary>
    Task<IEnumerable<WebService>> GetAllWithDetailsAsync();

    /// <summary>
    /// دریافت سرویس‌های یک کاربر
    /// </summary>
    Task<IEnumerable<WebService>> GetByUserIdAsync(int userId);

    /// <summary>
    /// دریافت سرویس‌های با وضعیت خاص
    /// </summary>
    Task<IEnumerable<WebService>> GetByStatusAsync(string statusKey);

    /// <summary>
    /// دریافت سرویس‌های یک Provider
    /// </summary>
    Task<IEnumerable<WebService>> GetByProviderIdAsync(int providerId);

    /// <summary>
    /// دریافت سرویس‌های منتظر Provider
    /// </summary>
    Task<IEnumerable<WebService>> GetPendingProviderAsync();

    /// <summary>
    /// دریافت سرویس‌های در حال انقضا
    /// </summary>
    Task<IEnumerable<WebService>> GetExpiringServicesAsync(int daysUntilExpiry);

    /// <summary>
    /// دریافت سرویس‌های منقضی شده
    /// </summary>
    Task<IEnumerable<WebService>> GetExpiredServicesAsync();


    /// <summary>
    /// تولید شماره سرویس یکتا
    /// </summary>
    Task<string> GenerateServiceNumberAsync();

    /// <summary>
    /// دریافت تعداد سرویس‌ها بر اساس وضعیت
    /// </summary>
    Task<Dictionary<string, int>> GetCountsByStatusAsync();


    /// <summary>
    /// جستجوی سرویس‌ها
    /// </summary>
    Task<IEnumerable<WebService>> SearchAsync(string searchTerm);

    /// <summary>
    /// بررسی وجود شماره سرویس
    /// </summary>
    Task<bool> ExistsByServiceNumberAsync(string serviceNumber);

    /// <summary>
    /// دریافت سرویس‌های مرتبط با یک سفارش
    /// </summary>
    Task<IEnumerable<WebService>> GetByOrderIdAsync(int orderId);
}

/// <summary>
/// اینترفیس ریپازیتوری اطلاعات دسترسی سرویس
/// </summary>
public interface IWebServiceCredentialRepository : IGenericRepository<WebServiceCredential>
{
    /// <summary>
    /// دریافت اطلاعات دسترسی یک سرویس
    /// </summary>
    Task<IEnumerable<WebServiceCredential>> GetByServiceIdAsync(int serviceId);

    /// <summary>
    /// دریافت با نوع خاص
    /// </summary>
    Task<WebServiceCredential?> GetByTypeAsync(int serviceId, ServiceCredentialType type);

    /// <summary>
    /// علامت‌گذاری به عنوان مشاهده شده
    /// </summary>
    Task MarkAsViewedAsync(int credentialId, int userId);
}

/// <summary>
/// اینترفیس ریپازیتوری لاگ سرویس
/// </summary>
public interface IWebServiceLogRepository : IGenericRepository<WebServiceLog>
{
    /// <summary>
    /// دریافت لاگ‌های یک سرویس
    /// </summary>
    Task<IEnumerable<WebServiceLog>> GetByServiceIdAsync(int serviceId);

    /// <summary>
    /// دریافت آخرین لاگ‌های یک سرویس
    /// </summary>
    Task<IEnumerable<WebServiceLog>> GetRecentByServiceIdAsync(int serviceId, int count = 10);

    /// <summary>
    /// دریافت لاگ‌ها با نوع خاص
    /// </summary>
    Task<IEnumerable<WebServiceLog>> GetByActionAsync(ServiceLogAction action);

    /// <summary>
    /// جستجوی لاگ‌ها
    /// </summary>
    Task<IEnumerable<WebServiceLog>> SearchAsync(string searchTerm, DateTime? fromDate = null, DateTime? toDate = null);
}

/// <summary>
/// اینترفیس ریپازیتوری Job های Provisioning
/// </summary>
public interface IWebProvisioningJobRepository : IGenericRepository<WebProvisioningJob>
{
    /// <summary>
    /// دریافت با جزئیات
    /// </summary>
    Task<WebProvisioningJob?> GetWithDetailsAsync(int id);

    /// <summary>
    /// دریافت Job های یک سرویس
    /// </summary>
    Task<IEnumerable<WebProvisioningJob>> GetByServiceIdAsync(int serviceId);

    /// <summary>
    /// دریافت Job های در صف
    /// </summary>
    Task<IEnumerable<WebProvisioningJob>> GetQueuedJobsAsync();

    /// <summary>
    /// دریافت Job های ناموفق
    /// </summary>
    Task<IEnumerable<WebProvisioningJob>> GetFailedJobsAsync();

    /// <summary>
    /// دریافت Job های در حال پردازش
    /// </summary>
    Task<IEnumerable<WebProvisioningJob>> GetProcessingJobsAsync();

    /// <summary>
    /// دریافت Job بعدی برای پردازش
    /// </summary>
    Task<WebProvisioningJob?> GetNextJobAsync();

    /// <summary>
    /// دریافت آخرین Job های یک سرویس
    /// </summary>
    Task<IEnumerable<WebProvisioningJob>> GetRecentByServiceIdAsync(int serviceId, int count = 5);

    /// <summary>
    /// به‌روزرسانی وضعیت Job
    /// </summary>
    Task UpdateStatusAsync(int jobId, ProvisioningJobStatus status, string? errorMessage = null, string? resultData = null);
}
