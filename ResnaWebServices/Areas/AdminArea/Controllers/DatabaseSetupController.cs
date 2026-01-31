using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ResnaWebServices.DataLayer.Context;
using ResnaWebServices.DataLayer.Services;

namespace ResnaWebServices.Areas.AdminArea.Controllers;

/// <summary>
/// کنترلر مدیریت داده‌های پیش‌فرض سیستم
/// </summary>
[Area("AdminArea")]
[Authorize(Roles = "SuperAdmin,Admin")]
public class DatabaseSetupController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly DatabaseSeederService _seederService;

    public DatabaseSetupController(ApplicationDbContext context, DatabaseSeederService seederService)
    {
        _context = context;
        _seederService = seederService;
    }

    /// <summary>
    /// صفحه اصلی مدیریت داده‌ها
    /// </summary>
    public async Task<IActionResult> Index()
    {
        var model = new DatabaseSetupViewModel
        {
            ProductsCount = await _context.WebProducts.CountAsync(p => !p.IsDeleted),
            ProductItemsCount = await _context.WebProductItems.CountAsync(p => !p.IsDeleted),
            AttributesCount = await _context.WebProductAttributes.CountAsync(a => !a.IsDeleted),
            AttributeOptionsCount = await _context.WebProductAttributeOptions.CountAsync(o => !o.IsDeleted),
            HasDefaultData = await _seederService.HasDefaultDataAsync()
        };

        // لیست محصولات با آیتم‌ها
        model.Products = await _context.WebProducts
            .Where(p => !p.IsDeleted)
            .Include(p => p.ProductItems.Where(i => !i.IsDeleted))
            .OrderBy(p => p.DisplayOrder)
            .Select(p => new ProductSummary
            {
                Id = p.Id,
                Title = p.Title,
                TitleEn = p.TitleEn,
                ProductType = p.ProductType,
                ItemsCount = p.ProductItems.Count(i => !i.IsDeleted),
                IsActive = p.IsActive
            })
            .ToListAsync();

        // لیست ویژگی‌ها
        model.Attributes = await _context.WebProductAttributes
            .Where(a => !a.IsDeleted)
            .Include(a => a.Options.Where(o => !o.IsDeleted))
            .OrderBy(a => a.DisplayOrder)
            .Select(a => new AttributeSummary
            {
                Id = a.Id,
                Name = a.Name,
                NameEn = a.NameEn,
                AttributeType = a.AttributeType,
                OptionsCount = a.Options.Count(o => !o.IsDeleted),
                IsRequired = a.IsRequired
            })
            .ToListAsync();

        return View(model);
    }

    /// <summary>
    /// ایجاد داده‌های پیش‌فرض
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SeedDefaultData()
    {
        var result = await _seederService.SeedAllDefaultDataAsync();

        if (result.Success)
        {
            TempData["SuccessMessage"] = result.Message;
        }
        else
        {
            TempData["ErrorMessage"] = result.Message;
        }

        return RedirectToAction(nameof(Index));
    }

    /// <summary>
    /// حذف تمام داده‌های محصولات
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ClearAllData()
    {
        var result = await _seederService.ClearAllProductDataAsync();

        if (result.Success)
        {
            TempData["SuccessMessage"] = result.Message;
        }
        else
        {
            TempData["ErrorMessage"] = result.Message;
        }

        return RedirectToAction(nameof(Index));
    }

    /// <summary>
    /// مشاهده جزئیات محصول
    /// </summary>
    public async Task<IActionResult> ProductDetails(int id)
    {
        var product = await _context.WebProducts
            .Where(p => p.Id == id && !p.IsDeleted)
            .Include(p => p.ProductItems.Where(i => !i.IsDeleted))
            .Include(p => p.AttributeMaps.Where(m => !m.IsDeleted))
                .ThenInclude(m => m.Attribute)
            .FirstOrDefaultAsync();

        if (product == null)
            return NotFound();

        return View(product);
    }

    /// <summary>
    /// مشاهده جزئیات ویژگی
    /// </summary>
    public async Task<IActionResult> AttributeDetails(int id)
    {
        var attribute = await _context.WebProductAttributes
            .Where(a => a.Id == id && !a.IsDeleted)
            .Include(a => a.Options.Where(o => !o.IsDeleted).OrderBy(o => o.DisplayOrder))
            .FirstOrDefaultAsync();

        if (attribute == null)
            return NotFound();

        return View(attribute);
    }
}

/// <summary>
/// ViewModel صفحه مدیریت داده‌ها
/// </summary>
public class DatabaseSetupViewModel
{
    public int ProductsCount { get; set; }
    public int ProductItemsCount { get; set; }
    public int AttributesCount { get; set; }
    public int AttributeOptionsCount { get; set; }
    public bool HasDefaultData { get; set; }
    public List<ProductSummary> Products { get; set; } = new();
    public List<AttributeSummary> Attributes { get; set; } = new();
}

/// <summary>
/// خلاصه محصول
/// </summary>
public class ProductSummary
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public string TitleEn { get; set; } = "";
    public ResnaWebServices.CommonLayer.Enums.ProductType ProductType { get; set; }
    public int ItemsCount { get; set; }
    public bool IsActive { get; set; }
}

/// <summary>
/// خلاصه ویژگی
/// </summary>
public class AttributeSummary
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string NameEn { get; set; } = "";
    public ResnaWebServices.CommonLayer.Enums.ProductAttributeType AttributeType { get; set; }
    public int OptionsCount { get; set; }
    public bool IsRequired { get; set; }
}
