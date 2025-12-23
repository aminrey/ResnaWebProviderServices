using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ResnaWebServices.DataLayer.DTOs;
using ResnaWebServices.DataLayer.Entities;
using ResnaWebServices.DataLayer.Interfaces;
using ResnaWebServices.DataLayer.Services;
using ResnaWebServices.DataLayer.ViewModels;

namespace ResnaWebServices.Areas.AdminArea.Controllers;

/// <summary>
/// کنترلر مدیریت محصولات پایه
/// </summary>
[Area("AdminArea")]
[Authorize(Roles = "SuperAdmin,Admin")]
public class ProductsController : Controller
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly AuditLogService _auditLogService;
    private readonly IMapper _mapper;
    private readonly IWebHostEnvironment _environment;

    public ProductsController(
        IUnitOfWork unitOfWork,
        AuditLogService auditLogService,
        IMapper mapper,
        IWebHostEnvironment environment)
    {
        _unitOfWork = unitOfWork;
        _auditLogService = auditLogService;
        _mapper = mapper;
        _environment = environment;
    }

    // GET: AdminArea/Products
    public async Task<IActionResult> Index()
    {
        var products = await _unitOfWork.Products.GetAllWithNavigationsAsync();

        var viewModel = products.Select(p => _mapper.Map<WebProductViewModel>(p)).ToList();

        return View(viewModel);
    }

    // GET: AdminArea/Products/Details/5
    public async Task<IActionResult> Details(int id)
    {
        var product = await _unitOfWork.Products.GetWithDetailsAsync(id);
        if (product == null)
        {
            return NotFound();
        }

        var viewModel = _mapper.Map<WebProductViewModel>(product);
        return View(viewModel);
    }

    // GET: AdminArea/Products/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: AdminArea/Products/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateProductDto input, IFormFile? imageFile)
    {
        if (!ModelState.IsValid)
        {
            return View(input);
        }

        // بررسی یکتا بودن Slug
        if (!await _unitOfWork.Products.IsSlugUniqueAsync(input.Slug))
        {
            ModelState.AddModelError("Slug", "این Slug قبلاً استفاده شده است");
            return View(input);
        }

        // آپلود تصویر
        if (imageFile != null && imageFile.Length > 0)
        {
            var fileName = await UploadImageAsync(imageFile);
            input.ImagePath = fileName;
        }

        // ایجاد محصول
        var product = _mapper.Map<WebProduct>(input);
        await _unitOfWork.Products.AddAsync(product);
        await _unitOfWork.SaveChangesAsync();

        // ثبت لاگ
        await _auditLogService.LogCreateAsync("WebProduct", product.Id, input, $"ایجاد محصول پایه: {product.Title}");

        TempData["SuccessMessage"] = $"محصول {product.Title} با موفقیت ایجاد شد";
        return RedirectToAction(nameof(Index));
    }

    // GET: AdminArea/Products/Edit/5
    public async Task<IActionResult> Edit(int id)
    {
        var product = await _unitOfWork.Products.GetByIdAsync(id);
        if (product == null)
        {
            return NotFound();
        }

        var dto = _mapper.Map<UpdateProductDto>(product);
        return View(dto);
    }

    // POST: AdminArea/Products/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, UpdateProductDto input, IFormFile? imageFile)
    {
        if (id != input.Id)
        {
            return NotFound();
        }

        if (!ModelState.IsValid)
        {
            return View(input);
        }

        var product = await _unitOfWork.Products.GetByIdAsync(input.Id);
        if (product == null)
        {
            return NotFound();
        }

        // ذخیره مقادیر قبلی برای لاگ
        var oldValues = new
        {
            product.Title,
            product.TitleEn,
            product.Slug,
            product.IsActive
        };

        // بررسی یکتا بودن Slug
        if (!await _unitOfWork.Products.IsSlugUniqueAsync(input.Slug, input.Id))
        {
            ModelState.AddModelError("Slug", "این Slug قبلاً استفاده شده است");
            return View(input);
        }

        // آپلود تصویر جدید
        if (imageFile != null && imageFile.Length > 0)
        {
            // حذف تصویر قدیمی
            if (!string.IsNullOrEmpty(product.ImagePath))
            {
                DeleteImage(product.ImagePath);
            }

            var fileName = await UploadImageAsync(imageFile);
            input.ImagePath = fileName;
        }
        else
        {
            input.ImagePath = product.ImagePath;
        }

        // به‌روزرسانی
        _mapper.Map(input, product);
        _unitOfWork.Products.Update(product);
        await _unitOfWork.SaveChangesAsync();

        // ثبت لاگ
        var newValues = new
        {
            product.Title,
            product.TitleEn,
            product.Slug,
            product.IsActive
        };
        await _auditLogService.LogUpdateAsync("WebProduct", product.Id, oldValues, newValues, $"ویرایش محصول: {product.Title}");

        TempData["SuccessMessage"] = "محصول با موفقیت به‌روزرسانی شد";
        return RedirectToAction(nameof(Index));
    }

    // GET: AdminArea/Products/Delete/5
    public async Task<IActionResult> Delete(int id)
    {
        var product = await _unitOfWork.Products.GetByIdAsync(id);
        if (product == null)
        {
            return NotFound();
        }

        // ذخیره اطلاعات برای لاگ
        var oldValues = new
        {
            product.Title,
            product.TitleEn,
            product.Slug
        };

        // حذف نرم
        product.IsDeleted = true;
        product.DeletedDate = DateTime.Now;
        _unitOfWork.Products.Update(product);
        await _unitOfWork.SaveChangesAsync();

        // ثبت لاگ
        await _auditLogService.LogDeleteAsync("WebProduct", product.Id, oldValues, $"حذف محصول: {product.Title}");

        TempData["SuccessMessage"] = $"محصول {product.Title} با موفقیت حذف شد";
        return RedirectToAction(nameof(Index));
    }

    // POST: AdminArea/Products/UpdateDisplayOrder
    [HttpPost]
    public async Task<IActionResult> UpdateDisplayOrder([FromBody] List<UpdateDisplayOrderDto> items)
    {
        try
        {
            foreach (var item in items)
            {
                await _unitOfWork.Products.UpdateDisplayOrderAsync(item.Id, item.DisplayOrder);
            }
            await _unitOfWork.SaveChangesAsync();

            return Json(new { success = true, message = "ترتیب نمایش با موفقیت به‌روزرسانی شد" });
        }
        catch (Exception ex)
        {
            return Json(new { success = false, message = ex.Message });
        }
    }

    // GET: AdminArea/Products/ManageAttributes/5
    public async Task<IActionResult> ManageAttributes(int id)
    {
        var product = await _unitOfWork.Products.GetWithDetailsAsync(id);
        if (product == null)
        {
            return NotFound();
        }

        ViewBag.ProductId = product.Id;
        ViewBag.ProductTitle = product.Title;

        // تمام ویژگی‌ها
        var allAttributes = await _unitOfWork.ProductAttributes.GetAllAsync();
        ViewBag.AvailableAttributes = allAttributes.Select(a => _mapper.Map<WebProductAttributeViewModel>(a)).ToList();

        // ویژگی‌های نقشه شده با فیلتر کردن موارد حذف شده
        var mappedAttributes = product.AttributeMaps
            .Where(am => !am.IsDeleted)
            .Select(am => new ProductAttributeMapViewModel
            {
                AttributeId = am.AttributeId,
                Name = am.Attribute?.Name ?? "",
                NameEn = am.Attribute?.NameEn ?? "",
                IsRequired = am.IsRequired,
                DisplayOrder = am.DisplayOrder
            })
            .OrderBy(am => am.DisplayOrder)
            .ToList();

        return View(mappedAttributes);
    }

    // POST: AdminArea/Products/SaveAttributeMap
    [HttpPost]
    public async Task<IActionResult> SaveAttributeMap(int productId, List<int> attributeIds, List<bool> isRequiredList)
    {
        try
        {
            // حذف نقشه‌های قبلی
            await _unitOfWork.ProductAttributeMaps.DeleteByProductIdAsync(productId);
            await _unitOfWork.SaveChangesAsync();

            // افزودن نقشه‌های جدید
            for (int i = 0; i < attributeIds.Count; i++)
            {
                var map = new WebProductAttributeMap
                {
                    WebProductId = productId,
                    AttributeId = attributeIds[i],
                    IsRequired = isRequiredList[i],
                    DisplayOrder = i + 1,
                    CreatedDate = DateTime.Now
                };
                await _unitOfWork.ProductAttributeMaps.AddAsync(map);
            }
            await _unitOfWork.SaveChangesAsync();

            // ثبت لاگ
            await _auditLogService.LogCreateAsync("WebProductAttributeMap", productId, new { attributeIds }, $"تنظیم ویژگی‌های محصول ID: {productId}");

            TempData["SuccessMessage"] = "ویژگی‌های محصول با موفقیت ذخیره شد";
            return RedirectToAction(nameof(ManageAttributes), new { id = productId });
        }
        catch (Exception ex)
        {
            TempData["ErrorMessage"] = $"خطا در ذخیره‌سازی: {ex.Message}";
            return RedirectToAction(nameof(ManageAttributes), new { id = productId });
        }
    }

    #region Helper Methods

    /// <summary>
    /// آپلود تصویر
    /// </summary>
    private async Task<string> UploadImageAsync(IFormFile file)
    {
        var uploadsFolder = Path.Combine(_environment.WebRootPath, "uploads", "products");
        if (!Directory.Exists(uploadsFolder))
        {
            Directory.CreateDirectory(uploadsFolder);
        }

        var uniqueFileName = $"{Guid.NewGuid()}_{file.FileName}";
        var filePath = Path.Combine(uploadsFolder, uniqueFileName);

        using (var fileStream = new FileStream(filePath, FileMode.Create))
        {
            await file.CopyToAsync(fileStream);
        }

        return $"/uploads/products/{uniqueFileName}";
    }

    /// <summary>
    /// حذف تصویر
    /// </summary>
    private void DeleteImage(string imagePath)
    {
        if (string.IsNullOrEmpty(imagePath)) return;

        var fullPath = Path.Combine(_environment.WebRootPath, imagePath.TrimStart('/'));
        if (System.IO.File.Exists(fullPath))
        {
            System.IO.File.Delete(fullPath);
        }
    }

    #endregion
}
