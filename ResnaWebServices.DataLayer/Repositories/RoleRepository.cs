using Microsoft.EntityFrameworkCore;
using ResnaWebServices.DataLayer.Entities;
using ResnaWebServices.DataLayer.Context;
using ResnaWebServices.DataLayer.Interfaces;

namespace ResnaWebServices.DataLayer.Repositories;

/// <summary>
/// پیاده‌سازی ریپازیتوری نقش
/// </summary>
public class RoleRepository : GenericRepository<Role>, IRoleRepository
{
    public RoleRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<Role?> GetByNameAsync(string name)
    {
        return await _dbSet
            .FirstOrDefaultAsync(r => r.Name == name);
    }

    public async Task<IEnumerable<Role>> GetSystemRolesAsync()
    {
        return await _dbSet
            .Where(r => r.IsSystemRole)
            .ToListAsync();
    }

    public async Task<Role?> GetWithUsersAsync(int roleId)
    {
        return await _dbSet
            .Include(r => r.UserRoles)
                .ThenInclude(ur => ur.User)
            .FirstOrDefaultAsync(r => r.Id == roleId);
    }

    public async Task<bool> IsRoleNameUniqueAsync(string name, int? excludeRoleId = null)
    {
        var query = _dbSet.Where(r => r.Name == name);

        if (excludeRoleId.HasValue)
        {
            query = query.Where(r => r.Id != excludeRoleId.Value);
        }

        return !await query.AnyAsync();
    }
}
