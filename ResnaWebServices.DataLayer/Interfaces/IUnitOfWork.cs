namespace ResnaWebServices.DataLayer.Interfaces;

/// <summary>
/// اینترفیس Unit of Work
/// </summary>
public interface IUnitOfWork : IDisposable
{
    /// <summary>
    /// ریپازیتوری کاربران
    /// </summary>
    IUserRepository Users { get; }

    /// <summary>
    /// ریپازیتوری نقش‌ها
    /// </summary>
    IRoleRepository Roles { get; }

    /// <summary>
    /// ریپازیتوری لاگ‌های سیستم
    /// </summary>
    IAuditLogRepository AuditLogs { get; }

    /// <summary>
    /// ریپازیتوری پروفایل مشتریان
    /// </summary>
    IUserCustomerProfileRepository CustomerProfiles { get; }

    /// <summary>
    /// ریپازیتوری محصولات پایه
    /// </summary>
    IWebProductRepository Products { get; }

    /// <summary>
    /// ریپازیتوری آیتم‌های محصول
    /// </summary>
    IWebProductItemRepository ProductItems { get; }

    /// <summary>
    /// ریپازیتوری ویژگی‌های محصول
    /// </summary>
    IWebProductAttributeRepository ProductAttributes { get; }

    /// <summary>
    /// ریپازیتوری گزینه‌های ویژگی
    /// </summary>
    IWebProductAttributeOptionRepository ProductAttributeOptions { get; }

    /// <summary>
    /// ریپازیتوری نقشه ویژگی‌ها
    /// </summary>
    IWebProductAttributeMapRepository ProductAttributeMaps { get; }

    /// <summary>
    /// ریپازیتوری مقادیر ویژگی‌های آیتم
    /// </summary>
    IWebProductItemAttributeValueRepository ProductItemAttributeValues { get; }

    /// <summary>
    /// ریپازیتوری تصاویر محصولات
    /// </summary>
    IWebProductImageRepository ProductImages { get; }

    /// <summary>
    /// ریپازیتوری دسته‌بندی محصولات
    /// </summary>
    IWebProductCategoryRepository ProductCategories { get; }

    /// <summary>
    /// ریپازیتوری انواع تخفیف
    /// </summary>
    IWebDiscountTypeRepository DiscountTypes { get; }

    /// <summary>
    /// ریپازیتوری انواع پله تخفیف
    /// </summary>
    IWebPricingTierTypeRepository PricingTierTypes { get; }

    /// <summary>
    /// ریپازیتوری انواع محدوده تخفیف
    /// </summary>
    IWebDiscountScopeTypeRepository DiscountScopeTypes { get; }

    /// <summary>
    /// ریپازیتوری تخفیف‌های پلکانی
    /// </summary>
    IWebPricingTierRepository PricingTiers { get; }

    /// <summary>
    /// ریپازیتوری تخفیف‌های عمومی
    /// </summary>
    IWebDiscountRepository Discounts { get; }

    /// <summary>
    /// ریپازیتوری محدوده تخفیف
    /// </summary>
    IWebDiscountScopeRepository DiscountScopes { get; }

    /// <summary>
    /// ذخیره تغییرات
    /// </summary>
    Task<int> SaveChangesAsync();

    /// <summary>
    /// شروع Transaction
    /// </summary>
    Task BeginTransactionAsync();

    /// <summary>
    /// Commit کردن Transaction
    /// </summary>
    Task CommitTransactionAsync();

    /// <summary>
    /// Rollback کردن Transaction
    /// </summary>
    Task RollbackTransactionAsync();
}
