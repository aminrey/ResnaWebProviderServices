using Microsoft.EntityFrameworkCore;
using ResnaWebServices.DataLayer.Context;
using ResnaWebServices.DataLayer.Services.Seeding;

namespace ResnaWebServices.DataLayer.Services;

/// <summary>
/// سرویس اصلی ایجاد داده‌های پیش‌فرض برای محصولات
/// این سرویس از کلاس‌های جداگانه برای هر بخش استفاده می‌کند
/// </summary>
public class DatabaseSeederService
{
    private readonly ApplicationDbContext _context;
    private readonly AttributeSeeder _attributeSeeder;
    private readonly ProductSeeder _productSeeder;
    private readonly AttributeMapSeeder _attributeMapSeeder;
    private readonly ProductItemSeeder _productItemSeeder;

    public DatabaseSeederService(ApplicationDbContext context)
    {
        _context = context;
        _attributeSeeder = new AttributeSeeder(context);
        _productSeeder = new ProductSeeder(context);
        _attributeMapSeeder = new AttributeMapSeeder(context);
        _productItemSeeder = new ProductItemSeeder(context);
    }

    /// <summary>
    /// بررسی وجود داده‌های پیش‌فرض
    /// </summary>
    public async Task<bool> HasDefaultDataAsync()
    {
        return await _context.WebProducts.AnyAsync(p => !p.IsDeleted);
    }

    /// <summary>
    /// ایجاد تمام داده‌های پیش‌فرض
    /// </summary>
    public async Task<SeedResult> SeedAllDefaultDataAsync()
    {
        var result = new SeedResult();

        try
        {
            // 1. ایجاد ویژگی‌ها
            var attributes = await _attributeSeeder.SeedAsync();
            result.AttributesCreated = attributes.Count;

            // 2. ایجاد محصولات
            var products = await _productSeeder.SeedAsync();
            result.ProductsCreated = products.Count;

            // 3. انتساب ویژگی‌ها به محصولات
            await _attributeMapSeeder.SeedAsync(products, attributes);

            // 4. ایجاد آیتم‌های محصول
            var items = await _productItemSeeder.SeedAsync(products);
            result.ProductItemsCreated = items.Count;

            result.Success = true;
            result.Message = $"داده‌های پیش‌فرض با موفقیت ایجاد شد: {result.ProductsCreated} محصول، {result.ProductItemsCreated} آیتم، {result.AttributesCreated} ویژگی";
        }
        catch (Exception ex)
        {
            result.Success = false;
            result.Message = $"خطا در ایجاد داده‌های پیش‌فرض: {ex.Message}";
        }

        return result;
    }

    /// <summary>
    /// حذف تمام داده‌های محصولات
    /// </summary>
    public async Task<SeedResult> ClearAllProductDataAsync()
    {
        var result = new SeedResult();

        try
        {
            // حذف به ترتیب وابستگی
            _context.WebProductItemAttributeValues.RemoveRange(_context.WebProductItemAttributeValues);
            _context.WebProductItems.RemoveRange(_context.WebProductItems);
            _context.WebProductAttributeMaps.RemoveRange(_context.WebProductAttributeMaps);
            _context.WebProductAttributeOptions.RemoveRange(_context.WebProductAttributeOptions);
            _context.WebProductAttributes.RemoveRange(_context.WebProductAttributes);
            _context.WebProducts.RemoveRange(_context.WebProducts);

            await _context.SaveChangesAsync();

            result.Success = true;
            result.Message = "تمام داده‌های محصولات با موفقیت حذف شد";
        }
        catch (Exception ex)
        {
            result.Success = false;
            result.Message = $"خطا در حذف داده‌ها: {ex.Message}";
        }

        return result;
    }
}

/// <summary>
/// نتیجه عملیات Seed
/// </summary>
public class SeedResult
{
    public bool Success { get; set; }
    public string Message { get; set; } = "";
    public int ProductsCreated { get; set; }
    public int ProductItemsCreated { get; set; }
    public int AttributesCreated { get; set; }
}
