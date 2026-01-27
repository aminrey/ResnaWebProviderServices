using Microsoft.EntityFrameworkCore;
using ResnaWebServices.DataLayer.Context;
using ResnaWebServices.DataLayer.Entities;
using ResnaWebServices.DataLayer.Interfaces;

namespace ResnaWebServices.DataLayer.Repositories;

/// <summary>
/// ریپازیتوری نوع پنل سرویس
/// </summary>
public class WebServicePanelTypeRepository : GenericRepository<WebServicePanelType>, IWebServicePanelTypeRepository
{
    public WebServicePanelTypeRepository(ApplicationDbContext context) : base(context)
    {
    }

    /// <summary>
    /// دریافت با کلید
    /// </summary>
    public async Task<WebServicePanelType?> GetByKeyAsync(string key)
    {
        return await _dbSet
            .FirstOrDefaultAsync(x => x.Key == key && !x.IsDeleted);
    }

    /// <summary>
    /// دریافت همه فعال‌ها
    /// </summary>
    public async Task<IEnumerable<WebServicePanelType>> GetAllActiveAsync()
    {
        return await _dbSet
            .Where(x => x.IsActive && !x.IsDeleted)
            .OrderBy(x => x.DisplayOrder)
            .ToListAsync();
    }

    /// <summary>
    /// دریافت با تعداد پنل‌ها
    /// </summary>
    public async Task<IEnumerable<WebServicePanelType>> GetAllWithCountsAsync()
    {
        return await _dbSet
            .Where(x => !x.IsDeleted)
            .Include(x => x.ServicePanels.Where(p => !p.IsDeleted))
            .OrderBy(x => x.DisplayOrder)
            .ToListAsync();
    }
}

/// <summary>
/// ریپازیتوری پنل سرویس
/// </summary>
public class WebServicePanelRepository : GenericRepository<WebServicePanel>, IWebServicePanelRepository
{
    public WebServicePanelRepository(ApplicationDbContext context) : base(context)
    {
    }

    /// <summary>
    /// دریافت با جزئیات کامل
    /// </summary>
    public async Task<WebServicePanel?> GetWithDetailsAsync(int id)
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
    public async Task<IEnumerable<WebServicePanel>> GetAllWithDetailsAsync()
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
    public async Task<WebServicePanel?> GetByNameAsync(string name)
    {
        return await _dbSet
            .Include(x => x.Type)
            .FirstOrDefaultAsync(x => x.Name == name && !x.IsDeleted);
    }

    /// <summary>
    /// دریافت بر اساس نوع
    /// </summary>
    public async Task<IEnumerable<WebServicePanel>> GetByTypeAsync(int typeId)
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
    public async Task<IEnumerable<WebServicePanel>> GetByTypeKeyAsync(string typeKey)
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
    public async Task<IEnumerable<WebServicePanel>> GetAllActiveAsync()
    {
        return await _dbSet
            .Where(x => x.IsActive && !x.IsDeleted)
            .Include(x => x.Type)
            .OrderByDescending(x => x.Priority)
            .ToListAsync();
    }

    /// <summary>
    /// دریافت همه پنل‌های فعال (alias)
    /// </summary>
    public async Task<IEnumerable<WebServicePanel>> GetActivePanelsAsync()
    {
        return await GetAllActiveAsync();
    }

    /// <summary>
    /// دریافت پنل‌های با ظرفیت
    /// </summary>
    public async Task<IEnumerable<WebServicePanel>> GetWithAvailableCapacityAsync()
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
    /// دریافت پنل‌های مجاز برای یک محصول
    /// </summary>
    public async Task<IEnumerable<WebServicePanel>> GetForProductItemAsync(int productItemId)
    {
        // ابتدا بررسی مپینگ‌ها
        var mappedPanelIds = await _context.Set<WebProductItemServicePanel>()
            .Where(m => m.ProductItemId == productItemId && m.IsActive && !m.IsDeleted)
            .Select(m => m.ServicePanelId)
            .ToListAsync();

        if (mappedPanelIds.Any())
        {
            return await _dbSet
                .Where(x => mappedPanelIds.Contains(x.Id) && x.IsActive && !x.IsDeleted && x.IsHealthy)
                .Where(x => x.MaxCapacity - x.UsedCapacity - x.ReservedCapacity > 0)
                .Include(x => x.Type)
                .OrderByDescending(x => x.Priority)
                .ToListAsync();
        }

        // اگر مپینگ نداشت، همه پنل‌های فعال با ظرفیت
        return await GetWithAvailableCapacityAsync();
    }

