using Microsoft.EntityFrameworkCore;
using ResnaWebServices.DataLayer.Context;
using ResnaWebServices.DataLayer.Entities;
using ResnaWebServices.DataLayer.Interfaces;

namespace ResnaWebServices.DataLayer.Repositories;

/// <summary>
/// ریپازیتوری سفارش
/// </summary>
public class WebOrderRepository : GenericRepository<WebOrder>, IWebOrderRepository
{
    public WebOrderRepository(ApplicationDbContext context) : base(context)
    {
    }

    /// <summary>
    /// دریافت سفارش با شماره سفارش
    /// </summary>
    public async Task<WebOrder?> GetByOrderNumberAsync(string orderNumber)
    {
        return await _context.Set<WebOrder>()
            .Include(o => o.Status)
            .Include(o => o.User)
            .FirstOrDefaultAsync(o => o.OrderNumber == orderNumber && !o.IsDeleted);
    }

    /// <summary>
    /// دریافت سفارش با جزئیات
    /// </summary>
    public async Task<WebOrder?> GetWithDetailsAsync(int orderId)
    {
        return await _context.Set<WebOrder>()
            .Include(o => o.Status)
            .Include(o => o.User)
            .Include(o => o.Discount)
            .Include(o => o.Items.Where(i => !i.IsDeleted))
                .ThenInclude(i => i.ProductItem)
            .Include(o => o.Payments.Where(p => !p.IsDeleted))
                .ThenInclude(p => p.Gateway)
            .Include(o => o.Payments.Where(p => !p.IsDeleted))
                .ThenInclude(p => p.Status)
            .FirstOrDefaultAsync(o => o.Id == orderId && !o.IsDeleted);
    }

    /// <summary>
    /// دریافت سفارشات کاربر
    /// </summary>
    public async Task<IEnumerable<WebOrder>> GetByUserIdAsync(int userId)
    {
        return await _context.Set<WebOrder>()
            .Include(o => o.Status)
            .Include(o => o.Items.Where(i => !i.IsDeleted))
            .Where(o => o.UserId == userId && !o.IsDeleted)
            .OrderByDescending(o => o.CreatedDate)
            .ToListAsync();
    }

    /// <summary>
    /// دریافت سفارشات با وضعیت خاص
    /// </summary>
    public async Task<IEnumerable<WebOrder>> GetByStatusAsync(int statusId)
    {
        return await _context.Set<WebOrder>()
            .Include(o => o.Status)
            .Include(o => o.User)
            .Where(o => o.StatusId == statusId && !o.IsDeleted)
            .OrderByDescending(o => o.CreatedDate)
            .ToListAsync();
    }

    /// <summary>
    /// دریافت همه سفارشات با جزئیات
    /// </summary>
    public async Task<IEnumerable<WebOrder>> GetAllWithDetailsAsync()
    {
        return await _context.Set<WebOrder>()
            .Include(o => o.Status)
            .Include(o => o.User)
            .Include(o => o.Items.Where(i => !i.IsDeleted))
            .Where(o => !o.IsDeleted)
            .OrderByDescending(o => o.CreatedDate)
            .ToListAsync();
    }

    /// <summary>
    /// تولید شماره سفارش یکتا
    /// </summary>
    public async Task<string> GenerateOrderNumberAsync()
    {
        var date = DateTime.Now.ToString("yyyyMMdd");
        var prefix = $"ORD-{date}-";
        
        // پیدا کردن آخرین شماره سفارش امروز
        var lastOrder = await _context.Set<WebOrder>()
            .Where(o => o.OrderNumber.StartsWith(prefix))
            .OrderByDescending(o => o.OrderNumber)
            .FirstOrDefaultAsync();

        int nextNumber = 1;
        if (lastOrder != null)
        {
            var lastNumberStr = lastOrder.OrderNumber.Replace(prefix, "");
            if (int.TryParse(lastNumberStr, out int lastNumber))
            {
                nextNumber = lastNumber + 1;
            }
        }

        return $"{prefix}{nextNumber:D4}";
    }
}

/// <summary>
/// ریپازیتوری آیتم سفارش
/// </summary>
public class WebOrderItemRepository : GenericRepository<WebOrderItem>, IWebOrderItemRepository
{
    public WebOrderItemRepository(ApplicationDbContext context) : base(context)
    {
    }

    /// <summary>
    /// دریافت آیتم‌های سفارش
    /// </summary>
    public async Task<IEnumerable<WebOrderItem>> GetByOrderIdAsync(int orderId)
    {
        return await _context.Set<WebOrderItem>()
            .Include(i => i.ProductItem)
            .Where(i => i.OrderId == orderId && !i.IsDeleted)
            .ToListAsync();
    }

    /// <summary>
    /// دریافت آیتم با جزئیات محصول
    /// </summary>
    public async Task<WebOrderItem?> GetWithProductDetailsAsync(int orderItemId)
    {
        return await _context.Set<WebOrderItem>()
            .Include(i => i.ProductItem)
                .ThenInclude(p => p!.WebProduct)
            .FirstOrDefaultAsync(i => i.Id == orderItemId && !i.IsDeleted);
    }
}
