using Microsoft.EntityFrameworkCore;
using ResnaWebServices.DataLayer.Context;
using ResnaWebServices.DataLayer.Entities;
using ResnaWebServices.DataLayer.Interfaces;

namespace ResnaWebServices.DataLayer.Repositories;

/// <summary>
/// ریپازیتوری سبد خرید
/// </summary>
public class WebCartRepository : GenericRepository<WebCart>, IWebCartRepository
{
    public WebCartRepository(ApplicationDbContext context) : base(context)
    {
    }

    /// <summary>
    /// دریافت سبد خرید فعال کاربر
    /// </summary>
    public async Task<WebCart?> GetActiveCartByUserIdAsync(int userId)
    {
        return await _context.Set<WebCart>()
            .FirstOrDefaultAsync(c => c.UserId == userId && c.IsActive && !c.IsDeleted);
    }

    /// <summary>
    /// دریافت سبد خرید با آیتم‌ها
    /// </summary>
    public async Task<WebCart?> GetWithItemsAsync(int cartId)
    {
        return await _context.Set<WebCart>()
            .Include(c => c.Items.Where(i => !i.IsDeleted))
                .ThenInclude(i => i.ProductItem)
                    .ThenInclude(p => p!.WebProduct)
            .Include(c => c.Discount)
            .FirstOrDefaultAsync(c => c.Id == cartId && !c.IsDeleted);
    }

    /// <summary>
    /// دریافت سبد خرید کاربر با آیتم‌ها
    /// </summary>
    public async Task<WebCart?> GetActiveCartWithItemsByUserIdAsync(int userId)
    {
        return await _context.Set<WebCart>()
            .Include(c => c.Items.Where(i => !i.IsDeleted))
                .ThenInclude(i => i.ProductItem)
                    .ThenInclude(p => p!.WebProduct)
            .Include(c => c.Discount)
            .FirstOrDefaultAsync(c => c.UserId == userId && c.IsActive && !c.IsDeleted);
    }
}

/// <summary>
/// ریپازیتوری آیتم سبد خرید
/// </summary>
public class WebCartItemRepository : GenericRepository<WebCartItem>, IWebCartItemRepository
{
    public WebCartItemRepository(ApplicationDbContext context) : base(context)
    {
    }

    /// <summary>
    /// دریافت آیتم‌های سبد خرید
    /// </summary>
    public async Task<IEnumerable<WebCartItem>> GetByCartIdAsync(int cartId)
    {
        return await _context.Set<WebCartItem>()
            .Include(i => i.ProductItem)
                .ThenInclude(p => p!.WebProduct)
            .Where(i => i.CartId == cartId && !i.IsDeleted)
            .ToListAsync();
    }

    /// <summary>
    /// دریافت آیتم با جزئیات محصول
    /// </summary>
    public async Task<WebCartItem?> GetWithProductDetailsAsync(int cartItemId)
    {
        return await _context.Set<WebCartItem>()
            .Include(i => i.ProductItem)
                .ThenInclude(p => p!.WebProduct)
            .FirstOrDefaultAsync(i => i.Id == cartItemId && !i.IsDeleted);
    }

    /// <summary>
    /// بررسی وجود آیتم در سبد (بدون در نظر گرفتن مدت زمان)
    /// </summary>
    public async Task<WebCartItem?> GetByCartAndProductItemAsync(int cartId, int productItemId)
    {
        return await _context.Set<WebCartItem>()
            .FirstOrDefaultAsync(i => i.CartId == cartId 
                && i.ProductItemId == productItemId 
                && !i.IsDeleted);
    }

    /// <summary>
    /// بررسی وجود آیتم در سبد (با در نظر گرفتن مدت زمان)
    /// </summary>
    public async Task<WebCartItem?> GetByCartAndProductItemAsync(int cartId, int productItemId, int durationMonths)
    {
        return await _context.Set<WebCartItem>()
            .FirstOrDefaultAsync(i => i.CartId == cartId 
                && i.ProductItemId == productItemId 
                && i.DurationMonths == durationMonths
                && !i.IsDeleted);
    }

    /// <summary>
    /// حذف آیتم‌های سبد خرید
    /// </summary>
    public async Task DeleteByCartIdAsync(int cartId)
    {
        var items = await _context.Set<WebCartItem>()
            .Where(i => i.CartId == cartId && !i.IsDeleted)
            .ToListAsync();

        foreach (var item in items)
        {
            item.IsDeleted = true;
            item.DeletedDate = DateTime.Now;
        }
    }
}