    /// <summary>
    /// دریافت پنل پیش‌فرض
    /// </summary>
    public async Task<WebServicePanel?> GetDefaultAsync()
    {
        return await _dbSet
            .Where(x => x.IsDefault && x.IsActive && !x.IsDeleted)
            .Include(x => x.Type)
            .FirstOrDefaultAsync();
    }

    /// <summary>
    /// دریافت پنل پیش‌فرض برای نوع خاص
    /// </summary>
    public async Task<WebServicePanel?> GetDefaultByTypeAsync(int typeId)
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
    public async Task<bool> ReserveCapacityAsync(int panelId)
    {
        var panel = await _dbSet.FindAsync(panelId);
        if (panel == null || !panel.HasCapacity)
            return false;

        panel.ReservedCapacity++;
        panel.ModifiedDate = DateTime.Now;
        return true;
    }

    /// <summary>
    /// تأیید استفاده از ظرفیت
    /// </summary>
    public async Task CommitCapacityAsync(int panelId)
    {
        var panel = await _dbSet.FindAsync(panelId);
        if (panel == null) return;

        panel.ReservedCapacity = Math.Max(0, panel.ReservedCapacity - 1);
        panel.UsedCapacity++;
        panel.ModifiedDate = DateTime.Now;
    }

    /// <summary>
    /// آزاد کردن ظرفیت رزرو شده
    /// </summary>
    public async Task ReleaseReservedCapacityAsync(int panelId)
    {
        var panel = await _dbSet.FindAsync(panelId);
        if (panel == null) return;

        panel.ReservedCapacity = Math.Max(0, panel.ReservedCapacity - 1);
        panel.ModifiedDate = DateTime.Now;
    }

    /// <summary>
    /// آزاد کردن ظرفیت استفاده شده
    /// </summary>
    public async Task ReleaseUsedCapacityAsync(int panelId)
    {
        var panel = await _dbSet.FindAsync(panelId);
        if (panel == null) return;

        panel.UsedCapacity = Math.Max(0, panel.UsedCapacity - 1);
        panel.ModifiedDate = DateTime.Now;
    }

    /// <summary>
    /// به‌روزرسانی وضعیت سلامت
    /// </summary>
    public async Task UpdateHealthStatusAsync(int panelId, bool isHealthy, string? errorMessage = null)
    {
        var panel = await _dbSet.FindAsync(panelId);
        if (panel == null) return;

        panel.IsHealthy = isHealthy;
        panel.LastHealthCheck = DateTime.Now;
        panel.LastError = errorMessage;
        panel.ConsecutiveFailures = isHealthy ? 0 : panel.ConsecutiveFailures + 1;
        panel.ModifiedDate = DateTime.Now;
    }
}

/// <summary>
/// ریپازیتوری نود پنل سرویس
/// </summary>
public class WebServicePanelNodeRepository : GenericRepository<WebServicePanelNode>, IWebServicePanelNodeRepository
{
    public WebServicePanelNodeRepository(ApplicationDbContext context) : base(context)
    {
    }

    /// <summary>
    /// دریافت نودهای یک پنل
    /// </summary>
    public async Task<IEnumerable<WebServicePanelNode>> GetByPanelIdAsync(int panelId)
    {
        return await _dbSet
            .Where(x => x.ServicePanelId == panelId && !x.IsDeleted)
            .OrderByDescending(x => x.Priority)
            .ToListAsync();
    }

    /// <summary>
    /// دریافت نودهای فعال یک پنل
    /// </summary>
    public async Task<IEnumerable<WebServicePanelNode>> GetActiveByPanelIdAsync(int panelId)
    {
        return await _dbSet
            .Where(x => x.ServicePanelId == panelId && x.IsActive && !x.IsDeleted)
            .OrderByDescending(x => x.Priority)
            .ToListAsync();
    }

    /// <summary>
    /// دریافت نودهای با ظرفیت
    /// </summary>
    public async Task<IEnumerable<WebServicePanelNode>> GetWithAvailableCapacityAsync(int panelId)
    {
        return await _dbSet
            .Where(x => x.ServicePanelId == panelId && x.IsActive && !x.IsDeleted && x.IsOnline && x.AllowAutoAssign)
            .Where(x => x.MaxCapacity - x.UsedCapacity > 0)
            .OrderByDescending(x => x.Priority)
            .ThenByDescending(x => x.MaxCapacity - x.UsedCapacity)
            .ToListAsync();
    }
}

