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
/// کنترلر مدیریت تخفیف‌های پلکانی
/// </summary>
[Area("AdminArea")]
[Authorize(Roles = "SuperAdmin,Admin")]
public class PricingTiersController : Controller
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly AuditLogService _auditLogService;
    private readonly IMapper _mapper;

    public PricingTiersController(
        IUnitOfWork unitOfWork,
        AuditLogService auditLogService,
        IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _auditLogService = auditLogService;
        _mapper = mapper;
    }

    /// <summary>
    /// نمایش لیست تخفیف‌های پلکانی
    /// </summary>
    public async Task<IActionResult> Index()
    {
        var tiers = await _unitOfWork.PricingTiers.GetAllWithDetailsAsync();
        var viewModel = tiers.Select(t =>
        {
            var vm = _mapper.Map<WebPricingTierViewModel>(t);
            vm.DiscountDisplay = FormatDiscountDisplay(t.DiscountValue, t.DiscountType?.Key ?? "");
            return vm;
        }).ToList();

        return View(viewModel);
    }

    /// <summary>
    /// نمایش جزئیات تخفیف پلکانی
    /// </summary>
    public async Task<IActionResult> Details(int id)
    {
        var tier = await _unitOfWork.PricingTiers.GetWithDetailsAsync(id);
        if (tier == null)
        {
            return NotFound();
        }

        var viewModel = _mapper.Map<WebPricingTierViewModel>(tier);
        viewModel.DiscountDisplay = FormatDiscountDisplay(tier.DiscountValue, tier.DiscountType?.Key ?? "");
        return View(viewModel);
    }

    /// <summary>
    /// فرم ایجاد تخفیف پلکانی
    /// </summary>
    public async Task<IActionResult> Create()
    {
        await LoadDropdownsAsync();
        return View();
    }

    /// <summary>
    /// ایجاد تخفیف پلکانی جدید
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreatePricingTierDto input)
    {
        if (!ModelState.IsValid)
        {
            await LoadDropdownsAsync();
            return View(input);
        }

        // اعتبارسنجی بازه
        if (input.MaxValue.HasValue && input.MaxValue < input.MinValue)
        {
            ModelState.AddModelError("MaxValue", "حداکثر مقدار باید بزرگتر یا مساوی حداقل باشد");
            await LoadDropdownsAsync();
            return View(input);
        }

        // ایجاد تخفیف پلکانی
        var tier = _mapper.Map<WebPricingTier>(input);
        await _unitOfWork.PricingTiers.AddAsync(tier);
        await _unitOfWork.SaveChangesAsync();

        // ثبت لاگ
        await _auditLogService.LogCreateAsync("WebPricingTier", tier.Id, input, $"ایجاد تخفیف پلکانی: {tier.Name}");

        TempData["SuccessMessage"] = $"تخفیف پلکانی {tier.Name} با موفقیت ایجاد شد";
        return RedirectToAction(nameof(Index));
    }

    /// <summary>
    /// فرم ویرایش تخفیف پلکانی
    /// </summary>
    public async Task<IActionResult> Edit(int id)
    {
        var tier = await _unitOfWork.PricingTiers.GetWithDetailsAsync(id);
        if (tier == null)
        {
            return NotFound();
        }

        var dto = _mapper.Map<UpdatePricingTierDto>(tier);
        await LoadDropdownsAsync();
        return View(dto);
    }

    /// <summary>
    /// ویرایش تخفیف پلکانی
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, UpdatePricingTierDto input)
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

        var tier = await _unitOfWork.PricingTiers.GetByIdAsync(id);
        if (tier == null)
        {
            return NotFound();
        }

        // اعتبارسنجی بازه
        if (input.MaxValue.HasValue && input.MaxValue < input.MinValue)
        {
            ModelState.AddModelError("MaxValue", "حداکثر مقدار باید بزرگتر یا مساوی حداقل باشد");
            await LoadDropdownsAsync();
            return View(input);
        }

        // ذخیره مقادیر قبلی برای لاگ
        var oldValues = new
        {
            tier.Name,
            tier.MinValue,
            tier.MaxValue,
            tier.DiscountValue,
            tier.IsActive
        };

        // به‌روزرسانی
        _mapper.Map(input, tier);
        _unitOfWork.PricingTiers.Update(tier);
        await _unitOfWork.SaveChangesAsync();

        // ثبت لاگ
        var newValues = new
        {
            tier.Name,
            tier.MinValue,
            tier.MaxValue,
            tier.DiscountValue,
            tier.IsActive
        };
        await _auditLogService.LogUpdateAsync("WebPricingTier", tier.Id, oldValues, newValues, $"ویرایش تخفیف پلکانی: {tier.Name}");

        TempData["SuccessMessage"] = "تخفیف پلکانی با موفقیت به‌روزرسانی شد";
        return RedirectToAction(nameof(Index));
    }

    /// <summary>
    /// حذف تخفیف پلکانی
    /// </summary>
    public async Task<IActionResult> Delete(int id)
    {
        var tier = await _unitOfWork.PricingTiers.GetByIdAsync(id);
        if (tier == null)
        {
            return NotFound();
        }

        // ذخیره اطلاعات برای لاگ
        var oldValues = new
        {
            tier.Name,
            tier.MinValue,
            tier.MaxValue,
            tier.DiscountValue
        };

        // حذف نرم
        tier.IsDeleted = true;
        tier.DeletedDate = DateTime.Now;
        _unitOfWork.PricingTiers.Update(tier);
        await _unitOfWork.SaveChangesAsync();

        // ثبت لاگ
        await _auditLogService.LogDeleteAsync("WebPricingTier", tier.Id, oldValues, $"حذف تخفیف پلکانی: {tier.Name}");

        TempData["SuccessMessage"] = $"تخفیف پلکانی {tier.Name} با موفقیت حذف شد";
        return RedirectToAction(nameof(Index));
    }

    #region متدهای کمکی

    /// <summary>
    /// بارگذاری Dropdown ها
    /// </summary>
    private async Task LoadDropdownsAsync()
    {
        // انواع پله
        var tierTypes = await _unitOfWork.PricingTierTypes.GetActiveAsync();
        ViewBag.TierTypes = new SelectList(tierTypes, "Id", "Name");

        // انواع تخفیف
        var discountTypes = await _unitOfWork.DiscountTypes.GetActiveAsync();
        ViewBag.DiscountTypes = new SelectList(discountTypes, "Id", "Name");

        // محصولات
        var products = await _unitOfWork.Products.GetActiveProductsAsync();
        ViewBag.Products = new SelectList(products, "Id", "Title");

        // دسته‌بندی‌ها
        var categories = await _unitOfWork.ProductCategories.GetActiveCategoriesAsync();
        ViewBag.Categories = new SelectList(categories, "Id", "Name");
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

    #endregion
}
