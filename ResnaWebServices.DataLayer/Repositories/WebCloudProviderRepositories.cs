using Microsoft.EntityFrameworkCore;
using ResnaWebServices.DataLayer.Context;
using ResnaWebServices.DataLayer.Entities;
using ResnaWebServices.DataLayer.Interfaces;

namespace ResnaWebServices.DataLayer.Repositories;

/// <summary>
/// ریپازیتوری نوع CloudProvider
/// </summary>
public class WebCloudProviderTypeRepository : GenericRepository<WebCloudProviderType>, IWebCloudProviderTypeRepository
{
    public WebCloudProviderTypeRepository(ApplicationDbContext context) : base(context)
    {
    }

    /// <summary>
    /// دریافت با کلید
    /// </summary>
    public async Task<WebCloudProviderType?> GetByKeyAsync(string key)
    {
        return await _dbSet
            .FirstOrDefaultAsync(x => x.Key == key && !x.IsDeleted);
    }

    /// <summary>
    /// دریافت همه فعال‌ها
    /// </summary>
    public async Task<IEnumerable<WebCloudProviderType>> GetAllActiveAsync()
    {
        return await _dbSet
            .Where(x => x.IsActive && !x.IsDeleted)
            .OrderBy(x => x.DisplayOrder)
            .ToListAsync();
    }

    /// <summary>
    /// دریافت با تعداد Provider ها
    /// </summary>
    public async Task<IEnumerable<WebCloudProviderType>> GetAllWithCountsAsync()
    {
        return await _dbSet
            .Where(x => !x.IsDeleted)
            .Include(x => x.CloudProviders.Where(p => !p.IsDeleted))
            .OrderBy(x => x.DisplayOrder)
            .ToListAsync();
    }
}

/// <summary>
/// ریپازیتوری CloudProvider
/// </summary>
public class WebCloudProviderRepository : GenericRepository<WebCloudProvider>, IWebCloudProviderRepository
{
    public WebCloudProviderRepository(ApplicationDbContext context) : base(context)
    {
    }

