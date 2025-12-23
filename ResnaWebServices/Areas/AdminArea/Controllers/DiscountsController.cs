using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using ResnaWebServices.DataLayer.Entities;
using ResnaWebServices.DataLayer.Interfaces;
using ResnaWebServices.DataLayer.Services;
using ResnaWebServices.DataLayer.ViewModels;

namespace ResnaWebServices.Areas.AdminArea.Controllers;

/// <summary>
/// کنترلر مدیریت تخفیف‌های عمومی
/// </summary>
[Area("AdminArea")]
[Authorize(Roles = "SuperAdmin,Admin")]
public class DiscountsController : Controller
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly AuditLogService _auditLogService;
    private readonly IMapper _mapper;

    public DiscountsController(
        IUnitOfWork unitOfWork,
        AuditLogService auditLogService,
        IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _auditLogService = auditLogService;
        _mapper = mapper;
    }

    /// <summary>
    /// نمایش لیست تخفیف‌ها
    /// </summary>
    public async Task<IActionResult> Index()
    {
        var discounts = await _unitOfWork.Discounts.GetAllWithDetailsAsync();
        var viewModel = discounts.Select(d =>
        {
            var vm = _mapper.Map<WebDiscountViewModel>(d);
            vm.DiscountDisplay = FormatDiscountDisplay(d.DiscountValue, d.DiscountType?.Key ?? "");
            return vm;
        }).ToList();

        return View(viewModel);
    }

    /// <summary>
    /// نمایش جزئیات تخفیف
    /// </summary>
    public async Task<IActionResult> Details(int id)
    {
        var discount = await _unitOfWork.Discounts.GetWithScopesAsync(id);
        if (discount == null)
        {
            return NotFound();
        }

        var viewModel = _mapper.Map<WebDiscountViewModel>(discount);
        viewModel.DiscountDisplay = FormatDiscountDisplay(discount.DiscountValue, discount.DiscountType?.Key ?? "");
        
        // تکمیل نام موجودیت‌های محدوده
        await FillScopeEntityNamesAsync(viewModel.Scopes);
        
        return View(viewModel);
    }

    /// <summary>
    /// فرم ایجاد تخفیف
    /// </summary>
    public async Task<IActionResult> Create()
    {
        await LoadDropdownsAsync();
        return View();
    }

    /// <summary>
    /// ایجاد تخفیف جدید
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateDiscountDto input)
    {
        if (!ModelState.IsValid)
        {
            await LoadDropdownsAsync();
            return View(input);
        }

        // بررسی یکتا بودن کد تخفیف
        if (!string.IsNullOrWhiteSpace(input.Code))
        {
            if (!await _unitOfWork.Discounts.IsCodeUniqueAsync(input.Code))
            {
                ModelState.AddModelError("Code", "این کد تخفیف قبلاً استفاده شده است");
                await LoadDropdownsAsync();
                return View(input);
            }
        }

        // اعتبارسنجی تاریخ
        if (input.StartDate.HasValue && input.EndDate.HasValue && input.EndDate < input.StartDate)
        {
            ModelState.AddModelError("EndDate", "تاریخ پایان باید بعد از تاریخ شروع باشد");
            await LoadDropdownsAsync();
            return View(input);
        }

        // ایجاد تخفیف
        var discount = _mapper.Map<WebDiscount>(input);
        await _unitOfWork.Discounts.AddAsync(discount);
        await _unitOfWork.SaveChangesAsync();

        // ایجاد محدوده‌ها
        foreach (var scopeDto in input.Scopes)
        {
            var scope = _mapper.Map<WebDiscountScope>(scopeDto);
            scope.DiscountId = discount.Id;
            await _unitOfWork.DiscountScopes.AddAsync(scope);
        }
        await _unitOfWork.SaveChangesAsync();

        // ثبت لاگ
        await _auditLogService.LogCreateAsync("WebDiscount", discount.Id, input, $"ایجاد تخفیف: {discount.Name}");

        TempData["SuccessMessage"] = $"تخفیف {discount.Name} با موفقیت ایجاد شد";
        return RedirectToAction(nameof(Index));
    }

    /// <summary>
    /// فرم ویرایش تخفیف
    /// </summary>
    public async Task<IActionResult> Edit(int id)
    {
        var discount = await _unitOfWork.Discounts.GetWithScopesAsync(id);
        if (discount == null)
        {
            return NotFound();
        }

        var dto = _mapper.Map<UpdateDiscountDto>(discount);
        
        // تبدیل محدوده‌ها
        dto.Scopes = discount.Scopes.Select(s => new CreateDiscountScopeDto
        {
            ScopeTypeId = s.ScopeTypeId,
            EntityId = s.EntityId
        }).ToList();

        await LoadDropdownsAsync();
        return View(dto);
    }

    /// <summary>
    /// ویرایش تخفیف
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, UpdateDiscountDto input)
    {
        if (id != input.Id)
        {
            return NotFound();
        }

        if (!ModelState.IsValid)
        {
            await LoadDropdownsAsync();
            return View(input);
        }

        var discount = await _unitOfWork.Discounts.GetByIdAsync(id);
        if (discount == null)
        {
            return NotFound();
        }

        // بررسی یکتا بودن کد تخفیف
        if (!string.IsNullOrWhiteSpace(input.Code))
        {
            if (!await _unitOfWork.Discounts.IsCodeUniqueAsync(input.Code, id))
            {
                ModelState.AddModelError("Code", "این کد تخفیف قبلاً استفاده شده است");
                await LoadDropdownsAsync();
                return View(input);
            }
        }

        // اعتبارسنجی تاریخ
        if (input.StartDate.HasValue && input.EndDate.HasValue && input.EndDate < input.StartDate)
        {
            ModelState.AddModelError("EndDate", "تاریخ پایان باید بعد از تاریخ شروع باشد");
            await LoadDropdownsAsync();
            return View(input);
        }

        // ذخیره مقادیر قبلی برای لاگ
        var oldValues = new
        {
            discount.Name,
            discount.Code,
            discount.DiscountValue,
            discount.IsActive
        };

        // به‌روزرسانی تخفیف
        _mapper.Map(input, discount);
        _unitOfWork.Discounts.Update(discount);

        // حذف محدوده‌های قبلی
        await _unitOfWork.DiscountScopes.DeleteByDiscountIdAsync(id);
        await _unitOfWork.SaveChangesAsync();

        // ایجاد محدوده‌های جدید
        foreach (var scopeDto in input.Scopes)
        {
            var scope = _mapper.Map<WebDiscountScope>(scopeDto);
            scope.DiscountId = discount.Id;
            await _unitOfWork.DiscountScopes.AddAsync(scope);
        }
        await _unitOfWork.SaveChangesAsync();

        // ثبت لاگ
        var newValues = new
        {
            discount.Name,
            discount.Code,
            discount.DiscountValue,
            discount.IsActive
        };
        await _auditLogService.LogUpdateAsync("WebDiscount", discount.Id, oldValues, newValues, $"ویرایش تخفیف: {discount.Name}");

        TempData["SuccessMessage"] = "تخفیف با موفقیت به‌روزرسانی شد";
        return RedirectToAction(nameof(Index));
    }

    /// <summary>
    /// حذف تخفیف
    /// </summary>
    public async Task<IActionResult> Delete(int id)
    {
        var discount = await _unitOfWork.Discounts.GetByIdAsync(id);
        if (discount == null)
        {
            return NotFound();
        }

        // ذخیره اطلاعات برای لاگ
        var oldValues = new
        {
            discount.Name,
            discount.Code,
            discount.DiscountValue
        };

        // حذف نرم
        discount.IsDeleted = true;
        discount.DeletedDate = DateTime.Now;
        _unitOfWork.Discounts.Update(discount);
        await _unitOfWork.SaveChangesAsync();

        // ثبت لاگ
        await _auditLogService.LogDeleteAsync("WebDiscount", discount.Id, oldValues, $"حذف تخفیف: {discount.Name}");

        TempData["SuccessMessage"] = $"تخفیف {discount.Name} با موفقیت حذف شد";
        return RedirectToAction(nameof(Index));
    }

    /// <summary>
    /// اعتبارسنجی کد تخفیف (Ajax)
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> ValidateCode(string code)
    {
        var discount = await _unitOfWork.Discounts.GetByCodeAsync(code);
        
        if (discount == null)
        {
            return Json(new { valid = false, message = "کد تخفیف یافت نشد" });
        }

        if (!await _unitOfWork.Discounts.IsValidAsync(discount.Id))
        {
            return Json(new { valid = false, message = "کد تخفیف معتبر نیست" });
        }

        var discountType = await _unitOfWork.DiscountTypes.GetByIdAsync(discount.DiscountTypeId);
        var discountDisplay = FormatDiscountDisplay(discount.DiscountValue, discountType?.Key ?? "");

        return Json(new 
        { 
            valid = true, 
            message = $"تخفیف {discountDisplay} اعمال می‌شود",
            discountId = discount.Id,
            discountValue = discount.DiscountValue,
            discountTypeKey = discountType?.Key
        });
    }

    #region متدهای کمکی

    /// <summary>
    /// بارگذاری Dropdown ها
    /// </summary>
    private async Task LoadDropdownsAsync()
    {
        // انواع تخفیف
        var discountTypes = await _unitOfWork.DiscountTypes.GetActiveAsync();
        ViewBag.DiscountTypes = new SelectList(discountTypes, "Id", "Name");

        // انواع محدوده
        var scopeTypes = await _unitOfWork.DiscountScopeTypes.GetActiveAsync();
        ViewBag.ScopeTypes = new SelectList(scopeTypes, "Id", "Name");

        // محصولات
        var products = await _unitOfWork.Products.GetActiveProductsAsync();
        ViewBag.Products = new SelectList(products, "Id", "Title");

        // دسته‌بندی‌ها
        var categories = await _unitOfWork.ProductCategories.GetActiveCategoriesAsync();
        ViewBag.Categories = new SelectList(categories, "Id", "Name");

        // آیتم‌های محصول
        var productItems = await _unitOfWork.ProductItems.GetActiveItemsAsync();
        ViewBag.ProductItems = new SelectList(productItems, "Id", "Title");
    }

    /// <summary>
    /// فرمت نمایش تخفیف
    /// </summary>
    private string FormatDiscountDisplay(decimal value, string discountTypeKey)
    {
        return discountTypeKey == "Percentage"
            ? $"{value:N0}%"
            : $"{value:N0} تومان";
    }

    /// <summary>
    /// تکمیل نام موجودیت‌های محدوده
    /// </summary>
    private async Task FillScopeEntityNamesAsync(List<WebDiscountScopeViewModel> scopes)
    {
        foreach (var scope in scopes)
        {
            if (!scope.EntityId.HasValue) continue;

            var scopeType = await _unitOfWork.DiscountScopeTypes.GetByIdAsync(scope.ScopeTypeId);
            if (scopeType == null) continue;

            scope.EntityName = scopeType.Key switch
            {
                "Category" => (await _unitOfWork.ProductCategories.GetByIdAsync(scope.EntityId.Value))?.Name,
                "Product" => (await _unitOfWork.Products.GetByIdAsync(scope.EntityId.Value))?.Title,
                "ProductItem" => (await _unitOfWork.ProductItems.GetByIdAsync(scope.EntityId.Value))?.Title,
                _ => null
            };
        }
    }

    #endregion
}
