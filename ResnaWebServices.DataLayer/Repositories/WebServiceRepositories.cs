using Microsoft.EntityFrameworkCore;
using ResnaWebServices.DataLayer.Context;
using ResnaWebServices.DataLayer.Entities;
using ResnaWebServices.DataLayer.Interfaces;

namespace ResnaWebServices.DataLayer.Repositories;

/// <summary>
/// ریپازیتوری وضعیت سرویس
/// </summary>
public class WebServiceStatusRepository : GenericRepository<WebServiceStatus>, IWebServiceStatusRepository
{
    public WebServiceStatusRepository(ApplicationDbContext context) : base(context)
    {
    }

    /// <summary>
    /// دریافت با کلید
    /// </summary>
    public async Task<WebServiceStatus?> GetByKeyAsync(string key)
    {
        return await _dbSet
            .FirstOrDefaultAsync(x => x.Key == key && !x.IsDeleted);
    }

    /// <summary>
    /// دریافت همه فعال‌ها
    /// </summary>
    public async Task<IEnumerable<WebServiceStatus>> GetAllActiveAsync()
    {
        return await _dbSet
            .Where(x => x.IsActive && !x.IsDeleted)
            .OrderBy(x => x.DisplayOrder)
            .ToListAsync();
    }
}

/// <summary>
/// ریپازیتوری سرویس
/// </summary>
public class WebServiceRepository : GenericRepository<WebService>, IWebServiceRepository
{
    public WebServiceRepository(ApplicationDbContext context) : base(context)
    {
    }

