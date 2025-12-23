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
/// کنترلر مدیریت دسته‌بندی محصولات
/// </summary>
[Area("AdminArea")]
[Authorize(Roles = "SuperAdmin,Admin")]
public class ProductCategoriesController : Controller
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly AuditLogService _auditLogService;
    private readonly IMapper _mapper;
    private readonly IWebHostEnvironment _environment;

    public ProductCategoriesController(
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

    /// <summary>
    /// نمایش لیست دسته‌بندی‌ها
    /// </summary>
    public async Task<IActionResult> Index()
    {
        var categories = await _unitOfWork.ProductCategories.GetAllWithChildrenAsync();
        var viewModel = categories.Select(c => _mapper.Map<WebProductCategoryViewModel>(c)).ToList();
        return View(viewModel);
    }

    /// <summary>
    /// نمایش جزئیات دسته‌بندی
    /// </summary>
    public async Task<IActionResult> Details(int id)
    {
        var category = await _unitOfWork.ProductCategories.GetWithProductsAsync(id);
        if (category == null)
        {
            return NotFound();
        }

        var viewModel = _mapper.Map<WebProductCategoryViewModel>(category);
        return View(viewModel);
    }

    /// <summary>
    /// فرم ایجاد دسته‌بندی
    /// </summary>
    public async Task<IActionResult> Create()
    {
        await LoadCategoriesForDropdownAsync();
        return View();
    }

    /// <summary>
    /// ایجاد دسته‌بندی جدید
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateProductCategoryDto input, IFormFile? imageFile)
    {
        if (!ModelState.IsValid)
        {
            await LoadCategoriesForDropdownAsync();
            return View(input);
        }

        // بررسی یکتا بودن Slug
        if (!await _unitOfWork.ProductCategories.IsSlugUniqueAsync(input.Slug))
        {
            ModelState.AddModelError("Slug", "این Slug قبلاً استفاده شده است");
            await LoadCategoriesForDropdownAsync();
            return View(input);
        }

        // آپلود تصویر
        if (imageFile != null && imageFile.Length > 0)
        {
            var fileName = await UploadImageAsync(imageFile);
            input.ImagePath = fileName;
        }

        // ایجاد دسته‌بندی
        var category = _mapper.Map<WebProductCategory>(input);
        await _unitOfWork.ProductCategories.AddAsync(category);
        await _unitOfWork.SaveChangesAsync();

        // ثبت لاگ
        await _auditLogService.LogCreateAsync("WebProductCategory", category.Id, input, $"ایجاد دسته‌بندی: {category.Name}");

        TempData["SuccessMessage"] = $"دسته‌بندی {category.Name} با موفقیت ایجاد شد";
        return RedirectToAction(nameof(Index));
    }

    /// <summary>
    /// فرم ویرایش دسته‌بندی
    /// </summary>
    public async Task<IActionResult> Edit(int id)
    {
        var category = await _unitOfWork.ProductCategories.GetByIdAsync(id);
        if (category == null)
        {
            return NotFound();
        }

        var dto = _mapper.Map<UpdateProductCategoryDto>(category);
        await LoadCategoriesForDropdownAsync(id);
        return View(dto);
    }

    /// <summary>
    /// ویرایش دسته‌بندی
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, UpdateProductCategoryDto input, IFormFile? imageFile)
    {
        if (id != input.Id)
        {
            return NotFound();
        }

        if (!ModelState.IsValid)
        {
            await LoadCategoriesForDropdownAsync(id);
            return View(input);
        }

        var category = await _unitOfWork.ProductCategories.GetByIdAsync(id);
        if (category == null)
        {
            return NotFound();
        }

        // ذخیره مقادیر قبلی برای لاگ
        var oldValues = new
        {
            category.Name,
            category.NameEn,
            category.Slug,
            category.ParentId,
            category.IsActive
        };

        // بررسی یکتا بودن Slug
        if (!await _unitOfWork.ProductCategories.IsSlugUniqueAsync(input.Slug, id))
        {
            ModelState.AddModelError("Slug", "این Slug قبلاً استفاده شده است");
            await LoadCategoriesForDropdownAsync(id);
            return View(input);
        }

        // جلوگیری از انتخاب خود یا زیردسته‌ها به عنوان والد
        if (input.ParentId == id)
        {
            ModelState.AddModelError("ParentId", "دسته‌بندی نمی‌تواند والد خودش باشد");
            await LoadCategoriesForDropdownAsync(id);
            return View(input);
        }

        // آپلود تصویر جدید
        if (imageFile != null && imageFile.Length > 0)
        {
            // حذف تصویر قدیمی
            if (!string.IsNullOrEmpty(category.ImagePath))
            {
                DeleteImage(category.ImagePath);
            }

            var fileName = await UploadImageAsync(imageFile);
            input.ImagePath = fileName;
        }
        else
        {
            input.ImagePath = category.ImagePath;
        }

        // به‌روزرسانی
        _mapper.Map(input, category);
        _unitOfWork.ProductCategories.Update(category);
        await _unitOfWork.SaveChangesAsync();

        // ثبت لاگ
        var newValues = new
        {
            category.Name,
            category.NameEn,
            category.Slug,
            category.ParentId,
            category.IsActive
        };
        await _auditLogService.LogUpdateAsync("WebProductCategory", category.Id, oldValues, newValues, $"ویرایش دسته‌بندی: {category.Name}");

        TempData["SuccessMessage"] = "دسته‌بندی با موفقیت به‌روزرسانی شد";
        return RedirectToAction(nameof(Index));
    }

    /// <summary>
    /// حذف دسته‌بندی
    /// </summary>
    public async Task<IActionResult> Delete(int id)
    {
        var category = await _unitOfWork.ProductCategories.GetWithProductsAsync(id);
        if (category == null)
        {
            return NotFound();
        }

        // بررسی وجود زیردسته
        if (category.Children.Any())
        {
            TempData["ErrorMessage"] = "این دسته‌بندی دارای زیردسته است و نمی‌توان آن را حذف کرد";
            return RedirectToAction(nameof(Index));
        }

        // بررسی وجود محصول
        if (category.Products.Any())
        {
            TempData["ErrorMessage"] = "این دسته‌بندی دارای محصول است و نمی‌توان آن را حذف کرد";
            return RedirectToAction(nameof(Index));
        }

        // ذخیره اطلاعات برای لاگ
        var oldValues = new
        {
            category.Name,
            category.NameEn,
            category.Slug
        };

        // حذف نرم
        category.IsDeleted = true;
        category.DeletedDate = DateTime.Now;
        _unitOfWork.ProductCategories.Update(category);
        await _unitOfWork.SaveChangesAsync();

        // ثبت لاگ
        await _auditLogService.LogDeleteAsync("WebProductCategory", category.Id, oldValues, $"حذف دسته‌بندی: {category.Name}");

        TempData["SuccessMessage"] = $"دسته‌بندی {category.Name} با موفقیت حذف شد";
        return RedirectToAction(nameof(Index));
    }

    /// <summary>
    /// به‌روزرسانی ترتیب نمایش
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> UpdateDisplayOrder([FromBody] List<UpdateDisplayOrderDto> items)
    {
        try
        {
            foreach (var item in items)
            {
                await _unitOfWork.ProductCategories.UpdateDisplayOrderAsync(item.Id, item.DisplayOrder);
            }
            await _unitOfWork.SaveChangesAsync();

            return Json(new { success = true, message = "ترتیب نمایش با موفقیت به‌روزرسانی شد" });
        }
        catch (Exception ex)
        {
            return Json(new { success = false, message = ex.Message });
        }
    }

    #region متدهای کمکی

    /// <summary>
    /// بارگذاری دسته‌بندی‌ها برای Dropdown
    /// </summary>
    private async Task LoadCategoriesForDropdownAsync(int? excludeId = null)
    {
        var categories = await _unitOfWork.ProductCategories.GetActiveCategoriesAsync();
        
        // فیلتر کردن دسته‌بندی فعلی و زیردسته‌هایش
        if (excludeId.HasValue)
        {
            categories = categories.Where(c => c.Id != excludeId.Value).ToList();
        }

        var selectList = BuildCategorySelectList(categories.ToList(), null, 0);
        ViewBag.Categories = selectList;
    }

    /// <summary>
    /// ساخت لیست سلسله‌مراتبی دسته‌بندی‌ها
    /// </summary>
    private List<CategorySelectViewModel> BuildCategorySelectList(
        List<WebProductCategory> categories, 
        int? parentId, 
        int level)
    {
        var result = new List<CategorySelectViewModel>();

        var items = categories.Where(c => c.ParentId == parentId).OrderBy(c => c.DisplayOrder);
        
        foreach (var item in items)
        {
            result.Add(new CategorySelectViewModel
            {
                Id = item.Id,
                Name = item.Name,
                ParentId = item.ParentId,
                Level = level
            });

            // زیردسته‌ها
            result.AddRange(BuildCategorySelectList(categories, item.Id, level + 1));
        }

        return result;
    }

    /// <summary>
    /// آپلود تصویر
    /// </summary>
    private async Task<string> UploadImageAsync(IFormFile imageFile)
    {
        var uploadsFolder = Path.Combine(_environment.WebRootPath, "uploads", "categories");
        if (!Directory.Exists(uploadsFolder))
        {
            Directory.CreateDirectory(uploadsFolder);
        }

        var uniqueFileName = Guid.NewGuid().ToString() + "_" + imageFile.FileName;
        var filePath = Path.Combine(uploadsFolder, uniqueFileName);

        using (var fileStream = new FileStream(filePath, FileMode.Create))
        {
            await imageFile.CopyToAsync(fileStream);
        }

        return "/uploads/categories/" + uniqueFileName;
    }

    /// <summary>
    /// حذف تصویر
    /// </summary>
    private void DeleteImage(string imagePath)
    {
        if (string.IsNullOrEmpty(imagePath)) return;

        var filePath = Path.Combine(_environment.WebRootPath, imagePath.TrimStart('/'));
        if (System.IO.File.Exists(filePath))
        {
            System.IO.File.Delete(filePath);
        }
    }

    #endregion
}
