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
    /// لیست سرویس‌های من با فیلتر دسته‌بندی و جستجو
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> Index(int? categoryId = null, string? status = null, string? search = null)
    {
        var userId = GetCurrentUserId();
        var allServices = await _unitOfWork.Services.GetByUserIdAsync(userId);
        var servicesList = allServices.ToList();

        // ساخت ViewModel صفحه
        var viewModel = new MyServicesPageViewModel
        {
            SelectedCategoryId = categoryId,
            SelectedStatus = status,
            SearchTerm = search
        };

        // آمار کلی
        viewModel.TotalCount = servicesList.Count;
        viewModel.ActiveCount = servicesList.Count(s => s.Status?.Key == ServiceStatusKeys.Active);
        viewModel.ExpiredCount = servicesList.Count(s => s.Status?.Key == ServiceStatusKeys.Expired);
        viewModel.PendingCount = servicesList.Count(s => s.Status?.Key == ServiceStatusKeys.PendingProvider || s.Status?.Key == ServiceStatusKeys.Queued);
        viewModel.SuspendedCount = servicesList.Count(s => s.Status?.Key == ServiceStatusKeys.Suspended);

        // ساخت لیست دسته‌بندی‌ها از سرویس‌های موجود
        viewModel.Categories = BuildCategoryFilters(servicesList, categoryId);

        // اعمال فیلترها
        var filteredServices = servicesList.AsEnumerable();

        // فیلتر بر اساس دسته‌بندی
        if (categoryId.HasValue)
        {
            filteredServices = filteredServices.Where(s =>
                s.ProductItem?.WebProduct?.CategoryId == categoryId.Value);
        }

        // فیلتر بر اساس وضعیت
        if (!string.IsNullOrEmpty(status))
        {
            filteredServices = filteredServices.Where(s => s.Status?.Key == status);
        }

        // فیلتر بر اساس جستجو
        if (!string.IsNullOrEmpty(search))
        {
            var searchLower = search.ToLower();
            filteredServices = filteredServices.Where(s =>
                (s.ServiceNumber?.ToLower().Contains(searchLower) ?? false) ||
                (s.Domain?.ToLower().Contains(searchLower) ?? false) ||
                (s.IpAddress?.ToLower().Contains(searchLower) ?? false) ||
                (s.ProductItem?.Title?.ToLower().Contains(searchLower) ?? false));
        }

        // مپ کردن به ویومدل
        viewModel.Services = filteredServices.Select(s => _mapper.Map<ServiceListViewModel>(s)).ToList();

        return View(viewModel);
    }

    /// <summary>
    /// ساخت لیست فیلتر دسته‌بندی‌ها
    /// </summary>
    private List<ServiceCategoryFilterViewModel> BuildCategoryFilters(List<WebService> services, int? selectedCategoryId)
    {
        var categories = new List<ServiceCategoryFilterViewModel>();

        // آیتم "همه سرویس‌ها"
        categories.Add(new ServiceCategoryFilterViewModel
        {
            CategoryId = null,
            CategoryName = "همه سرویس‌ها",
            IconClass = "fa fa-th-large",
            ColorClass = "text-primary",
            ServiceCount = services.Count,
            IsSelected = !selectedCategoryId.HasValue
        });

        // گروه‌بندی بر اساس دسته‌بندی
        var categoryGroups = services
            .Where(s => s.ProductItem?.WebProduct?.Category != null)
            .GroupBy(s => new
            {
                Id = s.ProductItem!.WebProduct!.CategoryId,
                Name = s.ProductItem.WebProduct.Category!.Name,
                Slug = s.ProductItem.WebProduct.Category.Slug,
                IconClass = s.ProductItem.WebProduct.Category.IconClass,
                ColorClass = s.ProductItem.WebProduct.Category.ColorClass,
                DisplayOrder = s.ProductItem.WebProduct.Category.DisplayOrder
            })
            .OrderBy(g => g.Key.DisplayOrder)
            .ToList();

        foreach (var group in categoryGroups)
        {
            categories.Add(new ServiceCategoryFilterViewModel
            {
                CategoryId = group.Key.Id,
                CategoryName = group.Key.Name,
                CategorySlug = group.Key.Slug,
                IconClass = group.Key.IconClass ?? GetDefaultIconForCategory(group.Key.Slug),
                ColorClass = group.Key.ColorClass ?? "text-secondary",
                ServiceCount = group.Count(),
                IsSelected = selectedCategoryId == group.Key.Id
            });
        }

        return categories;
    }

    /// <summary>
    /// آیکون پیش‌فرض برای دسته‌بندی
    /// </summary>
    private static string GetDefaultIconForCategory(string? slug)
    {
        return slug?.ToLower() switch
        {
            "hosting" or "host" or "هاست" => "fa fa-server",
            "vps" or "server" or "سرور" => "fa fa-hdd",
            "domain" or "دامنه" => "fa fa-globe",
            "ssl" => "fa fa-shield-alt",
            "cdn" => "fa fa-network-wired",
            "email" or "ایمیل" => "fa fa-envelope",
            "backup" or "بکاپ" => "fa fa-database",
            _ => "fa fa-cube"
        };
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