    /// <summary>
    /// دریافت با جزئیات کامل
    /// </summary>
    public async Task<WebService?> GetWithDetailsAsync(int id)
    {
        return await _dbSet
            .Include(x => x.User)
            .Include(x => x.ProductItem)
                .ThenInclude(p => p.WebProduct)
                    .ThenInclude(pr => pr.Category)
            .Include(x => x.Status)
            .Include(x => x.CloudProvider)
                .ThenInclude(cp => cp!.Type)
            .Include(x => x.CloudProviderNode)
            .Include(x => x.OrderItem)
                .ThenInclude(oi => oi.Order)
            .Include(x => x.Credentials.Where(c => !c.IsDeleted))
            .Include(x => x.Logs.Where(l => !l.IsDeleted).OrderByDescending(l => l.CreatedDate).Take(20))
            .FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted);
    }

    /// <summary>
    /// دریافت با شماره سرویس
    /// </summary>
    public async Task<WebService?> GetByServiceNumberAsync(string serviceNumber)
    {
        return await _dbSet
            .Include(x => x.User)
            .Include(x => x.ProductItem)
            .Include(x => x.Status)
            .Include(x => x.CloudProvider)
            .FirstOrDefaultAsync(x => x.ServiceNumber == serviceNumber && !x.IsDeleted);
    }

    /// <summary>
    /// دریافت همه با جزئیات
    /// </summary>
    public async Task<IEnumerable<WebService>> GetAllWithDetailsAsync()
    {
        return await _dbSet
            .Where(x => !x.IsDeleted)
            .Include(x => x.User)
            .Include(x => x.ProductItem)
                .ThenInclude(p => p.WebProduct)
            .Include(x => x.Status)
            .Include(x => x.CloudProvider)
                .ThenInclude(cp => cp!.Type)
            .OrderByDescending(x => x.CreatedDate)
            .ToListAsync();
    }

    /// <summary>
    /// دریافت سرویس‌های یک کاربر
    /// </summary>
    public async Task<IEnumerable<WebService>> GetByUserIdAsync(int userId)
    {
        return await _dbSet
            .Where(x => x.UserId == userId && !x.IsDeleted)
            .Include(x => x.ProductItem)
                .ThenInclude(p => p.WebProduct)
                    .ThenInclude(pr => pr.Category)
            .Include(x => x.Status)
            .Include(x => x.CloudProvider)
            .OrderByDescending(x => x.CreatedDate)
            .ToListAsync();
    }

    /// <summary>
    /// دریافت سرویس‌های با وضعیت خاص
    /// </summary>
    public async Task<IEnumerable<WebService>> GetByStatusAsync(string statusKey)
    {
        return await _dbSet
            .Where(x => x.Status.Key == statusKey && !x.IsDeleted)
            .Include(x => x.User)
            .Include(x => x.ProductItem)
            .Include(x => x.Status)
            .Include(x => x.CloudProvider)
            .OrderByDescending(x => x.CreatedDate)
            .ToListAsync();
    }

    /// <summary>
    /// دریافت سرویس‌های یک Provider
    /// </summary>
    public async Task<IEnumerable<WebService>> GetByProviderIdAsync(int providerId)
    {
        return await _dbSet
            .Where(x => x.CloudProviderId == providerId && !x.IsDeleted)
            .Include(x => x.User)
            .Include(x => x.ProductItem)
            .Include(x => x.Status)
            .OrderByDescending(x => x.CreatedDate)
            .ToListAsync();
    }

    /// <summary>
    /// دریافت سرویس‌های منتظر Provider
    /// </summary>
    public async Task<IEnumerable<WebService>> GetPendingProviderAsync()
    {
        return await _dbSet
            .Where(x => x.Status.Key == ServiceStatusKeys.PendingProvider && !x.IsDeleted)
            .Include(x => x.User)
            .Include(x => x.ProductItem)
            .Include(x => x.Status)
            .OrderBy(x => x.CreatedDate)
            .ToListAsync();
    }

    /// <summary>
    /// دریافت سرویس‌های در حال انقضا
    /// </summary>
    public async Task<IEnumerable<WebService>> GetExpiringServicesAsync(int daysUntilExpiry)
    {
        var expiryDate = DateTime.Now.AddDays(daysUntilExpiry);
        return await _dbSet
            .Where(x => x.Status.Key == ServiceStatusKeys.Active && !x.IsDeleted)
            .Where(x => x.ExpiryDate.HasValue && x.ExpiryDate.Value <= expiryDate && x.ExpiryDate.Value > DateTime.Now)
            .Include(x => x.User)
            .Include(x => x.ProductItem)
            .Include(x => x.Status)
            .OrderBy(x => x.ExpiryDate)
            .ToListAsync();
    }

    /// <summary>
    /// دریافت سرویس‌های منقضی شده
    /// </summary>
    public async Task<IEnumerable<WebService>> GetExpiredServicesAsync()
    {
        return await _dbSet
            .Where(x => x.Status.Key == ServiceStatusKeys.Active && !x.IsDeleted)
            .Where(x => x.ExpiryDate.HasValue && x.ExpiryDate.Value < DateTime.Now)
            .Include(x => x.User)
            .Include(x => x.ProductItem)
            .Include(x => x.Status)
            .OrderBy(x => x.ExpiryDate)
            .ToListAsync();
    }

    /// <summary>
    /// تولید شماره سرویس یکتا
    /// </summary>
    public async Task<string> GenerateServiceNumberAsync()
    {
        var today = DateTime.Now;
        var prefix = $"SRV-{today:yyyyMMdd}";
        
        var lastService = await _dbSet
            .Where(x => x.ServiceNumber.StartsWith(prefix))
            .OrderByDescending(x => x.ServiceNumber)
            .FirstOrDefaultAsync();

        if (lastService == null)
            return $"{prefix}-0001";

        var lastNumber = lastService.ServiceNumber.Split('-').Last();
        if (int.TryParse(lastNumber, out int number))
            return $"{prefix}-{(number + 1):D4}";

        return $"{prefix}-0001";
    }

    /// <summary>
    /// دریافت تعداد سرویس‌ها بر اساس وضعیت
    /// </summary>
    public async Task<Dictionary<string, int>> GetCountsByStatusAsync()
    {
        return await _dbSet
            .Where(x => !x.IsDeleted)
            .GroupBy(x => x.Status.Key)
            .Select(g => new { Key = g.Key, Count = g.Count() })
            .ToDictionaryAsync(x => x.Key, x => x.Count);
    }

    /// <summary>
    /// جستجوی سرویس‌ها
    /// </summary>
    public async Task<IEnumerable<WebService>> SearchAsync(string searchTerm)
    {
        var term = searchTerm.ToLower();
        return await _dbSet
            .Where(x => !x.IsDeleted)
            .Where(x => x.ServiceNumber.ToLower().Contains(term) ||
                       (x.Domain != null && x.Domain.ToLower().Contains(term)) ||
                       (x.IpAddress != null && x.IpAddress.Contains(term)) ||
                       (x.User.Username.ToLower().Contains(term)) ||
                       (x.User.Email.ToLower().Contains(term)))
            .Include(x => x.User)
            .Include(x => x.ProductItem)
            .Include(x => x.Status)
            .Include(x => x.CloudProvider)
            .OrderByDescending(x => x.CreatedDate)
            .Take(50)
            .ToListAsync();
    }

    /// <summary>
    /// بررسی وجود شماره سرویس
    /// </summary>
    public async Task<bool> ExistsByServiceNumberAsync(string serviceNumber)
    {
        return await _dbSet.AnyAsync(x => x.ServiceNumber == serviceNumber);
    }

    /// <summary>
    /// دریافت سرویس‌های مرتبط با یک سفارش
    /// </summary>
    public async Task<IEnumerable<WebService>> GetByOrderIdAsync(int orderId)
    {
        return await _dbSet
            .Where(x => x.OrderItem != null && x.OrderItem.OrderId == orderId && !x.IsDeleted)
            .Include(x => x.Status)
            .Include(x => x.ProductItem)
            .OrderByDescending(x => x.CreatedDate)
            .ToListAsync();
    }
}

