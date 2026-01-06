using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ResnaWebServices.DataLayer.Entities;
using ResnaWebServices.DataLayer.Interfaces;
using ResnaWebServices.DataLayer.ViewModels;
using System.Security.Claims;

namespace ResnaWebServices.Areas.CustomerArea.Controllers;

/// <summary>
/// کنترلر سرویس‌های در حال استفاده - پنل مشتری
/// </summary>
[Area("CustomerArea")]
[Authorize]
public class ServicesController : Controller
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public ServicesController(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    /// <summary>
    /// دریافت شناسه کاربر جاری
    /// </summary>
    private int GetCurrentUserId()
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        return int.Parse(userIdClaim ?? "0");
    }

    /// <summary>
    /// لیست سرویس‌های من
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> Index(string? status = null)
    {
        var userId = GetCurrentUserId();
        var services = await _unitOfWork.Services.GetByUserIdAsync(userId);

        // فیلتر بر اساس وضعیت
        if (!string.IsNullOrEmpty(status))
        {
            services = services.Where(s => s.Status?.Key == status);
        }

        var viewModels = services.Select(s => _mapper.Map<ServiceListViewModel>(s)).ToList();

        // آمار سریع
        var allServices = await _unitOfWork.Services.GetByUserIdAsync(userId);
        ViewBag.TotalCount = allServices.Count();
        ViewBag.ActiveCount = allServices.Count(s => s.Status?.Key == ServiceStatusKeys.Active);
        ViewBag.ExpiredCount = allServices.Count(s => s.Status?.Key == ServiceStatusKeys.Expired);
        ViewBag.PendingCount = allServices.Count(s => s.Status?.Key == ServiceStatusKeys.PendingProvider || s.Status?.Key == ServiceStatusKeys.Queued);

        // وضعیت‌ها برای فیلتر
        ViewBag.CurrentStatus = status;

        return View(viewModels);
    }

    /// <summary>
    /// جزئیات سرویس
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        var userId = GetCurrentUserId();
        var service = await _unitOfWork.Services.GetWithDetailsAsync(id);

        if (service == null || service.UserId != userId)
        {
            TempData["ErrorMessage"] = "سرویس یافت نشد";
            return RedirectToAction(nameof(Index));
        }

        var viewModel = _mapper.Map<ServiceDetailViewModel>(service);

        // دریافت اطلاعات دسترسی (بدون مقادیر رمزنگاری شده)
        var credentials = await _unitOfWork.ServiceCredentials.GetByServiceIdAsync(id);
        viewModel.Credentials = credentials.Select(c => new ServiceCredentialViewModel
        {
            Id = c.Id,
            ServiceId = c.ServiceId,
            CredentialType = c.CredentialType,
            CredentialTypeName = GetCredentialTypeName(c.CredentialType),
            CustomKey = c.CustomKey,
            Label = c.Label,
            IsOneTimeView = c.IsOneTimeView,
            IsViewed = c.IsViewed,
            ViewedDate = c.ViewedDate,
            DisplayOrder = c.DisplayOrder
            // Value نمایش داده نمی‌شود تا امنیت حفظ شود
        }).ToList();

        // آخرین لاگ‌ها
        var logs = await _unitOfWork.ServiceLogs.GetRecentByServiceIdAsync(id, 10);
        viewModel.RecentLogs = logs.Select(l => _mapper.Map<ServiceLogViewModel>(l)).ToList();

        return View(viewModel);
    }

    /// <summary>
    /// مشاهده اطلاعات دسترسی (رمزگشایی)
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ViewCredential(int id)
    {
        var userId = GetCurrentUserId();
        var credential = await _unitOfWork.ServiceCredentials.GetByIdAsync(id);
        
        if (credential == null)
            return Json(new { success = false, message = "اطلاعات یافت نشد" });

        // بررسی مالکیت
        var service = await _unitOfWork.Services.GetByIdAsync(credential.ServiceId);
        if (service == null || service.UserId != userId)
            return Json(new { success = false, message = "دسترسی غیرمجاز" });

        // بررسی یکبار مشاهده
        if (credential.IsOneTimeView && credential.IsViewed)
            return Json(new { success = false, message = "این اطلاعات قبلاً مشاهده شده و قابل نمایش مجدد نیست" });

        // رمزگشایی (TODO: پیاده‌سازی واقعی رمزگشایی)
        var decryptedValue = credential.EncryptedValue; // فعلاً بدون رمزگشایی

        // علامت‌گذاری به عنوان مشاهده شده
        await _unitOfWork.ServiceCredentials.MarkAsViewedAsync(id, userId);

        // ثبت لاگ
        var log = new WebServiceLog
        {
            ServiceId = credential.ServiceId,
            Action = ServiceLogAction.CredentialViewed,
            Message = $"اطلاعات دسترسی {GetCredentialTypeName(credential.CredentialType)} توسط مشتری مشاهده شد",
            UserId = userId,
            IpAddress = HttpContext.Connection.RemoteIpAddress?.ToString(),
            IsSuccess = true
        };
        await _unitOfWork.ServiceLogs.AddAsync(log);
        await _unitOfWork.SaveChangesAsync();

        return Json(new { success = true, value = decryptedValue });
    }

    /// <summary>
    /// درخواست تمدید سرویس
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> Renew(int id)
    {
        var userId = GetCurrentUserId();
        var service = await _unitOfWork.Services.GetWithDetailsAsync(id);

        if (service == null || service.UserId != userId)
        {
            TempData["ErrorMessage"] = "سرویس یافت نشد";
            return RedirectToAction(nameof(Index));
        }

        // هدایت به صفحه خرید محصول مشابه
        return RedirectToAction("Details", "Products", new { area = "CustomerArea", id = service.ProductItemId });
    }

    /// <summary>
    /// دریافت نام نوع اطلاعات دسترسی
    /// </summary>
    private static string GetCredentialTypeName(ServiceCredentialType type)
    {
        return type switch
        {
            ServiceCredentialType.Username => "نام کاربری",
            ServiceCredentialType.Password => "رمز عبور",
            ServiceCredentialType.RootPassword => "رمز Root",
            ServiceCredentialType.IpAddress => "آدرس IP",
            ServiceCredentialType.ControlPanelUrl => "آدرس کنترل پنل",
            ServiceCredentialType.SshPort => "پورت SSH",
            ServiceCredentialType.Nameserver => "Nameserver",
            ServiceCredentialType.FtpHost => "آدرس FTP",
            ServiceCredentialType.DatabaseHost => "آدرس دیتابیس",
            _ => "سایر"
        };
    }
}