    /// <summary>
    /// دریافت با جزئیات کامل
    /// </summary>
    public async Task<WebCloudProvider?> GetWithDetailsAsync(int id)
    {
        return await _dbSet
            .Include(x => x.Type)
            .Include(x => x.Credential)
            .Include(x => x.Nodes.Where(n => !n.IsDeleted))
            .Include(x => x.ProductMappings.Where(m => !m.IsDeleted))
                .ThenInclude(m => m.ProductItem)
            .FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted);
    }

    /// <summary>
    /// دریافت همه با جزئیات
    /// </summary>
    public async Task<IEnumerable<WebCloudProvider>> GetAllWithDetailsAsync()
    {
        return await _dbSet
            .Where(x => !x.IsDeleted)
            .Include(x => x.Type)
            .Include(x => x.Services.Where(s => !s.IsDeleted))
            .OrderByDescending(x => x.Priority)
            .ThenBy(x => x.Name)
            .ToListAsync();
    }

    /// <summary>
    /// دریافت با نام
    /// </summary>
    public async Task<WebCloudProvider?> GetByNameAsync(string name)
    {
        return await _dbSet
            .Include(x => x.Type)
            .FirstOrDefaultAsync(x => x.Name == name && !x.IsDeleted);
    }

    /// <summary>
    /// دریافت بر اساس نوع
    /// </summary>
    public async Task<IEnumerable<WebCloudProvider>> GetByTypeAsync(int typeId)
    {
        return await _dbSet
            .Where(x => x.TypeId == typeId && !x.IsDeleted)
            .Include(x => x.Type)
            .OrderByDescending(x => x.Priority)
            .ToListAsync();
    }

    /// <summary>
    /// دریافت بر اساس کلید نوع
    /// </summary>
    public async Task<IEnumerable<WebCloudProvider>> GetByTypeKeyAsync(string typeKey)
    {
        return await _dbSet
            .Where(x => x.Type.Key == typeKey && !x.IsDeleted)
            .Include(x => x.Type)
            .OrderByDescending(x => x.Priority)
            .ToListAsync();
    }

    /// <summary>
    /// دریافت همه فعال‌ها
    /// </summary>
    public async Task<IEnumerable<WebCloudProvider>> GetAllActiveAsync()
    {
        return await _dbSet
            .Where(x => x.IsActive && !x.IsDeleted)
            .Include(x => x.Type)
            .OrderByDescending(x => x.Priority)
            .ToListAsync();
    }

    /// <summary>
    /// دریافت Provider های با ظرفیت
    /// </summary>
    public async Task<IEnumerable<WebCloudProvider>> GetWithAvailableCapacityAsync()
    {
        return await _dbSet
            .Where(x => x.IsActive && !x.IsDeleted && x.IsHealthy && x.AllowAutoAssign)
            .Where(x => x.MaxCapacity - x.UsedCapacity - x.ReservedCapacity > 0)
            .Include(x => x.Type)
            .OrderByDescending(x => x.Priority)
            .ThenByDescending(x => x.MaxCapacity - x.UsedCapacity - x.ReservedCapacity)
            .ToListAsync();
    }

    /// <summary>
    /// دریافت Provider های مجاز برای یک محصول
    /// </summary>
    public async Task<IEnumerable<WebCloudProvider>> GetForProductItemAsync(int productItemId)
    {
        // ابتدا بررسی مپینگ‌ها
        var mappedProviderIds = await _context.Set<WebProductItemCloudProvider>()
            .Where(m => m.ProductItemId == productItemId && m.IsActive && !m.IsDeleted)
            .Select(m => m.CloudProviderId)
            .ToListAsync();

        if (mappedProviderIds.Any())
        {
            return await _dbSet
                .Where(x => mappedProviderIds.Contains(x.Id) && x.IsActive && !x.IsDeleted && x.IsHealthy)
                .Where(x => x.MaxCapacity - x.UsedCapacity - x.ReservedCapacity > 0)
                .Include(x => x.Type)
                .OrderByDescending(x => x.Priority)
                .ToListAsync();
        }

        // اگر مپینگ نداشت، همه Provider های فعال با ظرفیت
        return await GetWithAvailableCapacityAsync();
    }

    /// <summary>
    /// دریافت Provider پیش‌فرض
    /// </summary>
    public async Task<WebCloudProvider?> GetDefaultAsync()
    {
        return await _dbSet
            .Where(x => x.IsDefault && x.IsActive && !x.IsDeleted)
            .Include(x => x.Type)
            .FirstOrDefaultAsync();
    }

    /// <summary>
    /// دریافت Provider پیش‌فرض برای نوع خاص
    /// </summary>
    public async Task<WebCloudProvider?> GetDefaultByTypeAsync(int typeId)
    {
        return await _dbSet
            .Where(x => x.TypeId == typeId && x.IsDefault && x.IsActive && !x.IsDeleted)
            .Include(x => x.Type)
            .FirstOrDefaultAsync();
    }

    /// <summary>
    /// بررسی یکتا بودن نام
    /// </summary>
    public async Task<bool> IsNameUniqueAsync(string name, int? excludeId = null)
    {
        var query = _dbSet.Where(x => x.Name == name && !x.IsDeleted);
        if (excludeId.HasValue)
            query = query.Where(x => x.Id != excludeId.Value);
        return !await query.AnyAsync();
    }

    /// <summary>
    /// رزرو ظرفیت
    /// </summary>
    public async Task<bool> ReserveCapacityAsync(int providerId)
    {
        var provider = await _dbSet.FindAsync(providerId);
        if (provider == null || !provider.HasCapacity)
            return false;

        provider.ReservedCapacity++;
        provider.ModifiedDate = DateTime.Now;
        return true;
    }

    /// <summary>
    /// تأیید استفاده از ظرفیت
    /// </summary>
    public async Task CommitCapacityAsync(int providerId)
    {
        var provider = await _dbSet.FindAsync(providerId);
        if (provider == null) return;

        provider.ReservedCapacity = Math.Max(0, provider.ReservedCapacity - 1);
        provider.UsedCapacity++;
        provider.ModifiedDate = DateTime.Now;
    }

    /// <summary>
    /// آزاد کردن ظرفیت رزرو شده
    /// </summary>
    public async Task ReleaseReservedCapacityAsync(int providerId)
    {
        var provider = await _dbSet.FindAsync(providerId);
        if (provider == null) return;

        provider.ReservedCapacity = Math.Max(0, provider.ReservedCapacity - 1);
        provider.ModifiedDate = DateTime.Now;
    }

    /// <summary>
    /// آزاد کردن ظرفیت استفاده شده
    /// </summary>
    public async Task ReleaseUsedCapacityAsync(int providerId)
    {
        var provider = await _dbSet.FindAsync(providerId);
        if (provider == null) return;

        provider.UsedCapacity = Math.Max(0, provider.UsedCapacity - 1);
        provider.ModifiedDate = DateTime.Now;
    }

    /// <summary>
    /// به‌روزرسانی وضعیت سلامت
    /// </summary>
    public async Task UpdateHealthStatusAsync(int providerId, bool isHealthy, string? errorMessage = null)
    {
        var provider = await _dbSet.FindAsync(providerId);
        if (provider == null) return;

        provider.IsHealthy = isHealthy;
        provider.LastHealthCheck = DateTime.Now;
        provider.LastError = errorMessage;
        provider.ConsecutiveFailures = isHealthy ? 0 : provider.ConsecutiveFailures + 1;
        provider.ModifiedDate = DateTime.Now;
    }
}

/// <summary>
/// ریپازیتوری نود CloudProvider
/// </summary>
public class WebCloudProviderNodeRepository : GenericRepository<WebCloudProviderNode>, IWebCloudProviderNodeRepository
{
    public WebCloudProviderNodeRepository(ApplicationDbContext context) : base(context)
    {
    }