/// <summary>
/// ریپازیتوری اطلاعات دسترسی سرویس
/// </summary>
public class WebServiceCredentialRepository : GenericRepository<WebServiceCredential>, IWebServiceCredentialRepository
{
    public WebServiceCredentialRepository(ApplicationDbContext context) : base(context)
    {
    }

    /// <summary>
    /// دریافت اطلاعات دسترسی یک سرویس
    /// </summary>
    public async Task<IEnumerable<WebServiceCredential>> GetByServiceIdAsync(int serviceId)
    {
        return await _dbSet
            .Where(x => x.ServiceId == serviceId && !x.IsDeleted)
            .OrderBy(x => x.DisplayOrder)
            .ToListAsync();
    }

    /// <summary>
    /// دریافت با نوع خاص
    /// </summary>
    public async Task<WebServiceCredential?> GetByTypeAsync(int serviceId, ServiceCredentialType type)
    {
        return await _dbSet
            .FirstOrDefaultAsync(x => x.ServiceId == serviceId && x.CredentialType == type && !x.IsDeleted);
    }

    /// <summary>
    /// علامت‌گذاری به عنوان مشاهده شده
    /// </summary>
    public async Task MarkAsViewedAsync(int credentialId, int userId)
    {
        var credential = await _dbSet.FindAsync(credentialId);
        if (credential == null) return;

        credential.IsViewed = true;
        credential.ViewedDate = DateTime.Now;
        credential.ViewedByUserId = userId;
        credential.ModifiedDate = DateTime.Now;
    }
}

/// <summary>
/// ریپازیتوری لاگ سرویس
/// </summary>
public class WebServiceLogRepository : GenericRepository<WebServiceLog>, IWebServiceLogRepository
{
    public WebServiceLogRepository(ApplicationDbContext context) : base(context)
    {
    }

    /// <summary>
    /// دریافت لاگ‌های یک سرویس
    /// </summary>
    public async Task<IEnumerable<WebServiceLog>> GetByServiceIdAsync(int serviceId)
    {
        return await _dbSet
            .Where(x => x.ServiceId == serviceId && !x.IsDeleted)
            .Include(x => x.User)
            .OrderByDescending(x => x.CreatedDate)
            .ToListAsync();
    }

    /// <summary>
    /// دریافت آخرین لاگ‌های یک سرویس
    /// </summary>
    public async Task<IEnumerable<WebServiceLog>> GetRecentByServiceIdAsync(int serviceId, int count = 10)
    {
        return await _dbSet
            .Where(x => x.ServiceId == serviceId && !x.IsDeleted)
            .Include(x => x.User)
            .OrderByDescending(x => x.CreatedDate)
            .Take(count)
            .ToListAsync();
    }

    /// <summary>
    /// دریافت لاگ‌ها با نوع خاص
    /// </summary>
    public async Task<IEnumerable<WebServiceLog>> GetByActionAsync(ServiceLogAction action)
    {
        return await _dbSet
            .Where(x => x.Action == action && !x.IsDeleted)
            .Include(x => x.Service)
            .Include(x => x.User)
            .OrderByDescending(x => x.CreatedDate)
            .ToListAsync();
    }

    /// <summary>
    /// جستجوی لاگ‌ها
    /// </summary>
    public async Task<IEnumerable<WebServiceLog>> SearchAsync(string searchTerm, DateTime? fromDate = null, DateTime? toDate = null)
    {
        var query = _dbSet.Where(x => !x.IsDeleted);

        if (!string.IsNullOrEmpty(searchTerm))
        {
            var term = searchTerm.ToLower();
            query = query.Where(x => x.Message.ToLower().Contains(term) ||
                                    (x.ErrorMessage != null && x.ErrorMessage.ToLower().Contains(term)));
        }

        if (fromDate.HasValue)
            query = query.Where(x => x.CreatedDate >= fromDate.Value);

        if (toDate.HasValue)
            query = query.Where(x => x.CreatedDate <= toDate.Value.AddDays(1));

        return await query
            .Include(x => x.Service)
            .Include(x => x.User)
            .OrderByDescending(x => x.CreatedDate)
            .Take(100)
            .ToListAsync();
    }
}

