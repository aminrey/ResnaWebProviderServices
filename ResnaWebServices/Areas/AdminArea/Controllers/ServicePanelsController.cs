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
/// کنترلر مدیریت پنل‌های سرویس - پنل ادمین
/// </summary>
[Area("AdminArea")]
[Authorize(Roles = "SuperAdmin,Admin")]
public class ServicePanelsController : Controller
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly AuditLogService _auditLogService;
    private readonly IMapper _mapper;

    public ServicePanelsController(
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
    /// لیست پنل‌های سرویس
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> Index(int? typeId)
    {
        IEnumerable<WebServicePanel> panels;

        if (typeId.HasValue)
        {
            panels = await _unitOfWork.ServicePanels.GetByTypeAsync(typeId.Value);
            var selectedType = await _unitOfWork.ServicePanelTypes.GetByIdAsync(typeId.Value);
            ViewBag.TypeName = selectedType?.Name;
        }
        else
        {
            panels = await _unitOfWork.ServicePanels.GetAllWithDetailsAsync();
        }

        var viewModels = panels.Select(p => new ServicePanelListViewModel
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
            CreatedDate = p.CreatedDate,
            EnableDirectLogin = p.EnableDirectLogin,
            CustomerPanelUrl = p.CustomerPanelUrl
        }).ToList();

        // لیست انواع برای فیلتر
        var types = await _unitOfWork.ServicePanelTypes.GetAllActiveAsync();
        ViewBag.Types = new SelectList(types, "Id", "Name", typeId);

        return View(viewModels);
    }

    /// <summary>
    /// جزئیات پنل سرویس
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        var panel = await _unitOfWork.ServicePanels.GetWithDetailsAsync(id);
        if (panel == null)
        {
            TempData["ErrorMessage"] = "پنل سرویس یافت نشد";
            return RedirectToAction(nameof(Index));
        }

        var viewModel = new ServicePanelDetailViewModel
        {
            Id = panel.Id,
            Name = panel.Name,
            DisplayName = panel.DisplayName,
            Description = panel.Description,
            TypeName = panel.Type?.Name,
            TypeKey = panel.Type?.Key,
            TypeIcon = panel.Type?.IconClass,
            TypeColor = panel.Type?.ColorClass,
            Host = panel.Host,
            Port = panel.Port,
            UseSsl = panel.UseSsl,
            ApiBaseUrl = panel.ApiBaseUrl,
            MaxCapacity = panel.MaxCapacity,
            UsedCapacity = panel.UsedCapacity,
            ReservedCapacity = panel.ReservedCapacity,
            AvailableCapacity = panel.AvailableCapacity,
            UsagePercent = panel.UsagePercent,
            CapacityWarningThreshold = panel.CapacityWarningThreshold,
            Priority = panel.Priority,
            IsActive = panel.IsActive,
            IsHealthy = panel.IsHealthy,
            AllowAutoAssign = panel.AllowAutoAssign,
            IsDefault = panel.IsDefault,
            LastHealthCheck = panel.LastHealthCheck,
            LastError = panel.LastError,
            ConsecutiveFailures = panel.ConsecutiveFailures,
            Metadata = panel.Metadata,
            AdminNotes = panel.AdminNotes,
            HasCredential = panel.Credential != null,
            ServicesCount = panel.Services?.Count ?? 0,
            CreatedDate = panel.CreatedDate,
            EnableDirectLogin = panel.EnableDirectLogin,
            CustomerPanelUrl = panel.CustomerPanelUrl,
            CustomerDirectLoginUrlTemplate = panel.CustomerDirectLoginUrlTemplate,
            Nodes = panel.Nodes?.Select(n => new ServicePanelNodeViewModel
            {
                Id = n.Id,
                ServicePanelId = n.ServicePanelId,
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
            }).ToList() ?? new List<ServicePanelNodeViewModel>(),
            ProductMappings = panel.ProductMappings?.Select(m => new ProductItemServicePanelViewModel
            {
                Id = m.Id,
                ProductItemId = m.ProductItemId,
                ProductItemTitle = m.ProductItem?.Title,
                ServicePanelId = m.ServicePanelId,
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
            }).ToList() ?? new List<ProductItemServicePanelViewModel>()
        };

        return View(viewModel);
    }

    #endregion

    #region ایجاد

    /// <summary>
    /// صفحه ایجاد پنل سرویس
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> Create()
    {
        await LoadTypesAsync();
        return View(new CreateServicePanelDto());
    }

    /// <summary>
    /// ایجاد پنل سرویس
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateServicePanelDto input)
    {
        if (!ModelState.IsValid)
        {
            await LoadTypesAsync();
            return View(input);
        }

        // بررسی یکتا بودن نام
        if (!await _unitOfWork.ServicePanels.IsNameUniqueAsync(input.Name))
        {
            ModelState.AddModelError("Name", "این نام قبلاً استفاده شده است");
            await LoadTypesAsync();
            return View(input);
        }

        // ایجاد Panel
        var panel = new WebServicePanel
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
            AdminNotes = input.AdminNotes,
            EnableDirectLogin = input.EnableDirectLogin,
            CustomerPanelUrl = input.CustomerPanelUrl,
            CustomerDirectLoginUrlTemplate = input.CustomerDirectLoginUrlTemplate
        };

        await _unitOfWork.ServicePanels.AddAsync(panel);
        await _unitOfWork.SaveChangesAsync();

        // ذخیره اطلاعات احراز هویت
        if (!string.IsNullOrEmpty(input.ApiUsername) || !string.IsNullOrEmpty(input.ApiToken))
        {
            var credential = new WebServicePanelCredential
            {
                ServicePanelId = panel.Id,
                EncryptedUsername = input.ApiUsername, // TODO: رمزنگاری
                EncryptedApiToken = input.ApiToken,    // TODO: رمزنگاری
                EncryptedPassword = input.ApiPassword, // TODO: رمزنگاری
                LastChangedDate = DateTime.Now
            };
            await _unitOfWork.ServicePanelCredentials.AddAsync(credential);
            await _unitOfWork.SaveChangesAsync();
        }

        // اگر پیش‌فرض شد، بقیه را غیرپیش‌فرض کن
        if (input.IsDefault)
        {
            await SetAsDefaultAsync(panel.Id);
        }

        // ثبت لاگ
        await _auditLogService.LogCreateAsync("WebServicePanel", panel.Id, input, $"ایجاد پنل سرویس: {panel.DisplayName}");

        TempData["SuccessMessage"] = $"پنل سرویس {panel.DisplayName} با موفقیت ایجاد شد";
        return RedirectToAction(nameof(Details), new { id = panel.Id });
    }

    #endregion

    #region ویرایش

    /// <summary>
    /// صفحه ویرایش پنل سرویس
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var panel = await _unitOfWork.ServicePanels.GetWithDetailsAsync(id);
        if (panel == null)
        {
            TempData["ErrorMessage"] = "پنل سرویس یافت نشد";
            return RedirectToAction(nameof(Index));
        }

        var dto = new UpdateServicePanelDto
        {
            Id = panel.Id,
            TypeId = panel.TypeId,
            Name = panel.Name,
            DisplayName = panel.DisplayName,
            Description = panel.Description,
            Host = panel.Host,
            Port = panel.Port,
            UseSsl = panel.UseSsl,
            ApiBaseUrl = panel.ApiBaseUrl,
            MaxCapacity = panel.MaxCapacity,
            CapacityWarningThreshold = panel.CapacityWarningThreshold,
            Priority = panel.Priority,
            IsActive = panel.IsActive,
            AllowAutoAssign = panel.AllowAutoAssign,
            IsDefault = panel.IsDefault,
            AdminNotes = panel.AdminNotes,
            EnableDirectLogin = panel.EnableDirectLogin,
            CustomerPanelUrl = panel.CustomerPanelUrl,
            CustomerDirectLoginUrlTemplate = panel.CustomerDirectLoginUrlTemplate
        };

        await LoadTypesAsync();
        ViewBag.HasCredential = panel.Credential != null;
        return View(dto);
    }

    /// <summary>
    /// ویرایش پنل سرویس
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(UpdateServicePanelDto input)
    {
        if (!ModelState.IsValid)
        {
            await LoadTypesAsync();
            return View(input);
        }

        var panel = await _unitOfWork.ServicePanels.GetByIdAsync(input.Id);
        if (panel == null)
        {
            TempData["ErrorMessage"] = "پنل سرویس یافت نشد";
            return RedirectToAction(nameof(Index));
        }

        // بررسی یکتا بودن نام
        if (!await _unitOfWork.ServicePanels.IsNameUniqueAsync(input.Name, input.Id))
        {
            ModelState.AddModelError("Name", "این نام قبلاً استفاده شده است");
            await LoadTypesAsync();
            return View(input);
        }

        // به‌روزرسانی
        panel.TypeId = input.TypeId;
        panel.Name = input.Name;
        panel.DisplayName = input.DisplayName;
        panel.Description = input.Description;
        panel.Host = input.Host;
        panel.Port = input.Port;
        panel.UseSsl = input.UseSsl;
        panel.ApiBaseUrl = input.ApiBaseUrl;
        panel.MaxCapacity = input.MaxCapacity;
        panel.CapacityWarningThreshold = input.CapacityWarningThreshold;
        panel.Priority = input.Priority;
        panel.IsActive = input.IsActive;
        panel.AllowAutoAssign = input.AllowAutoAssign;
        panel.IsDefault = input.IsDefault;
        panel.AdminNotes = input.AdminNotes;
        panel.EnableDirectLogin = input.EnableDirectLogin;
        panel.CustomerPanelUrl = input.CustomerPanelUrl;
        panel.CustomerDirectLoginUrlTemplate = input.CustomerDirectLoginUrlTemplate;
        panel.ModifiedDate = DateTime.Now;

        _unitOfWork.ServicePanels.Update(panel);
        await _unitOfWork.SaveChangesAsync();

        // به‌روزرسانی اطلاعات احراز هویت
        if (input.CredentialChanged)
        {
            var credential = await _unitOfWork.ServicePanelCredentials.GetByPanelIdAsync(input.Id);
            if (credential == null)
            {
                credential = new WebServicePanelCredential
                {
                    ServicePanelId = input.Id
                };
                await _unitOfWork.ServicePanelCredentials.AddAsync(credential);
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
            await SetAsDefaultAsync(panel.Id);
        }

        // ثبت لاگ
        await _auditLogService.LogUpdateAsync("WebServicePanel", panel.Id, null, input, $"ویرایش پنل سرویس: {panel.DisplayName}");

        TempData["SuccessMessage"] = $"پنل سرویس {panel.DisplayName} با موفقیت ویرایش شد";
        return RedirectToAction(nameof(Details), new { id = panel.Id });
    }

    #endregion

    #region حذف

    /// <summary>
    /// صفحه حذف پنل سرویس
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        var panel = await _unitOfWork.ServicePanels.GetWithDetailsAsync(id);
        if (panel == null)
        {
            TempData["ErrorMessage"] = "پنل سرویس یافت نشد";
            return RedirectToAction(nameof(Index));
        }

        // بررسی سرویس‌های فعال
        if (panel.Services?.Any(s => s.Status?.Key == ServiceStatusKeys.Active) == true)
        {
            TempData["ErrorMessage"] = "این پنل سرویس دارای سرویس‌های فعال است و قابل حذف نیست";
            return RedirectToAction(nameof(Details), new { id });
        }

        var viewModel = new ServicePanelDetailViewModel
        {
            Id = panel.Id,
            Name = panel.Name,
            DisplayName = panel.DisplayName,
            TypeName = panel.Type?.Name,
            ServicesCount = panel.Services?.Count ?? 0
        };

        return View(viewModel);
    }

    /// <summary>
    /// حذف پنل سرویس
    /// </summary>
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var panel = await _unitOfWork.ServicePanels.GetWithDetailsAsync(id);
        if (panel == null)
        {
            TempData["ErrorMessage"] = "پنل سرویس یافت نشد";
            return RedirectToAction(nameof(Index));
        }

        // بررسی سرویس‌های فعال
        if (panel.Services?.Any(s => s.Status?.Key == ServiceStatusKeys.Active) == true)
        {
            TempData["ErrorMessage"] = "این پنل سرویس دارای سرویس‌های فعال است و قابل حذف نیست";
            return RedirectToAction(nameof(Details), new { id });
        }

        // Soft Delete
        panel.IsDeleted = true;
        panel.DeletedDate = DateTime.Now;
        _unitOfWork.ServicePanels.Update(panel);
        await _unitOfWork.SaveChangesAsync();

        // ثبت لاگ
        await _auditLogService.LogDeleteAsync("WebServicePanel", id, $"حذف پنل سرویس: {panel.DisplayName}");

        TempData["SuccessMessage"] = $"پنل سرویس {panel.DisplayName} با موفقیت حذف شد";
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
        var panel = await _unitOfWork.ServicePanels.GetByIdAsync(id);
        if (panel == null)
        {
            return Json(new { success = false, message = "پنل سرویس یافت نشد" });
        }

        panel.IsActive = !panel.IsActive;
        panel.ModifiedDate = DateTime.Now;
        _unitOfWork.ServicePanels.Update(panel);
        await _unitOfWork.SaveChangesAsync();

        return Json(new { success = true, isActive = panel.IsActive });
    }

    /// <summary>
    /// بررسی سلامت
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CheckHealth(int id)
    {
        var panel = await _unitOfWork.ServicePanels.GetWithDetailsAsync(id);
        if (panel == null)
        {
            return Json(new { success = false, message = "پنل سرویس یافت نشد" });
        }

        // TODO: پیاده‌سازی بررسی سلامت واقعی با API
        // فعلاً فقط وضعیت را به‌روز می‌کنیم
        await _unitOfWork.ServicePanels.UpdateHealthStatusAsync(id, true, null);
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
        var panel = await _unitOfWork.ServicePanels.GetWithDetailsAsync(id);
        if (panel == null)
        {
            return Json(new { success = false, message = "پنل سرویس یافت نشد" });
        }

        // محاسبه ظرفیت واقعی از سرویس‌های فعال
        var activeServicesCount = panel.Services?.Count(s => 
            s.Status?.Key == ServiceStatusKeys.Active || 
            s.Status?.Key == ServiceStatusKeys.Provisioning) ?? 0;

        panel.UsedCapacity = activeServicesCount;
        panel.ModifiedDate = DateTime.Now;
        _unitOfWork.ServicePanels.Update(panel);
        await _unitOfWork.SaveChangesAsync();

        return Json(new { 
            success = true, 
            usedCapacity = panel.UsedCapacity,
            availableCapacity = panel.AvailableCapacity 
        });
    }

    #endregion

    #region متدهای کمکی

    /// <summary>
    /// بارگذاری لیست انواع
    /// </summary>
    private async Task LoadTypesAsync()
    {
        var types = await _unitOfWork.ServicePanelTypes.GetAllActiveAsync();
        ViewBag.Types = new SelectList(types, "Id", "Name");
    }

    /// <summary>
    /// تنظیم به عنوان پیش‌فرض
    /// </summary>
    private async Task SetAsDefaultAsync(int panelId)
    {
        var allPanels = await _unitOfWork.ServicePanels.GetAllAsync();
        foreach (var p in allPanels.Where(x => x.Id != panelId && x.IsDefault))
        {
            p.IsDefault = false;
            p.ModifiedDate = DateTime.Now;
            _unitOfWork.ServicePanels.Update(p);
        }
        await _unitOfWork.SaveChangesAsync();
    }

    #endregion
}