    /// <summary>
    /// دریافت نودهای یک Provider
    /// </summary>
    public async Task<IEnumerable<WebCloudProviderNode>> GetByProviderIdAsync(int providerId)
    {
        return await _dbSet
            .Where(x => x.CloudProviderId == providerId && !x.IsDeleted)
            .OrderByDescending(x => x.Priority)
            .ToListAsync();
    }

    /// <summary>
    /// دریافت نودهای فعال یک Provider
    /// </summary>
    public async Task<IEnumerable<WebCloudProviderNode>> GetActiveByProviderIdAsync(int providerId)
    {
        return await _dbSet
            .Where(x => x.CloudProviderId == providerId && x.IsActive && !x.IsDeleted)
            .OrderByDescending(x => x.Priority)
            .ToListAsync();
    }

    /// <summary>
    /// دریافت نودهای با ظرفیت
    /// </summary>
    public async Task<IEnumerable<WebCloudProviderNode>> GetWithAvailableCapacityAsync(int providerId)
    {
        return await _dbSet
            .Where(x => x.CloudProviderId == providerId && x.IsActive && !x.IsDeleted && x.IsOnline && x.AllowAutoAssign)
            .Where(x => x.MaxCapacity - x.UsedCapacity > 0)
            .OrderByDescending(x => x.Priority)
            .ThenByDescending(x => x.MaxCapacity - x.UsedCapacity)
            .ToListAsync();
    }
}

/// <summary>
/// ریپازیتوری اطلاعات احراز هویت CloudProvider
/// </summary>
public class WebCloudProviderCredentialRepository : GenericRepository<WebCloudProviderCredential>, IWebCloudProviderCredentialRepository
{
    public WebCloudProviderCredentialRepository(ApplicationDbContext context) : base(context)
    {
    }

    /// <summary>
    /// دریافت با شناسه Provider
    /// </summary>
    public async Task<WebCloudProviderCredential?> GetByProviderIdAsync(int providerId)
    {
        return await _dbSet
            .FirstOrDefaultAsync(x => x.CloudProviderId == providerId && !x.IsDeleted);
    }
}

/// <summary>
/// ریپازیتوری مپینگ محصول به CloudProvider
/// </summary>
public class WebProductItemCloudProviderRepository : GenericRepository<WebProductItemCloudProvider>, IWebProductItemCloudProviderRepository
{
    public WebProductItemCloudProviderRepository(ApplicationDbContext context) : base(context)
    {
    }

    /// <summary>
    /// دریافت با جزئیات
    /// </summary>
    public async Task<WebProductItemCloudProvider?> GetWithDetailsAsync(int id)
    {
        return await _dbSet
            .Include(x => x.ProductItem)
            .Include(x => x.CloudProvider)
                .ThenInclude(p => p.Type)
            .Include(x => x.DefaultNode)
            .FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted);
    }

    /// <summary>
    /// دریافت مپینگ‌های یک محصول
    /// </summary>
    public async Task<IEnumerable<WebProductItemCloudProvider>> GetByProductItemIdAsync(int productItemId)
    {
        return await _dbSet
            .Where(x => x.ProductItemId == productItemId && !x.IsDeleted)
            .Include(x => x.CloudProvider)
                .ThenInclude(p => p.Type)
            .Include(x => x.DefaultNode)
            .OrderByDescending(x => x.Priority)
            .ToListAsync();
    }

    /// <summary>
    /// دریافت مپینگ‌های فعال یک محصول
    /// </summary>
    public async Task<IEnumerable<WebProductItemCloudProvider>> GetActiveByProductItemIdAsync(int productItemId)
    {
        return await _dbSet
            .Where(x => x.ProductItemId == productItemId && x.IsActive && !x.IsDeleted)
            .Include(x => x.CloudProvider)
                .ThenInclude(p => p.Type)
            .OrderByDescending(x => x.Priority)
            .ToListAsync();
    }

    /// <summary>
    /// دریافت مپینگ‌های یک Provider
    /// </summary>
    public async Task<IEnumerable<WebProductItemCloudProvider>> GetByProviderIdAsync(int providerId)
    {
        return await _dbSet
            .Where(x => x.CloudProviderId == providerId && !x.IsDeleted)
            .Include(x => x.ProductItem)
            .OrderByDescending(x => x.Priority)
            .ToListAsync();
    }

    /// <summary>
    /// دریافت مپینگ خاص
    /// </summary>
    public async Task<WebProductItemCloudProvider?> GetMappingAsync(int productItemId, int providerId)
    {
        return await _dbSet
            .FirstOrDefaultAsync(x => x.ProductItemId == productItemId && x.CloudProviderId == providerId && !x.IsDeleted);
    }

    /// <summary>
    /// بررسی وجود مپینگ
    /// </summary>
    public async Task<bool> MappingExistsAsync(int productItemId, int providerId, int? excludeId = null)
    {
        var query = _dbSet.Where(x => x.ProductItemId == productItemId && x.CloudProviderId == providerId && !x.IsDeleted);
        if (excludeId.HasValue)
            query = query.Where(x => x.Id != excludeId.Value);
        return await query.AnyAsync();
    }
}
