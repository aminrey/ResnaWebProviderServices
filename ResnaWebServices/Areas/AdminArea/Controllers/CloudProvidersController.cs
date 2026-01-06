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
/// کنترلر مدیریت CloudProvider ها - پنل ادمین
/// </summary>
[Area("AdminArea")]
[Authorize(Roles = "SuperAdmin,Admin")]
public class CloudProvidersController : Controller
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly AuditLogService _auditLogService;
    private readonly IMapper _mapper;

    public CloudProvidersController(
        IUnitOfWork unitOfWork,
        AuditLogService auditLogService,
        IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _auditLogService = auditLogService;
        _mapper = mapper;
    }

    #region لیست و جزئیات

    /// <summary>
    /// لیست CloudProvider ها
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> Index(int? typeId)
    {
        IEnumerable<WebCloudProvider> providers;

        if (typeId.HasValue)
        {
            providers = await _unitOfWork.CloudProviders.GetByTypeAsync(typeId.Value);
            var selectedType = await _unitOfWork.CloudProviderTypes.GetByIdAsync(typeId.Value);
            ViewBag.TypeName = selectedType?.Name;
        }
        else
        {
            providers = await _unitOfWork.CloudProviders.GetAllWithDetailsAsync();
        }

        var viewModels = providers.Select(p => new CloudProviderListViewModel
        {
            Id = p.Id,
            Name = p.Name,
            DisplayName = p.DisplayName,
            TypeName = p.Type?.Name,
            TypeKey = p.Type?.Key,
            TypeIcon = p.Type?.IconClass,
            TypeColor = p.Type?.ColorClass,
            Host = p.Host,
            Port = p.Port,
            MaxCapacity = p.MaxCapacity,
            UsedCapacity = p.UsedCapacity,
            AvailableCapacity = p.AvailableCapacity,
            UsagePercent = p.UsagePercent,
            Priority = p.Priority,
            IsActive = p.IsActive,
            IsHealthy = p.IsHealthy,
            AllowAutoAssign = p.AllowAutoAssign,
            IsDefault = p.IsDefault,
            LastHealthCheck = p.LastHealthCheck,
            ServicesCount = p.Services?.Count ?? 0,
            CreatedDate = p.CreatedDate
        }).ToList();

        // لیست انواع برای فیلتر
        var types = await _unitOfWork.CloudProviderTypes.GetAllActiveAsync();
        ViewBag.Types = new SelectList(types, "Id", "Name", typeId);

        return View(viewModels);
    }

    /// <summary>
    /// جزئیات CloudProvider
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        var provider = await _unitOfWork.CloudProviders.GetWithDetailsAsync(id);
        if (provider == null)
        {
            TempData["ErrorMessage"] = "CloudProvider یافت نشد";
            return RedirectToAction(nameof(Index));
        }

        var viewModel = new CloudProviderDetailViewModel
        {
            Id = provider.Id,
            Name = provider.Name,
            DisplayName = provider.DisplayName,
            Description = provider.Description,
            TypeName = provider.Type?.Name,
            TypeKey = provider.Type?.Key,
            TypeIcon = provider.Type?.IconClass,
            TypeColor = provider.Type?.ColorClass,
            Host = provider.Host,
            Port = provider.Port,
            UseSsl = provider.UseSsl,
            ApiBaseUrl = provider.ApiBaseUrl,
            MaxCapacity = provider.MaxCapacity,
            UsedCapacity = provider.UsedCapacity,
            ReservedCapacity = provider.ReservedCapacity,
            AvailableCapacity = provider.AvailableCapacity,
            UsagePercent = provider.UsagePercent,
            CapacityWarningThreshold = provider.CapacityWarningThreshold,
            Priority = provider.Priority,
            IsActive = provider.IsActive,
            IsHealthy = provider.IsHealthy,
            AllowAutoAssign = provider.AllowAutoAssign,
            IsDefault = provider.IsDefault,
            LastHealthCheck = provider.LastHealthCheck,
            LastError = provider.LastError,
            ConsecutiveFailures = provider.ConsecutiveFailures,
            Metadata = provider.Metadata,
            AdminNotes = provider.AdminNotes,
            HasCredential = provider.Credential != null,
            ServicesCount = provider.Services?.Count ?? 0,
            CreatedDate = provider.CreatedDate,
            Nodes = provider.Nodes?.Select(n => new CloudProviderNodeViewModel
            {
                Id = n.Id,
                CloudProviderId = n.CloudProviderId,
                Name = n.Name,
                DisplayName = n.DisplayName,
                Description = n.Description,
                ExternalNodeId = n.ExternalNodeId,
                TotalRamMB = n.TotalRamMB,
                UsedRamMB = n.UsedRamMB,
                TotalCpuCores = n.TotalCpuCores,
                UsedCpuCores = n.UsedCpuCores,
                TotalStorageGB = n.TotalStorageGB,
                UsedStorageGB = n.UsedStorageGB,
                MaxCapacity = n.MaxCapacity,
                UsedCapacity = n.UsedCapacity,
                Priority = n.Priority,
                IsActive = n.IsActive,
                AllowAutoAssign = n.AllowAutoAssign,
                IsOnline = n.IsOnline,
                LastSyncDate = n.LastSyncDate
            }).ToList() ?? new List<CloudProviderNodeViewModel>(),
            ProductMappings = provider.ProductMappings?.Select(m => new ProductItemCloudProviderViewModel
            {
                Id = m.Id,
                ProductItemId = m.ProductItemId,
                ProductItemTitle = m.ProductItem?.Title,
                CloudProviderId = m.CloudProviderId,
                PackageName = m.PackageName,
                PlanId = m.PlanId,
                TemplateId = m.TemplateId,
                TemplateName = m.TemplateName,
                RamMB = m.RamMB,
                CpuCores = m.CpuCores,
                DiskGB = m.DiskGB,
                BandwidthGB = m.BandwidthGB,
                Priority = m.Priority,
                IsActive = m.IsActive
            }).ToList() ?? new List<ProductItemCloudProviderViewModel>()
        };

        return View(viewModel);
    }

    #endregion

    #region ایجاد

    /// <summary>
    /// صفحه ایجاد CloudProvider
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> Create()
    {
        await LoadTypesAsync();
        return View(new CreateCloudProviderDto());
    }

    /// <summary>
    /// ایجاد CloudProvider
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateCloudProviderDto input)
    {
        if (!ModelState.IsValid)
        {
            await LoadTypesAsync();
            return View(input);
        }

        // بررسی یکتا بودن نام
        if (!await _unitOfWork.CloudProviders.IsNameUniqueAsync(input.Name))
        {
            ModelState.AddModelError("Name", "این نام قبلاً استفاده شده است");
            await LoadTypesAsync();
            return View(input);
        }

        // ایجاد Provider
        var provider = new WebCloudProvider
        {
            TypeId = input.TypeId,
            Name = input.Name,
            DisplayName = input.DisplayName,
            Description = input.Description,
            Host = input.Host,
            Port = input.Port,
            UseSsl = input.UseSsl,
            ApiBaseUrl = input.ApiBaseUrl,
            MaxCapacity = input.MaxCapacity,
            CapacityWarningThreshold = input.CapacityWarningThreshold,
            Priority = input.Priority,
            IsActive = input.IsActive,
            AllowAutoAssign = input.AllowAutoAssign,
            IsDefault = input.IsDefault,
            AdminNotes = input.AdminNotes
        };

        await _unitOfWork.CloudProviders.AddAsync(provider);
        await _unitOfWork.SaveChangesAsync();

        // ذخیره اطلاعات احراز هویت
        if (!string.IsNullOrEmpty(input.ApiUsername) || !string.IsNullOrEmpty(input.ApiToken))
        {
            var credential = new WebCloudProviderCredential
            {
                CloudProviderId = provider.Id,
                EncryptedUsername = input.ApiUsername, // TODO: رمزنگاری
                EncryptedApiToken = input.ApiToken,    // TODO: رمزنگاری
                EncryptedPassword = input.ApiPassword, // TODO: رمزنگاری
                LastChangedDate = DateTime.Now
            };
            await _unitOfWork.CloudProviderCredentials.AddAsync(credential);
            await _unitOfWork.SaveChangesAsync();
        }

        // اگر پیش‌فرض شد، بقیه را غیرپیش‌فرض کن
        if (input.IsDefault)
        {
            await SetAsDefaultAsync(provider.Id);
        }

        // ثبت لاگ
        await _auditLogService.LogCreateAsync("WebCloudProvider", provider.Id, input, $"ایجاد CloudProvider: {provider.DisplayName}");

        TempData["SuccessMessage"] = $"CloudProvider {provider.DisplayName} با موفقیت ایجاد شد";
        return RedirectToAction(nameof(Details), new { id = provider.Id });
    }

    #endregion

    #region ویرایش

    /// <summary>
    /// صفحه ویرایش CloudProvider
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var provider = await _unitOfWork.CloudProviders.GetWithDetailsAsync(id);
        if (provider == null)
        {
            TempData["ErrorMessage"] = "CloudProvider یافت نشد";
            return RedirectToAction(nameof(Index));
        }

        var dto = new UpdateCloudProviderDto
        {
            Id = provider.Id,
            TypeId = provider.TypeId,
            Name = provider.Name,
            DisplayName = provider.DisplayName,
            Description = provider.Description,
            Host = provider.Host,
            Port = provider.Port,
            UseSsl = provider.UseSsl,
            ApiBaseUrl = provider.ApiBaseUrl,
            MaxCapacity = provider.MaxCapacity,
            CapacityWarningThreshold = provider.CapacityWarningThreshold,
            Priority = provider.Priority,
            IsActive = provider.IsActive,
            AllowAutoAssign = provider.AllowAutoAssign,
            IsDefault = provider.IsDefault,
            AdminNotes = provider.AdminNotes
        };

        await LoadTypesAsync();
        ViewBag.HasCredential = provider.Credential != null;
        return View(dto);
    }

    /// <summary>
    /// ویرایش CloudProvider
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(UpdateCloudProviderDto input)
    {
        if (!ModelState.IsValid)
        {
            await LoadTypesAsync();
            return View(input);
        }

        var provider = await _unitOfWork.CloudProviders.GetByIdAsync(input.Id);
        if (provider == null)
        {
            TempData["ErrorMessage"] = "CloudProvider یافت نشد";
            return RedirectToAction(nameof(Index));
        }

        // بررسی یکتا بودن نام
        if (!await _unitOfWork.CloudProviders.IsNameUniqueAsync(input.Name, input.Id))
        {
            ModelState.AddModelError("Name", "این نام قبلاً استفاده شده است");
            await LoadTypesAsync();
            return View(input);
        }

        // به‌روزرسانی
        provider.TypeId = input.TypeId;
        provider.Name = input.Name;
        provider.DisplayName = input.DisplayName;
        provider.Description = input.Description;
        provider.Host = input.Host;
        provider.Port = input.Port;
        provider.UseSsl = input.UseSsl;
        provider.ApiBaseUrl = input.ApiBaseUrl;
        provider.MaxCapacity = input.MaxCapacity;
        provider.CapacityWarningThreshold = input.CapacityWarningThreshold;
        provider.Priority = input.Priority;
        provider.IsActive = input.IsActive;
        provider.AllowAutoAssign = input.AllowAutoAssign;
        provider.IsDefault = input.IsDefault;
        provider.AdminNotes = input.AdminNotes;
        provider.ModifiedDate = DateTime.Now;

        _unitOfWork.CloudProviders.Update(provider);
        await _unitOfWork.SaveChangesAsync();

        // به‌روزرسانی اطلاعات احراز هویت
        if (input.CredentialChanged)
        {
            var credential = await _unitOfWork.CloudProviderCredentials.GetByProviderIdAsync(input.Id);
            if (credential == null)
            {
                credential = new WebCloudProviderCredential
                {
                    CloudProviderId = input.Id
                };
                await _unitOfWork.CloudProviderCredentials.AddAsync(credential);
            }

            credential.EncryptedUsername = input.ApiUsername; // TODO: رمزنگاری
            credential.EncryptedApiToken = input.ApiToken;    // TODO: رمزنگاری
            credential.EncryptedPassword = input.ApiPassword; // TODO: رمزنگاری
            credential.LastChangedDate = DateTime.Now;
            credential.ModifiedDate = DateTime.Now;

            await _unitOfWork.SaveChangesAsync();
        }

        // اگر پیش‌فرض شد، بقیه را غیرپیش‌فرض کن
        if (input.IsDefault)
        {
            await SetAsDefaultAsync(provider.Id);
        }

        // ثبت لاگ
        await _auditLogService.LogUpdateAsync("WebCloudProvider", provider.Id, null, input, $"ویرایش CloudProvider: {provider.DisplayName}");

        TempData["SuccessMessage"] = $"CloudProvider {provider.DisplayName} با موفقیت ویرایش شد";
        return RedirectToAction(nameof(Details), new { id = provider.Id });
    }

    #endregion

    #region حذف

    /// <summary>
    /// صفحه حذف CloudProvider
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        var provider = await _unitOfWork.CloudProviders.GetWithDetailsAsync(id);
        if (provider == null)
        {
            TempData["ErrorMessage"] = "CloudProvider یافت نشد";
            return RedirectToAction(nameof(Index));
        }

        // بررسی سرویس‌های فعال
        if (provider.Services?.Any(s => s.Status?.Key == ServiceStatusKeys.Active) == true)
        {
            TempData["ErrorMessage"] = "این CloudProvider دارای سرویس‌های فعال است و قابل حذف نیست";
            return RedirectToAction(nameof(Details), new { id });
        }

        var viewModel = new CloudProviderDetailViewModel
        {
            Id = provider.Id,
            Name = provider.Name,
            DisplayName = provider.DisplayName,
            TypeName = provider.Type?.Name,
            ServicesCount = provider.Services?.Count ?? 0
        };

        return View(viewModel);
    }

    /// <summary>
    /// حذف CloudProvider
    /// </summary>
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var provider = await _unitOfWork.CloudProviders.GetWithDetailsAsync(id);
        if (provider == null)
        {
            TempData["ErrorMessage"] = "CloudProvider یافت نشد";
            return RedirectToAction(nameof(Index));
        }

        // بررسی سرویس‌های فعال
        if (provider.Services?.Any(s => s.Status?.Key == ServiceStatusKeys.Active) == true)
        {
            TempData["ErrorMessage"] = "این CloudProvider دارای سرویس‌های فعال است و قابل حذف نیست";
            return RedirectToAction(nameof(Details), new { id });
        }

        // Soft Delete
        provider.IsDeleted = true;
        provider.DeletedDate = DateTime.Now;
        _unitOfWork.CloudProviders.Update(provider);
        await _unitOfWork.SaveChangesAsync();

        // ثبت لاگ
        await _auditLogService.LogDeleteAsync("WebCloudProvider", id, $"حذف CloudProvider: {provider.DisplayName}");

        TempData["SuccessMessage"] = $"CloudProvider {provider.DisplayName} با موفقیت حذف شد";
        return RedirectToAction(nameof(Index));
    }

    #endregion

    #region عملیات

    /// <summary>
    /// تغییر وضعیت فعال/غیرفعال
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleActive(int id)
    {
        var provider = await _unitOfWork.CloudProviders.GetByIdAsync(id);
        if (provider == null)
        {
            return Json(new { success = false, message = "CloudProvider یافت نشد" });
        }

        provider.IsActive = !provider.IsActive;
        provider.ModifiedDate = DateTime.Now;
        _unitOfWork.CloudProviders.Update(provider);
        await _unitOfWork.SaveChangesAsync();

        return Json(new { success = true, isActive = provider.IsActive });
    }

    /// <summary>
    /// بررسی سلامت
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CheckHealth(int id)
    {
        var provider = await _unitOfWork.CloudProviders.GetWithDetailsAsync(id);
        if (provider == null)
        {
            return Json(new { success = false, message = "CloudProvider یافت نشد" });
        }

        // TODO: پیاده‌سازی بررسی سلامت واقعی با API
        // فعلاً فقط وضعیت را به‌روز می‌کنیم
        await _unitOfWork.CloudProviders.UpdateHealthStatusAsync(id, true, null);
        await _unitOfWork.SaveChangesAsync();

        return Json(new { success = true, isHealthy = true });
    }

    /// <summary>
    /// همگام‌سازی ظرفیت
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SyncCapacity(int id)
    {
        var provider = await _unitOfWork.CloudProviders.GetWithDetailsAsync(id);
        if (provider == null)
        {
            return Json(new { success = false, message = "CloudProvider یافت نشد" });
        }

        // محاسبه ظرفیت واقعی از سرویس‌های فعال
        var activeServicesCount = provider.Services?.Count(s => 
            s.Status?.Key == ServiceStatusKeys.Active || 
            s.Status?.Key == ServiceStatusKeys.Provisioning) ?? 0;

        provider.UsedCapacity = activeServicesCount;
        provider.ModifiedDate = DateTime.Now;
        _unitOfWork.CloudProviders.Update(provider);
        await _unitOfWork.SaveChangesAsync();

        return Json(new { 
            success = true, 
            usedCapacity = provider.UsedCapacity,
            availableCapacity = provider.AvailableCapacity 
        });
    }

    #endregion

    #region متدهای کمکی

    /// <summary>
    /// بارگذاری لیست انواع
    /// </summary>
    private async Task LoadTypesAsync()
    {
        var types = await _unitOfWork.CloudProviderTypes.GetAllActiveAsync();
        ViewBag.Types = new SelectList(types, "Id", "Name");
    }

    /// <summary>
    /// تنظیم به عنوان پیش‌فرض
    /// </summary>
    private async Task SetAsDefaultAsync(int providerId)
    {
        var allProviders = await _unitOfWork.CloudProviders.GetAllAsync();
        foreach (var p in allProviders.Where(x => x.Id != providerId && x.IsDefault))
        {
            p.IsDefault = false;
            p.ModifiedDate = DateTime.Now;
            _unitOfWork.CloudProviders.Update(p);
        }
        await _unitOfWork.SaveChangesAsync();
    }

    #endregion
}
