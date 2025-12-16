using Microsoft.EntityFrameworkCore.Storage;
using ResnaWebServices.DataLayer.Context;
using ResnaWebServices.DataLayer.Interfaces;

namespace ResnaWebServices.DataLayer.Repositories;

/// <summary>
/// پیاده‌سازی Unit of Work
/// </summary>
public class UnitOfWork : IUnitOfWork
{
    private readonly ApplicationDbContext _context;
    private IDbContextTransaction? _transaction;

    public IUserRepository Users { get; }
    public IRoleRepository Roles { get; }
    public IAuditLogRepository AuditLogs { get; }
    public IUserCustomerProfileRepository CustomerProfiles { get; }
    public IWebProductRepository Products { get; }
    public IWebProductItemRepository ProductItems { get; }
    public IWebProductAttributeRepository ProductAttributes { get; }
    public IWebProductAttributeOptionRepository ProductAttributeOptions { get; }
    public IWebProductAttributeMapRepository ProductAttributeMaps { get; }
    public IWebProductItemAttributeValueRepository ProductItemAttributeValues { get; }
    public IWebProductImageRepository ProductImages { get; }

    public UnitOfWork(ApplicationDbContext context)
    {
        _context = context;
        Users = new UserRepository(_context);
        Roles = new RoleRepository(_context);
        AuditLogs = new AuditLogRepository(_context);
        CustomerProfiles = new UserCustomerProfileRepository(_context);
        Products = new WebProductRepository(_context);
        ProductItems = new WebProductItemRepository(_context);
        ProductAttributes = new WebProductAttributeRepository(_context);
        ProductAttributeOptions = new WebProductAttributeOptionRepository(_context);
        ProductAttributeMaps = new WebProductAttributeMapRepository(_context);
        ProductItemAttributeValues = new WebProductItemAttributeValueRepository(_context);
        ProductImages = new WebProductImageRepository(_context);
    }

    public async Task<int> SaveChangesAsync()
    {
        return await _context.SaveChangesAsync();
    }

    public async Task BeginTransactionAsync()
    {
        _transaction = await _context.Database.BeginTransactionAsync();
    }

    public async Task CommitTransactionAsync()
    {
        try
        {
            await SaveChangesAsync();
            if (_transaction != null)
            {
                await _transaction.CommitAsync();
            }
        }
        catch
        {
            await RollbackTransactionAsync();
            throw;
        }
        finally
        {
            if (_transaction != null)
            {
                await _transaction.DisposeAsync();
                _transaction = null;
            }
        }
    }

    public async Task RollbackTransactionAsync()
    {
        if (_transaction != null)
        {
            await _transaction.RollbackAsync();
            await _transaction.DisposeAsync();
            _transaction = null;
        }
    }

    public void Dispose()
    {
        _transaction?.Dispose();
        _context.Dispose();
    }
}
