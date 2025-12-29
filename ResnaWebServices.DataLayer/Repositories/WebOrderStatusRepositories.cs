using Microsoft.EntityFrameworkCore;
using ResnaWebServices.DataLayer.Context;
using ResnaWebServices.DataLayer.Entities;
using ResnaWebServices.DataLayer.Interfaces;

namespace ResnaWebServices.DataLayer.Repositories;

/// <summary>
/// ریپازیتوری وضعیت سفارش
/// </summary>
public class WebOrderStatusRepository : GenericRepository<WebOrderStatus>, IWebOrderStatusRepository
{
    public WebOrderStatusRepository(ApplicationDbContext context) : base(context)
    {
    }

    /// <summary>
    /// دریافت وضعیت با کلید
    /// </summary>
    public async Task<WebOrderStatus?> GetByKeyAsync(string key)
    {
        return await _context.Set<WebOrderStatus>()
            .FirstOrDefaultAsync(s => s.Key == key && !s.IsDeleted);
    }

    /// <summary>
    /// دریافت وضعیت‌های فعال
    /// </summary>
    public async Task<IEnumerable<WebOrderStatus>> GetActiveAsync()
    {
        return await _context.Set<WebOrderStatus>()
            .Where(s => s.IsActive && !s.IsDeleted)
            .OrderBy(s => s.DisplayOrder)
            .ToListAsync();
    }

    /// <summary>
    /// دریافت همه وضعیت‌های فعال
    /// </summary>
    public async Task<IEnumerable<WebOrderStatus>> GetAllActiveAsync()
    {
        return await _context.Set<WebOrderStatus>()
            .Where(s => s.IsActive && !s.IsDeleted)
            .OrderBy(s => s.DisplayOrder)
            .ToListAsync();
    }
}

/// <summary>
/// ریپازیتوری وضعیت پرداخت
/// </summary>
public class WebPaymentStatusRepository : GenericRepository<WebPaymentStatus>, IWebPaymentStatusRepository
{
    public WebPaymentStatusRepository(ApplicationDbContext context) : base(context)
    {
    }

    /// <summary>
    /// دریافت وضعیت با کلید
    /// </summary>
    public async Task<WebPaymentStatus?> GetByKeyAsync(string key)
    {
        return await _context.Set<WebPaymentStatus>()
            .FirstOrDefaultAsync(s => s.Key == key && !s.IsDeleted);
    }

    /// <summary>
    /// دریافت وضعیت‌های فعال
    /// </summary>
    public async Task<IEnumerable<WebPaymentStatus>> GetActiveAsync()
    {
        return await _context.Set<WebPaymentStatus>()
            .Where(s => s.IsActive && !s.IsDeleted)
            .OrderBy(s => s.DisplayOrder)
            .ToListAsync();
    }
}

/// <summary>
/// ریپازیتوری درگاه پرداخت
/// </summary>
public class WebPaymentGatewayRepository : GenericRepository<WebPaymentGateway>, IWebPaymentGatewayRepository
{
    public WebPaymentGatewayRepository(ApplicationDbContext context) : base(context)
    {
    }

    /// <summary>
    /// دریافت درگاه با کلید
    /// </summary>
    public async Task<WebPaymentGateway?> GetByKeyAsync(string key)
    {
        return await _context.Set<WebPaymentGateway>()
            .FirstOrDefaultAsync(g => g.Key == key && !g.IsDeleted);
    }

    /// <summary>
    /// دریافت درگاه‌های فعال
    /// </summary>
    public async Task<IEnumerable<WebPaymentGateway>> GetActiveAsync()
    {
        return await _context.Set<WebPaymentGateway>()
            .Where(g => g.IsActive && !g.IsDeleted)
            .OrderBy(g => g.DisplayOrder)
            .ToListAsync();
    }

    /// <summary>
    /// دریافت درگاه پیش‌فرض
    /// </summary>
    public async Task<WebPaymentGateway?> GetDefaultAsync()
    {
        return await _context.Set<WebPaymentGateway>()
            .FirstOrDefaultAsync(g => g.IsDefault && g.IsActive && !g.IsDeleted);
    }

    /// <summary>
    /// تنظیم درگاه پیش‌فرض
    /// </summary>
    public async Task SetDefaultAsync(int gatewayId)
    {
        // ابتدا همه را غیرپیش‌فرض کن
        await ClearDefaultAsync();

        // سپس درگاه مورد نظر را پیش‌فرض کن
        var gateway = await _context.Set<WebPaymentGateway>()
            .FirstOrDefaultAsync(g => g.Id == gatewayId && !g.IsDeleted);

        if (gateway != null)
        {
            gateway.IsDefault = true;
            gateway.ModifiedDate = DateTime.Now;
        }
    }

    /// <summary>
    /// حذف پیش‌فرض از همه درگاه‌ها
    /// </summary>
    public async Task ClearDefaultAsync()
    {
        var defaultGateways = await _context.Set<WebPaymentGateway>()
            .Where(g => g.IsDefault && !g.IsDeleted)
            .ToListAsync();

        foreach (var gateway in defaultGateways)
        {
            gateway.IsDefault = false;
            gateway.ModifiedDate = DateTime.Now;
        }
    }
}
