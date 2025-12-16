using Microsoft.EntityFrameworkCore;
using ResnaWebServices.DataLayer.Context;
using ResnaWebServices.DataLayer.Entities;
using ResnaWebServices.DataLayer.Interfaces;

namespace ResnaWebServices.DataLayer.Repositories;

/// <summary>
/// ریپازیتوری پروفایل مشتریان
/// </summary>
public class UserCustomerProfileRepository : GenericRepository<UserCustomerProfile>, IUserCustomerProfileRepository
{
    public UserCustomerProfileRepository(ApplicationDbContext context) : base(context)
    {
    }

    /// <summary>
    /// دریافت پروفایل بر اساس UserId
    /// </summary>
    public async Task<UserCustomerProfile?> GetByUserIdAsync(int userId)
    {
        return await _dbSet.FirstOrDefaultAsync(p => p.UserId == userId);
    }

    /// <summary>
    /// دریافت پروفایل با اطلاعات کاربر
    /// </summary>
    public async Task<UserCustomerProfile?> GetByUserIdWithUserAsync(int userId)
    {
        return await _dbSet
            .Include(p => p.User)
            .FirstOrDefaultAsync(p => p.UserId == userId);
    }

    /// <summary>
    /// بررسی وجود پروفایل برای کاربر
    /// </summary>
    public async Task<bool> ExistsForUserAsync(int userId)
    {
        return await _dbSet.AnyAsync(p => p.UserId == userId);
    }

    /// <summary>
    /// دریافت لیست پروفایل‌ها با اطلاعات کاربران
    /// </summary>
    public async Task<List<UserCustomerProfile>> GetAllWithUsersAsync()
    {
        return await _dbSet
            .Include(p => p.User)
            .OrderByDescending(p => p.CreatedDate)
            .ToListAsync();
    }
}
