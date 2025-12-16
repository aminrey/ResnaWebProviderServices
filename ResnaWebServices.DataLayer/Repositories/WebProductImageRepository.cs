using Microsoft.EntityFrameworkCore;
using ResnaWebServices.DataLayer.Context;
using ResnaWebServices.DataLayer.Entities;
using ResnaWebServices.DataLayer.Interfaces;

namespace ResnaWebServices.DataLayer.Repositories;

/// <summary>
/// ریپازیتوری تصاویر محصولات
/// </summary>
public class WebProductImageRepository : GenericRepository<WebProductImage>, IWebProductImageRepository
{
    public WebProductImageRepository(ApplicationDbContext context) : base(context)
    {
    }

    /// <summary>
    /// دریافت تصاویر یک محصول پایه
    /// </summary>
    public async Task<IEnumerable<WebProductImage>> GetByProductIdAsync(int productId)
    {
        return await _context.Set<WebProductImage>()
            .Where(img => img.ProductId == productId && !img.IsDeleted)
            .OrderByDescending(img => img.IsPrimary)
            .ThenBy(img => img.DisplayOrder)
            .ToListAsync();
    }

    /// <summary>
    /// دریافت تصاویر یک آیتم محصول
    /// </summary>
    public async Task<IEnumerable<WebProductImage>> GetByProductItemIdAsync(int productItemId)
    {
        return await _context.Set<WebProductImage>()
            .Where(img => img.ProductItemId == productItemId && !img.IsDeleted)
            .OrderByDescending(img => img.IsPrimary)
            .ThenBy(img => img.DisplayOrder)
            .ToListAsync();
    }

    /// <summary>
    /// حذف تمام تصاویر یک محصول پایه
    /// </summary>
    public async Task DeleteByProductIdAsync(int productId)
    {
        var images = await _context.Set<WebProductImage>()
            .Where(img => img.ProductId == productId)
            .ToListAsync();

        foreach (var image in images)
        {
            image.IsDeleted = true;
            image.DeletedDate = DateTime.Now;
        }

        _context.Set<WebProductImage>().UpdateRange(images);
    }

    /// <summary>
    /// حذف تمام تصاویر یک آیتم محصول
    /// </summary>
    public async Task DeleteByProductItemIdAsync(int productItemId)
    {
        var images = await _context.Set<WebProductImage>()
            .Where(img => img.ProductItemId == productItemId)
            .ToListAsync();

        foreach (var image in images)
        {
            image.IsDeleted = true;
            image.DeletedDate = DateTime.Now;
        }

        _context.Set<WebProductImage>().UpdateRange(images);
    }

    /// <summary>
    /// تنظیم عکس اصلی
    /// </summary>
    public async Task SetPrimaryImageAsync(int imageId, int? productId, int? productItemId)
    {
        // حذف Primary از تمام عکس‌ها
        if (productId.HasValue)
        {
            var productImages = await _context.Set<WebProductImage>()
                .Where(img => img.ProductId == productId.Value)
                .ToListAsync();

            foreach (var img in productImages)
            {
                img.IsPrimary = false;
            }
            _context.Set<WebProductImage>().UpdateRange(productImages);
        }

        if (productItemId.HasValue)
        {
            var itemImages = await _context.Set<WebProductImage>()
                .Where(img => img.ProductItemId == productItemId.Value)
                .ToListAsync();

            foreach (var img in itemImages)
            {
                img.IsPrimary = false;
            }
            _context.Set<WebProductImage>().UpdateRange(itemImages);
        }

        // تنظیم عکس جدید به عنوان Primary
        var image = await GetByIdAsync(imageId);
        if (image != null)
        {
            image.IsPrimary = true;
            Update(image);
        }
    }
}