/// <summary>
/// ریپازیتوری Job های Provisioning
/// </summary>
public class WebProvisioningJobRepository : GenericRepository<WebProvisioningJob>, IWebProvisioningJobRepository
{
    public WebProvisioningJobRepository(ApplicationDbContext context) : base(context)
    {
    }

    /// <summary>
    /// دریافت با جزئیات
    /// </summary>
    public async Task<WebProvisioningJob?> GetWithDetailsAsync(int id)
    {
        return await _dbSet
            .Include(x => x.Service)
                .ThenInclude(s => s.User)
            .Include(x => x.Service)
                .ThenInclude(s => s.ProductItem)
            .Include(x => x.CreatedByUser)
            .FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted);
    }

    /// <summary>
    /// دریافت Job های یک سرویس
    /// </summary>
    public async Task<IEnumerable<WebProvisioningJob>> GetByServiceIdAsync(int serviceId)
    {
        return await _dbSet
            .Where(x => x.ServiceId == serviceId && !x.IsDeleted)
            .Include(x => x.CreatedByUser)
            .OrderByDescending(x => x.CreatedDate)
            .ToListAsync();
    }

    /// <summary>
    /// دریافت Job های در صف
    /// </summary>
    public async Task<IEnumerable<WebProvisioningJob>> GetQueuedJobsAsync()
    {
        return await _dbSet
            .Where(x => x.Status == ProvisioningJobStatus.Queued && !x.IsDeleted)
            .Where(x => !x.ScheduledAt.HasValue || x.ScheduledAt <= DateTime.Now)
            .Include(x => x.Service)
                .ThenInclude(s => s.ProductItem)
            .Include(x => x.Service)
                .ThenInclude(s => s.CloudProvider)
            .OrderBy(x => x.Priority)
            .ThenBy(x => x.CreatedDate)
            .ToListAsync();
    }

    /// <summary>
    /// دریافت Job های ناموفق
    /// </summary>
    public async Task<IEnumerable<WebProvisioningJob>> GetFailedJobsAsync()
    {
        return await _dbSet
            .Where(x => x.Status == ProvisioningJobStatus.Failed && !x.IsDeleted)
            .Include(x => x.Service)
                .ThenInclude(s => s.User)
            .Include(x => x.Service)
                .ThenInclude(s => s.ProductItem)
            .OrderByDescending(x => x.CompletedAt ?? x.CreatedDate)
            .ToListAsync();
    }

    /// <summary>
    /// دریافت Job های در حال پردازش
    /// </summary>
    public async Task<IEnumerable<WebProvisioningJob>> GetProcessingJobsAsync()
    {
        return await _dbSet
            .Where(x => x.Status == ProvisioningJobStatus.Processing && !x.IsDeleted)
            .Include(x => x.Service)
            .OrderBy(x => x.StartedAt)
            .ToListAsync();
    }

    /// <summary>
    /// دریافت Job بعدی برای پردازش
    /// </summary>
    public async Task<WebProvisioningJob?> GetNextJobAsync()
    {
        return await _dbSet
            .Where(x => x.Status == ProvisioningJobStatus.Queued && !x.IsDeleted)
            .Where(x => !x.ScheduledAt.HasValue || x.ScheduledAt <= DateTime.Now)
            .Include(x => x.Service)
                .ThenInclude(s => s.ProductItem)
            .Include(x => x.Service)
                .ThenInclude(s => s.CloudProvider)
            .OrderBy(x => x.Priority)
            .ThenBy(x => x.CreatedDate)
            .FirstOrDefaultAsync();
    }

    /// <summary>
    /// دریافت آخرین Job های یک سرویس
    /// </summary>
    public async Task<IEnumerable<WebProvisioningJob>> GetRecentByServiceIdAsync(int serviceId, int count = 5)
    {
        return await _dbSet
            .Where(x => x.ServiceId == serviceId && !x.IsDeleted)
            .OrderByDescending(x => x.CreatedDate)
            .Take(count)
            .ToListAsync();
    }

    /// <summary>
    /// به‌روزرسانی وضعیت Job
    /// </summary>
    public async Task UpdateStatusAsync(int jobId, ProvisioningJobStatus status, string? errorMessage = null, string? resultData = null)
    {
        var job = await _dbSet.FindAsync(jobId);
        if (job == null) return;

        job.Status = status;
        job.ModifiedDate = DateTime.Now;

        if (status == ProvisioningJobStatus.Processing)
            job.StartedAt = DateTime.Now;
        else if (status == ProvisioningJobStatus.Completed || status == ProvisioningJobStatus.Failed)
            job.CompletedAt = DateTime.Now;

        if (!string.IsNullOrEmpty(errorMessage))
            job.ErrorMessage = errorMessage;

        if (!string.IsNullOrEmpty(resultData))
            job.ResultData = resultData;
    }
}