/// <summary>
/// ریپازیتوری اطلاعات احراز هویت پنل سرویس
/// </summary>
public class WebServicePanelCredentialRepository : GenericRepository<WebServicePanelCredential>, IWebServicePanelCredentialRepository
{
    public WebServicePanelCredentialRepository(ApplicationDbContext context) : base(context)
    {
    }

    /// <summary>
    /// دریافت با شناسه پنل
    /// </summary>
    public async Task<WebServicePanelCredential?> GetByPanelIdAsync(int panelId)
    {
        return await _dbSet
            .FirstOrDefaultAsync(x => x.ServicePanelId == panelId && !x.IsDeleted);
    }
}

/// <summary>
/// ریپازیتوری مپینگ محصول به پنل سرویس
/// </summary>
public class WebProductItemServicePanelRepository : GenericRepository<WebProductItemServicePanel>, IWebProductItemServicePanelRepository
{
    public WebProductItemServicePanelRepository(ApplicationDbContext context) : base(context)
    {
    }

    /// <summary>
    /// دریافت با جزئیات
    /// </summary>
    public async Task<WebProductItemServicePanel?> GetWithDetailsAsync(int id)
    {
        return await _dbSet
            .Include(x => x.ProductItem)
            .Include(x => x.ServicePanel)
                .ThenInclude(p => p.Type)
            .Include(x => x.DefaultNode)
            .FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted);
    }

    /// <summary>
    /// دریافت مپینگ‌های یک محصول
    /// </summary>
    public async Task<IEnumerable<WebProductItemServicePanel>> GetByProductItemIdAsync(int productItemId)
    {
        return await _dbSet
            .Where(x => x.ProductItemId == productItemId && !x.IsDeleted)
            .Include(x => x.ServicePanel)
                .ThenInclude(p => p.Type)
            .Include(x => x.DefaultNode)
            .OrderByDescending(x => x.Priority)
            .ToListAsync();
    }

    /// <summary>
    /// دریافت مپینگ‌های فعال یک محصول
    /// </summary>
    public async Task<IEnumerable<WebProductItemServicePanel>> GetActiveByProductItemIdAsync(int productItemId)
    {
        return await _dbSet
            .Where(x => x.ProductItemId == productItemId && x.IsActive && !x.IsDeleted)
            .Include(x => x.ServicePanel)
                .ThenInclude(p => p.Type)
            .OrderByDescending(x => x.Priority)
            .ToListAsync();
    }

    /// <summary>
    /// دریافت مپینگ‌های یک پنل
    /// </summary>
    public async Task<IEnumerable<WebProductItemServicePanel>> GetByPanelIdAsync(int panelId)
    {
        return await _dbSet
            .Where(x => x.ServicePanelId == panelId && !x.IsDeleted)
            .Include(x => x.ProductItem)
            .OrderByDescending(x => x.Priority)
            .ToListAsync();
    }

    /// <summary>
    /// دریافت مپینگ خاص
    /// </summary>
    public async Task<WebProductItemServicePanel?> GetMappingAsync(int productItemId, int panelId)
    {
        return await _dbSet
            .FirstOrDefaultAsync(x => x.ProductItemId == productItemId && x.ServicePanelId == panelId && !x.IsDeleted);
    }

    /// <summary>
    /// بررسی وجود مپینگ
    /// </summary>
    public async Task<bool> MappingExistsAsync(int productItemId, int panelId, int? excludeId = null)
    {
        var query = _dbSet.Where(x => x.ProductItemId == productItemId && x.ServicePanelId == panelId && !x.IsDeleted);
        if (excludeId.HasValue)
            query = query.Where(x => x.Id != excludeId.Value);
        return await query.AnyAsync();
    }

    /// <summary>
    /// دریافت شناسه پنل‌های یک محصول
    /// </summary>
    public async Task<IEnumerable<int>> GetPanelIdsByProductItemIdAsync(int productItemId)
    {
        return await _dbSet
            .Where(x => x.ProductItemId == productItemId && !x.IsDeleted)
            .Select(x => x.ServicePanelId)
            .ToListAsync();
    }

    /// <summary>
    /// حذف مپینگ‌های یک محصول
    /// </summary>
    public async Task DeleteByProductItemIdAsync(int productItemId)
    {
        var mappings = await _dbSet
            .Where(x => x.ProductItemId == productItemId && !x.IsDeleted)
            .ToListAsync();

        foreach (var mapping in mappings)
        {
            mapping.IsDeleted = true;
            mapping.DeletedDate = DateTime.Now;
        }
    }
}
