using Microsoft.EntityFrameworkCore;
using ResnaWebServices.CommonLayer.Enums;
using ResnaWebServices.DataLayer.Entities;
using ResnaWebServices.DataLayer.Context;
using ResnaWebServices.DataLayer.Interfaces;
using ResnaWebServices.DataLayer.Repositories;

namespace ResnaWebServices.DataLayer.Repositories;

/// <summary>
/// پیاده‌سازی ریپازیتوری کاربر
/// </summary>
public class UserRepository : GenericRepository<User>, IUserRepository
{
    public UserRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<User?> GetByUsernameAsync(string username)
    {
        return await _dbSet
            .FirstOrDefaultAsync(u => u.Username == username);
    }

    public async Task<User?> GetByEmailAsync(string email)
    {
        return await _dbSet
            .FirstOrDefaultAsync(u => u.Email == email);
    }

    public async Task<User?> GetWithRolesAsync(int userId)
    {
        return await _dbSet
            .Include(u => u.UserRoles)
                .ThenInclude(ur => ur.Role)
            .FirstOrDefaultAsync(u => u.Id == userId);
    }

    public async Task<IEnumerable<User>> GetActiveUsersAsync()
    {
        return await _dbSet
            .Where(u => u.Status == UserStatus.Active)
            .ToListAsync();
    }

    public async Task<IEnumerable<User>> GetUsersByRoleAsync(int roleId)
    {
        return await _dbSet
            .Where(u => u.UserRoles.Any(ur => ur.RoleId == roleId))
            .ToListAsync();
    }

    public async Task<bool> IsUsernameUniqueAsync(string username, int? excludeUserId = null)
    {
        var query = _dbSet.Where(u => u.Username == username);

        if (excludeUserId.HasValue)
        {
            query = query.Where(u => u.Id != excludeUserId.Value);
        }

        return !await query.AnyAsync();
    }

    public async Task<bool> IsEmailUniqueAsync(string email, int? excludeUserId = null)
    {
        var query = _dbSet.Where(u => u.Email == email);

        if (excludeUserId.HasValue)
        {
            query = query.Where(u => u.Id != excludeUserId.Value);
        }

        return !await query.AnyAsync();
    }

    public async Task<bool> IsPhoneNumberUniqueAsync(string phoneNumber, int? excludeUserId = null)
    {
        var query = _dbSet.Where(u => u.PhoneNumber == phoneNumber);

        if (excludeUserId.HasValue)
        {
            query = query.Where(u => u.Id != excludeUserId.Value);
        }

        return !await query.AnyAsync();
    }

    public async Task<IEnumerable<User>> GetSystemUsersWithRolesAsync()
    {
        return await _dbSet
            .Where(u => !u.IsDeleted && u.CustomerType == CustomerType.SystemUser)
            .Include(u => u.UserRoles)
                .ThenInclude(ur => ur.Role)
            .ToListAsync();
    }

    public async Task<IEnumerable<User>> GetCustomersWithRolesAsync()
    {
        return await _dbSet
            .Where(u => !u.IsDeleted && u.CustomerType == CustomerType.Customer)
            .Include(u => u.UserRoles)
                .ThenInclude(ur => ur.Role)
            .ToListAsync();
    }

    public async Task<IEnumerable<User>> GetAllWithRolesAsync()
    {
        return await _dbSet
            .Where(u => !u.IsDeleted)
            .Include(u => u.UserRoles)
                .ThenInclude(ur => ur.Role)
            .ToListAsync();
    }

    public async Task<User?> GetCustomerWithProfileAsync(int userId)
    {
        return await _dbSet
            .Include(u => u.CustomerProfile)
            .FirstOrDefaultAsync(u => u.Id == userId && u.CustomerType == CustomerType.Customer);
    }

    public async Task AssignRolesAsync(int userId, List<int> roleIds)
    {
        if (roleIds == null || roleIds.Count == 0)
            return;

        foreach (var roleId in roleIds)
        {
            var userRole = new UserRole
            {
                UserId = userId,
                RoleId = roleId,
                CreatedDate = DateTime.Now
            };
            await _context.UserRoles.AddAsync(userRole);
        }
    }

    public async Task RemoveAllRolesAsync(int userId)
    {
        var existingRoles = _context.UserRoles.Where(ur => ur.UserId == userId);
        _context.UserRoles.RemoveRange(existingRoles);
        await Task.CompletedTask;
    }

    /// <summary>
    /// تغییر رمز عبور کاربر
    /// </summary>
    public async Task<bool> ChangePasswordAsync(int userId, string newPasswordHash)
    {
        var user = await _dbSet.FirstOrDefaultAsync(u => u.Id == userId);
        if (user == null)
        {
            return false;
        }

        user.PasswordHash = newPasswordHash;
        user.ModifiedDate = DateTime.Now;
        
        return true;
    }
}
