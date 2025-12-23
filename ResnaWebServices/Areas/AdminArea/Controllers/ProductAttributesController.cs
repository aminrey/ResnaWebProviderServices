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
/// کنترلر مدیریت ویژگی‌های محصول
/// </summary>
[Area("AdminArea")]
[Authorize(Roles = "SuperAdmin,Admin")]
public class ProductAttributesController : Controller
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly AuditLogService _auditLogService;
    private readonly IMapper _mapper;

    public ProductAttributesController(
        IUnitOfWork unitOfWork,
        AuditLogService auditLogService,
        IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _auditLogService = auditLogService;
        _mapper = mapper;
    }

    // GET: AdminArea/ProductAttributes
    public async Task<IActionResult> Index()
    {
        var attributes = await _unitOfWork.ProductAttributes.GetAllWithOptionsAsync();
        var viewModel = attributes.Select(a => _mapper.Map<WebProductAttributeViewModel>(a)).ToList();

        return View(viewModel);
    }

    // GET: AdminArea/ProductAttributes/Details/5
    public async Task<IActionResult> Details(int id)
    {
        var attribute = await _unitOfWork.ProductAttributes.GetWithOptionsAsync(id);
        if (attribute == null)
        {
            return NotFound();
        }

        var viewModel = _mapper.Map<WebProductAttributeViewModel>(attribute);
        return View(viewModel);
    }

    // GET: AdminArea/ProductAttributes/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: AdminArea/ProductAttributes/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateProductAttributeDto input)
    {
        if (!ModelState.IsValid)
        {
            return View(input);
        }

        var attribute = _mapper.Map<WebProductAttribute>(input);
        await _unitOfWork.ProductAttributes.AddAsync(attribute);
        await _unitOfWork.SaveChangesAsync();

        // ثبت لاگ
        await _auditLogService.LogCreateAsync("WebProductAttribute", attribute.Id, input, $"ایجاد ویژگی: {attribute.Name}");

        TempData["SuccessMessage"] = $"ویژگی {attribute.Name} با موفقیت ایجاد شد";
        return RedirectToAction(nameof(Index));
    }

    // GET: AdminArea/ProductAttributes/Edit/5
    public async Task<IActionResult> Edit(int id)
    {
        var attribute = await _unitOfWork.ProductAttributes.GetByIdAsync(id);
        if (attribute == null)
        {
            return NotFound();
        }

        var dto = _mapper.Map<UpdateProductAttributeDto>(attribute);
        return View(dto);
    }

    // POST: AdminArea/ProductAttributes/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, UpdateProductAttributeDto input)
    {
        if (id != input.Id)
        {
            return NotFound();
        }

        if (!ModelState.IsValid)
        {
            return View(input);
        }

        var attribute = await _unitOfWork.ProductAttributes.GetByIdAsync(input.Id);
        if (attribute == null)
        {
            return NotFound();
        }

        // ذخیره مقادیر قبلی
        var oldValues = new
        {
            attribute.Name,
            attribute.NameEn,
            attribute.AttributeType
        };

        // به‌روزرسانی
        _mapper.Map(input, attribute);
        _unitOfWork.ProductAttributes.Update(attribute);
        await _unitOfWork.SaveChangesAsync();

        // ثبت لاگ
        var newValues = new
        {
            attribute.Name,
            attribute.NameEn,
            attribute.AttributeType
        };
        await _auditLogService.LogUpdateAsync("WebProductAttribute", attribute.Id, oldValues, newValues, $"ویرایش ویژگی: {attribute.Name}");

        TempData["SuccessMessage"] = "ویژگی با موفقیت به‌روزرسانی شد";
        return RedirectToAction(nameof(Index));
    }

    // GET: AdminArea/ProductAttributes/Delete/5
    public async Task<IActionResult> Delete(int id)
    {
        var attribute = await _unitOfWork.ProductAttributes.GetByIdAsync(id);
        if (attribute == null)
        {
            return NotFound();
        }

        var oldValues = new
        {
            attribute.Name,
            attribute.NameEn
        };

        // حذف نرم
        attribute.IsDeleted = true;
        attribute.DeletedDate = DateTime.Now;
        _unitOfWork.ProductAttributes.Update(attribute);
        await _unitOfWork.SaveChangesAsync();

        // ثبت لاگ
        await _auditLogService.LogDeleteAsync("WebProductAttribute", attribute.Id, oldValues, $"حذف ویژگی: {attribute.Name}");

        TempData["SuccessMessage"] = $"ویژگی {attribute.Name} با موفقیت حذف شد";
        return RedirectToAction(nameof(Index));
    }

    // POST: AdminArea/ProductAttributes/UpdateDisplayOrder
    [HttpPost]
    public async Task<IActionResult> UpdateDisplayOrder([FromBody] List<UpdateDisplayOrderDto> items)
    {
        try
        {
            foreach (var item in items)
            {
                await _unitOfWork.ProductAttributes.UpdateDisplayOrderAsync(item.Id, item.DisplayOrder);
            }
            await _unitOfWork.SaveChangesAsync();

            return Json(new { success = true, message = "ترتیب نمایش با موفقیت به‌روزرسانی شد" });
        }
        catch (Exception ex)
        {
            return Json(new { success = false, message = ex.Message });
        }
    }

    // GET: AdminArea/ProductAttributes/ManageOptions/5
    public async Task<IActionResult> ManageOptions(int id)
    {
        var attribute = await _unitOfWork.ProductAttributes.GetWithOptionsAsync(id);
        if (attribute == null)
        {
            return NotFound();
        }

        ViewBag.AttributeId = attribute.Id;
        ViewBag.AttributeName = attribute.Name;
        ViewBag.AttributeType = attribute.AttributeType;

        var viewModel = attribute.Options.Select(o => _mapper.Map<AttributeOptionViewModel>(o)).ToList();
        return View(viewModel);
    }

    // POST: AdminArea/ProductAttributes/CreateOption
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateOption(CreateAttributeOptionDto input)
    {
        if (!ModelState.IsValid)
        {
            TempData["ErrorMessage"] = "داده‌های ورودی نامعتبر است";
            return RedirectToAction(nameof(ManageOptions), new { id = input.AttributeId });
        }

        var option = _mapper.Map<WebProductAttributeOption>(input);
        await _unitOfWork.ProductAttributeOptions.AddAsync(option);
        await _unitOfWork.SaveChangesAsync();

        // ثبت لاگ
        await _auditLogService.LogCreateAsync("WebProductAttributeOption", option.Id, input, $"ایجاد گزینه ویژگی: {option.Value}");

        TempData["SuccessMessage"] = $"گزینه {option.Value} با موفقیت اضافه شد";
        return RedirectToAction(nameof(ManageOptions), new { id = input.AttributeId });
    }

    // POST: AdminArea/ProductAttributes/EditOption
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EditOption(UpdateAttributeOptionDto input)
    {
        if (!ModelState.IsValid)
        {
            TempData["ErrorMessage"] = "داده‌های ورودی نامعتبر است";
            return RedirectToAction(nameof(ManageOptions), new { id = input.AttributeId });
        }

        var option = await _unitOfWork.ProductAttributeOptions.GetByIdAsync(input.Id);
        if (option == null)
        {
            return NotFound();
        }

        var oldValues = new { option.Value, option.ValueEn, option.IsActive };

        _mapper.Map(input, option);
        _unitOfWork.ProductAttributeOptions.Update(option);
        await _unitOfWork.SaveChangesAsync();

        // ثبت لاگ
        var newValues = new { option.Value, option.ValueEn, option.IsActive };
        await _auditLogService.LogUpdateAsync("WebProductAttributeOption", option.Id, oldValues, newValues, $"ویرایش گزینه ویژگی: {option.Value}");

        TempData["SuccessMessage"] = "گزینه با موفقیت به‌روزرسانی شد";
        return RedirectToAction(nameof(ManageOptions), new { id = input.AttributeId });
    }

    // POST: AdminArea/ProductAttributes/DeleteOption
    [HttpPost]
    public async Task<IActionResult> DeleteOption(int id, int attributeId)
    {
        var option = await _unitOfWork.ProductAttributeOptions.GetByIdAsync(id);
        if (option == null)
        {
            return Json(new { success = false, message = "گزینه یافت نشد" });
        }

        var oldValues = new { option.Value, option.ValueEn };

        // حذف نرم
        option.IsDeleted = true;
        option.DeletedDate = DateTime.Now;
        _unitOfWork.ProductAttributeOptions.Update(option);
        await _unitOfWork.SaveChangesAsync();

        // ثبت لاگ
        await _auditLogService.LogDeleteAsync("WebProductAttributeOption", option.Id, oldValues, $"حذف گزینه ویژگی: {option.Value}");

        return Json(new { success = true, message = "گزینه با موفقیت حذف شد" });
    }

    // POST: AdminArea/ProductAttributes/UpdateOptionDisplayOrder
    [HttpPost]
    public async Task<IActionResult> UpdateOptionDisplayOrder([FromBody] List<UpdateDisplayOrderDto> items)
    {
        try
        {
            foreach (var item in items)
            {
                await _unitOfWork.ProductAttributeOptions.UpdateDisplayOrderAsync(item.Id, item.DisplayOrder);
            }
            await _unitOfWork.SaveChangesAsync();

            return Json(new { success = true, message = "ترتیب نمایش با موفقیت به‌روزرسانی شد" });
        }
        catch (Exception ex)
        {
            return Json(new { success = false, message = ex.Message });
        }
    }

    // POST: AdminArea/ProductAttributes/ActivateAllOptions
    [HttpPost]
    public async Task<IActionResult> ActivateAllOptions(int attributeId)
    {
        try
        {
            await _unitOfWork.ProductAttributeOptions.ActivateAllOptionsByAttributeIdAsync(attributeId);
            await _unitOfWork.SaveChangesAsync();

            // ثبت لاگ
            await _auditLogService.LogUpdateAsync("WebProductAttributeOption", attributeId, null, null, $"فعال‌سازی تمام گزینه‌های ویژگی {attributeId}");

            TempData["SuccessMessage"] = "تمام گزینه‌های غیرفعال با موفقیت فعال شدند";
            return Json(new { success = true, message = "تمام گزینه‌های غیرفعال با موفقیت فعال شدند" });
        }
        catch (Exception ex)
        {
            return Json(new { success = false, message = ex.Message });
        }
    }
}
