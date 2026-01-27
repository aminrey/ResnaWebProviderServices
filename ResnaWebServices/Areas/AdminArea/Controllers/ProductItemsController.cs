using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using ResnaWebServices.DataLayer.DTOs;
using ResnaWebServices.DataLayer.Entities;
using ResnaWebServices.DataLayer.Interfaces;
using ResnaWebServices.DataLayer.Services;
using ResnaWebServices.DataLayer.ViewModels;

namespace ResnaWebServices.Areas.AdminArea.Controllers;

/// <summary>
/// کنترلر مدیریت آیتم‌های محصول
/// </summary>
[Area("AdminArea")]
[Authorize(Roles = "SuperAdmin,Admin")]
public class ProductItemsController : Controller
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly AuditLogService _auditLogService;
    private readonly IMapper _mapper;
    private readonly IWebHostEnvironment _environment;

    public ProductItemsController(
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

    // GET: AdminArea/ProductItems
    public async Task<IActionResult> Index(int? productId)
    {
        IEnumerable<WebProductItem> items;

        if (productId.HasValue)
        {
            items = await _unitOfWork.ProductItems.GetByProductIdAsync(productId.Value);
            var product = await _unitOfWork.Products.GetByIdAsync(productId.Value);
            ViewBag.ProductTitle = product?.Title;
        }
        else
        {
            items = await _unitOfWork.ProductItems.GetAllAsync();
        }

        var viewModel = items.Select(i => _mapper.Map<WebProductItemViewModel>(i)).ToList();

        // لیست محصولات برای فیلتر
        var products = await _unitOfWork.Products.GetAllAsync();
        ViewBag.Products = new SelectList(products, "Id", "Title", productId);

        return View(viewModel);
    }

    // GET: AdminArea/ProductItems/Details/5
    public async Task<IActionResult> Details(int id)
    {
        var item = await _unitOfWork.ProductItems.GetWithDetailsAsync(id);
        if (item == null)
        {
            return NotFound();
        }

        var viewModel = _mapper.Map<WebProductItemViewModel>(item);
        return View(viewModel);
    }

    // GET: AdminArea/ProductItems/Create
    public async Task<IActionResult> Create(int? productId)
    {
        await LoadProductsAsync(productId);
        await LoadServicePanelsAsync();
        
        // ایجاد مدل با WebProductId
        var model = new CreateProductItemDto 
        { 
            Title = "",
            TitleEn = "",
            Slug = "",
            WebProductId = productId ?? 0 
        };
        
        // اگر محصول انتخاب شده، ویژگی‌های آن را بارگذاری کن
        if (productId.HasValue && productId.Value > 0)
        {
            await LoadAttributesAsync(productId.Value);
        }
        
        return View(model);
    }

    // POST: AdminArea/ProductItems/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateProductItemDto input, IFormFile? imageFile)
    {
        if (!ModelState.IsValid)
        {
            await LoadProductsAsync(input.WebProductId);
            await LoadServicePanelsAsync(input.SelectedServicePanelIds);
            if (input.WebProductId > 0)
            {
                await LoadAttributesAsync(input.WebProductId);
            }
            return View(input);
        }

        // بررسی یکتا بودن Slug
        if (!await _unitOfWork.ProductItems.IsSlugUniqueAsync(input.Slug))
        {
            ModelState.AddModelError("Slug", "این Slug قبلاً استفاده شده است");
            await LoadProductsAsync(input.WebProductId);
            await LoadServicePanelsAsync(input.SelectedServicePanelIds);
            if (input.WebProductId > 0)
            {
                await LoadAttributesAsync(input.WebProductId);
            }
            return View(input);
        }

        // بررسی یکتا بودن SKU
        if (!string.IsNullOrEmpty(input.SKU) && !await _unitOfWork.ProductItems.IsSKUUniqueAsync(input.SKU))
        {
            ModelState.AddModelError("SKU", "این SKU قبلاً استفاده شده است");
            await LoadProductsAsync(input.WebProductId);
            await LoadServicePanelsAsync(input.SelectedServicePanelIds);
            if (input.WebProductId > 0)
            {
                await LoadAttributesAsync(input.WebProductId);
            }
            return View(input);
        }

        // آپلود تصویر
        if (imageFile != null && imageFile.Length > 0)
        {
            var fileName = await UploadImageAsync(imageFile);
            input.ImagePath = fileName;
        }

        // ایجاد آیتم
        var productItem = _mapper.Map<WebProductItem>(input);
        
        // تنظیم قیمت نهایی برابر با قیمت پایه (در صورت نبود تخفیف)
        if (productItem.BasePrice.HasValue && !productItem.Price.HasValue)
        {
            productItem.Price = productItem.BasePrice;
        }
        
        await _unitOfWork.ProductItems.AddAsync(productItem);
        await _unitOfWork.SaveChangesAsync();

        // ذخیره ویژگی‌ها
        if (input.AttributeValues != null && input.AttributeValues.Any())
        {
            foreach (var attr in input.AttributeValues)
            {
                var attributeValue = new WebProductItemAttributeValue
                {
                    ProductItemId = productItem.Id,
                    AttributeId = attr.Key,
                    CreatedDate = DateTime.Now
                };

                // تشخیص نوع مقدار (OptionId یا CustomValue)
                if (int.TryParse(attr.Value, out int optionId))
                {
                    attributeValue.OptionId = optionId;
                }
                else
                {
                    attributeValue.CustomValue = attr.Value;
                }

                await _unitOfWork.ProductItemAttributeValues.AddAsync(attributeValue);
            }
            await _unitOfWork.SaveChangesAsync();
        }

        // ذخیره مپینگ پنل‌های سرویس
        if (input.SelectedServicePanelIds != null && input.SelectedServicePanelIds.Any())
        {
            foreach (var panelId in input.SelectedServicePanelIds)
            {
                var mapping = new WebProductItemServicePanel
                {
                    ProductItemId = productItem.Id,
                    ServicePanelId = panelId,
                    IsActive = true,
                    CreatedDate = DateTime.Now
                };
                await _unitOfWork.ProductItemServicePanels.AddAsync(mapping);
            }
            await _unitOfWork.SaveChangesAsync();
        }

        // ثبت لاگ
        await _auditLogService.LogCreateAsync("WebProductItem", productItem.Id, input, $"ایجاد آیتم محصول: {productItem.Title}");

        TempData["SuccessMessage"] = $"آیتم محصول {productItem.Title} با موفقیت ایجاد شد";
        return RedirectToAction(nameof(Index), new { productId = input.WebProductId });
    }

    // GET: AdminArea/ProductItems/Edit/5
    public async Task<IActionResult> Edit(int id)
    {
        var item = await _unitOfWork.ProductItems.GetWithDetailsAsync(id);
        if (item == null)
        {
            return NotFound();
        }

        var dto = _mapper.Map<UpdateProductItemDto>(item);
        
        // مقادیر ویژگی‌ها
        dto.AttributeValues = item.AttributeValues.ToDictionary(
            av => av.AttributeId,
            av => av.OptionId.HasValue ? av.OptionId.Value.ToString() : av.CustomValue ?? ""
        );

        // پنل‌های سرویس انتخاب شده
        var selectedPanelIds = await _unitOfWork.ProductItemServicePanels.GetPanelIdsByProductItemIdAsync(id);
        dto.SelectedServicePanelIds = selectedPanelIds.ToList();

        await LoadProductsAsync(item.WebProductId);
        await LoadAttributesAsync(item.WebProductId);
        await LoadServicePanelsAsync(dto.SelectedServicePanelIds);

        return View(dto);
    }

    // POST: AdminArea/ProductItems/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, UpdateProductItemDto input, IFormFile? imageFile)
    {
        // لاگ برای دیباگ
        Console.WriteLine($"Edit POST called: id={id}, input.Id={input.Id}, input.Title={input.Title}");
        
        if (id != input.Id)
        {
            Console.WriteLine($"ID mismatch: route id={id}, model id={input.Id}");
            return NotFound();
        }

        if (!ModelState.IsValid)
        {
            Console.WriteLine("ModelState is invalid:");
            foreach (var error in ModelState.Values.SelectMany(v => v.Errors))
            {
                Console.WriteLine($"  - {error.ErrorMessage}");
            }
            await LoadProductsAsync(input.WebProductId);
            await LoadAttributesAsync(input.WebProductId);
            await LoadServicePanelsAsync(input.SelectedServicePanelIds);
            return View(input);
        }

        var productItem = await _unitOfWork.ProductItems.GetWithDetailsAsync(input.Id);
        if (productItem == null)
        {
            return NotFound();
        }

        // ذخیره مقادیر قبلی
        var oldValues = new
        {
            productItem.Title,
            productItem.TitleEn,
            productItem.Slug,
            productItem.IsActive
        };


        // بررسی یکتا بودن Slug
        if (!await _unitOfWork.ProductItems.IsSlugUniqueAsync(input.Slug, input.Id))
        {
            ModelState.AddModelError("Slug", "این Slug قبلاً استفاده شده است");
            await LoadProductsAsync(input.WebProductId);
            await LoadAttributesAsync(input.WebProductId);
            await LoadServicePanelsAsync(input.SelectedServicePanelIds);
            return View(input);
        }

        // بررسی یکتا بودن SKU
        if (!string.IsNullOrEmpty(input.SKU) && !await _unitOfWork.ProductItems.IsSKUUniqueAsync(input.SKU, input.Id))
        {
            ModelState.AddModelError("SKU", "این SKU قبلاً استفاده شده است");
            await LoadProductsAsync(input.WebProductId);
            await LoadAttributesAsync(input.WebProductId);
            await LoadServicePanelsAsync(input.SelectedServicePanelIds);
            return View(input);
        }

        // آپلود تصویر جدید
        if (imageFile != null && imageFile.Length > 0)
        {
            if (!string.IsNullOrEmpty(productItem.ImagePath))
            {
                DeleteImage(productItem.ImagePath);
            }

            var fileName = await UploadImageAsync(imageFile);
            input.ImagePath = fileName;
        }
        else
        {
            input.ImagePath = productItem.ImagePath;
        }

        // به‌روزرسانی
        _mapper.Map(input, productItem);
        
        // تنظیم قیمت نهایی برابر با قیمت پایه (در صورت نبود تخفیف)
        if (productItem.BasePrice.HasValue && !productItem.Price.HasValue)
        {
            productItem.Price = productItem.BasePrice;
        }
        
        _unitOfWork.ProductItems.Update(productItem);

        // به‌روزرسانی ویژگی‌ها
        await _unitOfWork.ProductItemAttributeValues.DeleteByProductItemIdAsync(productItem.Id);
        await _unitOfWork.SaveChangesAsync();

        if (input.AttributeValues != null && input.AttributeValues.Any())
        {
            foreach (var attr in input.AttributeValues)
            {
                var attributeValue = new WebProductItemAttributeValue
                {
                    ProductItemId = productItem.Id,
                    AttributeId = attr.Key,
                    CreatedDate = DateTime.Now
                };

                if (int.TryParse(attr.Value, out int optionId))
                {
                    attributeValue.OptionId = optionId;
                }
                else
                {
                    attributeValue.CustomValue = attr.Value;
                }

                await _unitOfWork.ProductItemAttributeValues.AddAsync(attributeValue);
            }
        }

        // به‌روزرسانی مپینگ پنل‌های سرویس
        await _unitOfWork.ProductItemServicePanels.DeleteByProductItemIdAsync(productItem.Id);
        if (input.SelectedServicePanelIds != null && input.SelectedServicePanelIds.Any())
        {
            foreach (var panelId in input.SelectedServicePanelIds)
            {
                var mapping = new WebProductItemServicePanel
                {
                    ProductItemId = productItem.Id,
                    ServicePanelId = panelId,
                    IsActive = true,
                    CreatedDate = DateTime.Now
                };
                await _unitOfWork.ProductItemServicePanels.AddAsync(mapping);
            }
        }

        await _unitOfWork.SaveChangesAsync();

        // ثبت لاگ
        var newValues = new
        {
            productItem.Title,
            productItem.TitleEn,
            productItem.Slug,
            productItem.IsActive
        };
        await _auditLogService.LogUpdateAsync("WebProductItem", productItem.Id, oldValues, newValues, $"ویرایش آیتم محصول: {productItem.Title}");

        TempData["SuccessMessage"] = "آیتم محصول با موفقیت به‌روزرسانی شد";
        return RedirectToAction(nameof(Index), new { productId = input.WebProductId });
    }

    // GET: AdminArea/ProductItems/Delete/5
    public async Task<IActionResult> Delete(int id)
    {
        var item = await _unitOfWork.ProductItems.GetByIdAsync(id);
        if (item == null)
        {
            return NotFound();
        }

        var oldValues = new
        {
            item.Title,
            item.TitleEn,
            item.Slug
        };

        // حذف نرم
        item.IsDeleted = true;
        item.DeletedDate = DateTime.Now;
        _unitOfWork.ProductItems.Update(item);
        await _unitOfWork.SaveChangesAsync();

        // ثبت لاگ
        await _auditLogService.LogDeleteAsync("WebProductItem", item.Id, oldValues, $"حذف آیتم محصول: {item.Title}");

        TempData["SuccessMessage"] = $"آیتم محصول {item.Title} با موفقیت حذف شد";
        return RedirectToAction(nameof(Index), new { productId = item.WebProductId });
    }

    // POST: AdminArea/ProductItems/UpdateDisplayOrder
    [HttpPost]
    public async Task<IActionResult> UpdateDisplayOrder([FromBody] List<UpdateDisplayOrderDto> items)
    {
        try
        {
            foreach (var item in items)
            {
                await _unitOfWork.ProductItems.UpdateDisplayOrderAsync(item.Id, item.DisplayOrder);
            }
            await _unitOfWork.SaveChangesAsync();

            return Json(new { success = true, message = "ترتیب نمایش با موفقیت به‌روزرسانی شد" });
        }
        catch (Exception ex)
        {
            return Json(new { success = false, message = ex.Message });
        }
    }

    // GET: AdminArea/ProductItems/GetAttributesByProduct
    [HttpGet]
    public async Task<IActionResult> GetAttributesByProduct(int productId)
    {
        var attributes = await _unitOfWork.ProductAttributes.GetByProductIdAsync(productId);
        var result = attributes.Select(a => new
        {
            a.Id,
            a.Name,
            a.NameEn,
            a.AttributeType,
            a.IsRequired,
            Options = a.Options.Where(o => o.IsActive).Select(o => new
            {
                o.Id,
                o.Value,
                o.ValueEn
            }).ToList()
        }).ToList();

        return Json(result);
    }

    #region Helper Methods

    private async Task LoadProductsAsync(int? selectedId = null)
    {
        var products = await _unitOfWork.Products.GetActiveProductsAsync();
        ViewBag.Products = new SelectList(products, "Id", "Title", selectedId);
    }

    private async Task LoadAttributesAsync(int productId)
    {
        var attributes = await _unitOfWork.ProductAttributes.GetByProductIdAsync(productId);
        ViewBag.Attributes = attributes.Select(a => _mapper.Map<WebProductAttributeViewModel>(a)).ToList();
    }

    private async Task LoadServicePanelsAsync(List<int>? selectedIds = null)
    {
        var panels = await _unitOfWork.ServicePanels.GetActivePanelsAsync();
        ViewBag.ServicePanels = panels.Select(p => new SelectListItem
        {
            Value = p.Id.ToString(),
            Text = $"{p.DisplayName} ({p.Type?.Name})",
            Selected = selectedIds?.Contains(p.Id) ?? false
        }).ToList();
    }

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
