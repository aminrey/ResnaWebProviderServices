using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ResnaWebServices.CommonLayer.Enums;
using ResnaWebServices.DataLayer.Entities;
using ResnaWebServices.DataLayer.Interfaces;
using ResnaWebServices.DataLayer.Services;

namespace ResnaWebServices.Areas.AdminArea.Controllers;

/// <summary>
/// کنترلر مدیریت درگاه‌های پرداخت - پنل ادمین
/// </summary>
[Area("AdminArea")]
[Authorize(Policy = "AdminOnly")]
public class PaymentGatewaysController : Controller
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly DataLayer.Services.AuditLogService _auditLogService;

    public PaymentGatewaysController(
        IUnitOfWork unitOfWork,
        DataLayer.Services.AuditLogService auditLogService)
    {
        _unitOfWork = unitOfWork;
        _auditLogService = auditLogService;
    }

    /// <summary>
    /// لیست درگاه‌ها
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var gateways = await _unitOfWork.PaymentGateways.GetAllAsync();
        return View(gateways);
    }

    /// <summary>
    /// فرم ایجاد درگاه جدید
    /// </summary>
    [HttpGet]
    public IActionResult Create()
    {
        return View();
    }

    /// <summary>
    /// ذخیره درگاه جدید
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(WebPaymentGateway model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        try
        {
            // اگر پیش‌فرض است، بقیه را غیرپیش‌فرض کن
            if (model.IsDefault)
            {
                await _unitOfWork.PaymentGateways.ClearDefaultAsync();
            }

            await _unitOfWork.PaymentGateways.AddAsync(model);
            await _unitOfWork.SaveChangesAsync();

            await _auditLogService.LogAsync(
                LogType.Create,
                $"ایجاد درگاه پرداخت {model.Name}",
                "WebPaymentGateway",
                model.Id);

            TempData["SuccessMessage"] = "درگاه پرداخت با موفقیت ایجاد شد";
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            ModelState.AddModelError("", ex.Message);
            return View(model);
        }
    }

    /// <summary>
    /// فرم ویرایش درگاه
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var gateway = await _unitOfWork.PaymentGateways.GetByIdAsync(id);
        if (gateway == null)
        {
            TempData["ErrorMessage"] = "درگاه یافت نشد";
            return RedirectToAction(nameof(Index));
        }

        return View(gateway);
    }

    /// <summary>
    /// ذخیره ویرایش درگاه
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, WebPaymentGateway model)
    {
        if (id != model.Id)
        {
            return NotFound();
        }

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        try
        {
            var gateway = await _unitOfWork.PaymentGateways.GetByIdAsync(id);
            if (gateway == null)
            {
                return NotFound();
            }

            // اگر پیش‌فرض است، بقیه را غیرپیش‌فرض کن
            if (model.IsDefault && !gateway.IsDefault)
            {
                await _unitOfWork.PaymentGateways.ClearDefaultAsync();
            }

            gateway.Name = model.Name;
            gateway.DisplayName = model.DisplayName;
            gateway.Key = model.Key;
            gateway.MerchantId = model.MerchantId;
            gateway.ApiUrl = model.ApiUrl;
            gateway.CallbackUrl = model.CallbackUrl;
            gateway.Settings = model.Settings;
            gateway.LogoPath = model.LogoPath;
            gateway.Description = model.Description;
            gateway.IsActive = model.IsActive;
            gateway.IsDefault = model.IsDefault;
            gateway.IsTestMode = model.IsTestMode;
            gateway.MinAmount = model.MinAmount;
            gateway.MaxAmount = model.MaxAmount;
            gateway.DisplayOrder = model.DisplayOrder;
            gateway.ModifiedDate = DateTime.Now;

            _unitOfWork.PaymentGateways.Update(gateway);
            await _unitOfWork.SaveChangesAsync();

            await _auditLogService.LogAsync(
                LogType.Update,
                $"ویرایش درگاه پرداخت {gateway.Name}",
                "WebPaymentGateway",
                gateway.Id);

            TempData["SuccessMessage"] = "درگاه پرداخت با موفقیت ویرایش شد";
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            ModelState.AddModelError("", ex.Message);
            return View(model);
        }
    }

    /// <summary>
    /// فعال/غیرفعال کردن درگاه
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleActive(int id)
    {
        try
        {
            var gateway = await _unitOfWork.PaymentGateways.GetByIdAsync(id);
            if (gateway == null)
            {
                return Json(new { success = false, message = "درگاه یافت نشد" });
            }

            gateway.IsActive = !gateway.IsActive;
            gateway.ModifiedDate = DateTime.Now;
            _unitOfWork.PaymentGateways.Update(gateway);
            await _unitOfWork.SaveChangesAsync();

            return Json(new { success = true, isActive = gateway.IsActive });
        }
        catch (Exception ex)
        {
            return Json(new { success = false, message = ex.Message });
        }
    }

    /// <summary>
    /// تنظیم به عنوان پیش‌فرض
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SetDefault(int id)
    {
        try
        {
            await _unitOfWork.PaymentGateways.SetDefaultAsync(id);
            await _unitOfWork.SaveChangesAsync();

            return Json(new { success = true, message = "درگاه پیش‌فرض تنظیم شد" });
        }
        catch (Exception ex)
        {
            return Json(new { success = false, message = ex.Message });
        }
    }

    /// <summary>
    /// حذف درگاه
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            var gateway = await _unitOfWork.PaymentGateways.GetByIdAsync(id);
            if (gateway == null)
            {
                return Json(new { success = false, message = "درگاه یافت نشد" });
            }

            // بررسی استفاده از درگاه در پرداخت‌ها
            var hasPayments = await _unitOfWork.Payments.HasPaymentsByGatewayAsync(gateway.Id);
            if (hasPayments)
            {
                return Json(new { success = false, message = "این درگاه دارای پرداخت‌های ثبت شده است و قابل حذف نیست" });
            }

            gateway.IsDeleted = true;
            gateway.DeletedDate = DateTime.Now;
            _unitOfWork.PaymentGateways.Update(gateway);
            await _unitOfWork.SaveChangesAsync();

            await _auditLogService.LogAsync(
                LogType.Delete,
                $"حذف درگاه پرداخت {gateway.Name}",
                "WebPaymentGateway",
                gateway.Id);

            return Json(new { success = true, message = "درگاه حذف شد" });
        }
        catch (Exception ex)
        {
            return Json(new { success = false, message = ex.Message });
        }
    }
}
