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
/// کنترلر مدیریت سرویس‌ها - پنل ادمین
/// </summary>
[Area("AdminArea")]
[Authorize(Roles = "SuperAdmin,Admin")]
public class ServicesController : Controller
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly AuditLogService _auditLogService;
    private readonly IMapper _mapper;

    public ServicesController(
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
    /// لیست سرویس‌ها
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> Index(ServiceFilterViewModel filter)
    {
        var services = await _unitOfWork.Services.GetAllWithDetailsAsync();

        // اعمال فیلترها
        if (filter.StatusId.HasValue)
            services = services.Where(s => s.StatusId == filter.StatusId.Value);

        if (filter.CloudProviderId.HasValue)
            services = services.Where(s => s.CloudProviderId == filter.CloudProviderId.Value);

        if (filter.ProductItemId.HasValue)
            services = services.Where(s => s.ProductItemId == filter.ProductItemId.Value);

        if (filter.UserId.HasValue)
            services = services.Where(s => s.UserId == filter.UserId.Value);

        if (!string.IsNullOrEmpty(filter.SearchTerm))
        {
            var term = filter.SearchTerm.ToLower();
            services = services.Where(s =>
                s.ServiceNumber.ToLower().Contains(term) ||
                (s.Domain != null && s.Domain.ToLower().Contains(term)) ||
                (s.IpAddress != null && s.IpAddress.Contains(term)) ||
                s.User.Email.ToLower().Contains(term));
        }

        if (filter.ExpiringOnly == true)
        {
            var expiryDate = DateTime.Now.AddDays(7);
            services = services.Where(s => s.ExpiryDate.HasValue && s.ExpiryDate.Value <= expiryDate && s.ExpiryDate.Value > DateTime.Now);
        }

        var viewModels = services.Select(s => _mapper.Map<ServiceListViewModel>(s)).ToList();

        // آمار سریع
        ViewBag.TotalCount = viewModels.Count;
        ViewBag.ActiveCount = viewModels.Count(s => s.StatusKey == ServiceStatusKeys.Active);
        ViewBag.PendingCount = viewModels.Count(s => s.StatusKey == ServiceStatusKeys.PendingProvider || s.StatusKey == ServiceStatusKeys.Queued);
        ViewBag.ExpiredCount = viewModels.Count(s => s.StatusKey == ServiceStatusKeys.Expired);

        // لیست‌های فیلتر
        await LoadFilterListsAsync(filter);

        return View(viewModels);
    }

    /// <summary>
    /// داشبورد سرویس‌ها
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> Dashboard()
    {
        var counts = await _unitOfWork.Services.GetCountsByStatusAsync();
        var expiringServices = await _unitOfWork.Services.GetExpiringServicesAsync(7);
        var pendingServices = await _unitOfWork.Services.GetPendingProviderAsync();
        var recentJobs = await _unitOfWork.ProvisioningJobs.GetQueuedJobsAsync();
        var providers = await _unitOfWork.CloudProviders.GetAllActiveAsync();

        var viewModel = new ServiceDashboardViewModel
        {
            TotalServices = counts.Values.Sum(),
            ActiveServices = counts.GetValueOrDefault(ServiceStatusKeys.Active, 0),
            SuspendedServices = counts.GetValueOrDefault(ServiceStatusKeys.Suspended, 0),
            ExpiredServices = counts.GetValueOrDefault(ServiceStatusKeys.Expired, 0),
            PendingProviderServices = counts.GetValueOrDefault(ServiceStatusKeys.PendingProvider, 0),
            FailedServices = counts.GetValueOrDefault(ServiceStatusKeys.Failed, 0),
            QueuedServices = counts.GetValueOrDefault(ServiceStatusKeys.Queued, 0),
            ExpiringIn7Days = expiringServices.Count(),
            NeedsAttention = pendingServices.Select(s => _mapper.Map<ServiceListViewModel>(s)).ToList(),
            RecentJobs = recentJobs.Select(j => _mapper.Map<ProvisioningJobViewModel>(j)).ToList(),
            ProviderCapacities = providers.Select(p => new CloudProviderCapacityViewModel
            {
                Id = p.Id,
                Name = p.DisplayName,
                TypeName = p.Type?.Name,
                MaxCapacity = p.MaxCapacity,
                UsedCapacity = p.UsedCapacity,
                AvailableCapacity = p.AvailableCapacity,
                UsagePercent = p.UsagePercent,
                IsHealthy = p.IsHealthy,
                StatusColor = p.UsagePercent < 70 ? "bg-success" : (p.UsagePercent < 90 ? "bg-warning" : "bg-danger")
            }).ToList()
        };

        return View(viewModel);
    }

    /// <summary>
    /// جزئیات سرویس
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        var service = await _unitOfWork.Services.GetWithDetailsAsync(id);
        if (service == null)
        {
            TempData["ErrorMessage"] = "سرویس یافت نشد";
            return RedirectToAction(nameof(Index));
        }

        var viewModel = _mapper.Map<ServiceDetailViewModel>(service);

        // اطلاعات دسترسی (بدون مقدار - فقط لیست)
        viewModel.Credentials = service.Credentials?
            .Select(c => new ServiceCredentialViewModel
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
            }).ToList() ?? new List<ServiceCredentialViewModel>();

        // لاگ‌های اخیر
        var logs = await _unitOfWork.ServiceLogs.GetRecentByServiceIdAsync(id, 20);
        viewModel.RecentLogs = logs.Select(l => _mapper.Map<ServiceLogViewModel>(l)).ToList();

        // Job های اخیر
        var jobs = await _unitOfWork.ProvisioningJobs.GetRecentByServiceIdAsync(id, 5);
        viewModel.RecentJobs = jobs.Select(j => _mapper.Map<ProvisioningJobViewModel>(j)).ToList();

        return View(viewModel);
    }

    #endregion

    #region انتخاب Provider

    /// <summary>
    /// صفحه انتخاب Provider برای سرویس
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> SelectProvider(int id)
    {
        var service = await _unitOfWork.Services.GetWithDetailsAsync(id);
        if (service == null)
        {
            TempData["ErrorMessage"] = "سرویس یافت نشد";
            return RedirectToAction(nameof(Index));
        }

        if (service.Status?.Key != ServiceStatusKeys.PendingProvider && service.Status?.Key != ServiceStatusKeys.NoCapacity)
        {
            TempData["ErrorMessage"] = "این سرویس در وضعیت انتخاب Provider نیست";
            return RedirectToAction(nameof(Details), new { id });
        }

        // Provider های مجاز برای این محصول
        var providers = await _unitOfWork.CloudProviders.GetForProductItemAsync(service.ProductItemId);

        ViewBag.ServiceNumber = service.ServiceNumber;
        ViewBag.ProductName = service.ProductItem?.Title;
        ViewBag.Providers = providers.Select(p => new CloudProviderSelectViewModel
        {
            Id = p.Id,
            Name = p.Name,
            DisplayName = p.DisplayName,
            TypeName = p.Type?.Name,
            AvailableCapacity = p.AvailableCapacity,
            HasCapacity = p.HasCapacity,
            IsHealthy = p.IsHealthy
        }).ToList();

        var dto = new SelectProviderForServiceDto
        {
            ServiceId = id,
            StartProvisionNow = true
        };

        return View(dto);
    }

    /// <summary>
    /// ثبت انتخاب Provider
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SelectProvider(SelectProviderForServiceDto input)
    {
        if (!ModelState.IsValid)
        {
            return RedirectToAction(nameof(SelectProvider), new { id = input.ServiceId });
        }

        var service = await _unitOfWork.Services.GetByIdAsync(input.ServiceId);
        if (service == null)
        {
            TempData["ErrorMessage"] = "سرویس یافت نشد";
            return RedirectToAction(nameof(Index));
        }

        var provider = await _unitOfWork.CloudProviders.GetByIdAsync(input.CloudProviderId);
        if (provider == null || !provider.HasCapacity)
        {
            TempData["ErrorMessage"] = "Provider انتخابی معتبر نیست یا ظرفیت ندارد";
            return RedirectToAction(nameof(SelectProvider), new { id = input.ServiceId });
        }

        // رزرو ظرفیت
        var reserved = await _unitOfWork.CloudProviders.ReserveCapacityAsync(input.CloudProviderId);
        if (!reserved)
        {
            TempData["ErrorMessage"] = "رزرو ظرفیت ناموفق بود";
            return RedirectToAction(nameof(SelectProvider), new { id = input.ServiceId });
        }

        // به‌روزرسانی سرویس
        service.CloudProviderId = input.CloudProviderId;
        service.CloudProviderNodeId = input.CloudProviderNodeId;
        service.ModifiedDate = DateTime.Now;

        // تغییر وضعیت
        var queuedStatus = await _unitOfWork.ServiceStatuses.GetByKeyAsync(ServiceStatusKeys.Queued);
        if (queuedStatus != null)
            service.StatusId = queuedStatus.Id;

        _unitOfWork.Services.Update(service);

        // ثبت لاگ
        var log = new WebServiceLog
        {
            ServiceId = service.Id,
            Action = ServiceLogAction.ProviderSelected,
            Message = $"سرور {provider.DisplayName} انتخاب شد",
            UserId = GetCurrentUserId(),
            IpAddress = HttpContext.Connection.RemoteIpAddress?.ToString()
        };
        await _unitOfWork.ServiceLogs.AddAsync(log);

        // ایجاد Job برای Provision
        if (input.StartProvisionNow)
        {
            var job = new WebProvisioningJob
            {
                ServiceId = service.Id,
                JobType = ProvisioningJobType.Provision,
                Status = ProvisioningJobStatus.Queued,
                Priority = 5,
                CreatedByUserId = GetCurrentUserId()
            };
            await _unitOfWork.ProvisioningJobs.AddAsync(job);

            // تغییر وضعیت به Provisioning
            var provisioningStatus = await _unitOfWork.ServiceStatuses.GetByKeyAsync(ServiceStatusKeys.Provisioning);
            if (provisioningStatus != null)
                service.StatusId = provisioningStatus.Id;
        }

        await _unitOfWork.SaveChangesAsync();

        // ثبت لاگ فعالیت
        await _auditLogService.LogUpdateAsync("WebService", service.Id, null, input, $"انتخاب Provider برای سرویس: {service.ServiceNumber}");

        TempData["SuccessMessage"] = "سرور با موفقیت انتخاب شد";
        return RedirectToAction(nameof(Details), new { id = service.Id });
    }

    #endregion

    #region تغییر وضعیت

    /// <summary>
    /// مودال تعلیق سرویس
    /// </summary>
    [HttpGet]
    public IActionResult SuspendModal(int id)
    {
        return PartialView("_SuspendModal", id);
    }

    /// <summary>
    /// تعلیق سرویس
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Suspend(int id, string? reason)
    {
        var service = await _unitOfWork.Services.GetByIdAsync(id);
        if (service == null)
            return Json(new { success = false, message = "سرویس یافت نشد" });

        var suspendedStatus = await _unitOfWork.ServiceStatuses.GetByKeyAsync(ServiceStatusKeys.Suspended);
        if (suspendedStatus == null)
            return Json(new { success = false, message = "وضعیت تعلیق یافت نشد" });

        service.StatusId = suspendedStatus.Id;
        service.SuspendedDate = DateTime.Now;
        service.ModifiedDate = DateTime.Now;
        _unitOfWork.Services.Update(service);

        // ثبت لاگ
        var log = new WebServiceLog
        {
            ServiceId = service.Id,
            Action = ServiceLogAction.Suspended,
            Message = $"سرویس تعلیق شد. دلیل: {reason ?? "نامشخص"}",
            UserId = GetCurrentUserId(),
            IpAddress = HttpContext.Connection.RemoteIpAddress?.ToString()
        };
        await _unitOfWork.ServiceLogs.AddAsync(log);

        // ایجاد Job برای Suspend در پنل خارجی
        var job = new WebProvisioningJob
        {
            ServiceId = service.Id,
            JobType = ProvisioningJobType.Suspend,
            Status = ProvisioningJobStatus.Queued,
            Priority = 3,
            InputData = reason,
            CreatedByUserId = GetCurrentUserId()
        };
        await _unitOfWork.ProvisioningJobs.AddAsync(job);

        await _unitOfWork.SaveChangesAsync();

        return Json(new { success = true, message = "سرویس تعلیق شد" });
    }

    /// <summary>
    /// مودال رفع تعلیق سرویس
    /// </summary>
    [HttpGet]
    public IActionResult UnsuspendModal(int id)
    {
        return PartialView("_UnsuspendModal", id);
    }

    /// <summary>
    /// رفع تعلیق سرویس
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Unsuspend(int id, string? reason)
    {
        var service = await _unitOfWork.Services.GetByIdAsync(id);
        if (service == null)
            return Json(new { success = false, message = "سرویس یافت نشد" });

        var activeStatus = await _unitOfWork.ServiceStatuses.GetByKeyAsync(ServiceStatusKeys.Active);
        if (activeStatus == null)
            return Json(new { success = false, message = "وضعیت فعال یافت نشد" });

        service.StatusId = activeStatus.Id;
        service.SuspendedDate = null;
        service.ModifiedDate = DateTime.Now;
        _unitOfWork.Services.Update(service);

        // ثبت لاگ
        var log = new WebServiceLog
        {
            ServiceId = service.Id,
            Action = ServiceLogAction.Unsuspended,
            Message = string.IsNullOrEmpty(reason) ? "تعلیق سرویس برداشته شد" : $"تعلیق سرویس برداشته شد. یادداشت: {reason}",
            UserId = GetCurrentUserId(),
            IpAddress = HttpContext.Connection.RemoteIpAddress?.ToString()
        };
        await _unitOfWork.ServiceLogs.AddAsync(log);

        // ایجاد Job
        var job = new WebProvisioningJob
        {
            ServiceId = service.Id,
            JobType = ProvisioningJobType.Unsuspend,
            Status = ProvisioningJobStatus.Queued,
            Priority = 3,
            CreatedByUserId = GetCurrentUserId()
        };
        await _unitOfWork.ProvisioningJobs.AddAsync(job);

        await _unitOfWork.SaveChangesAsync();

        return Json(new { success = true, message = "تعلیق سرویس برداشته شد" });
    }

    /// <summary>
    /// مودال حذف سرویس
    /// </summary>
    [HttpGet]
    public IActionResult TerminateModal(int id)
    {
        return PartialView("_TerminateModal", id);
    }

    /// <summary>
    /// حذف سرویس
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Terminate(int id, string? reason)
    {
        var service = await _unitOfWork.Services.GetByIdAsync(id);
        if (service == null)
            return Json(new { success = false, message = "سرویس یافت نشد" });

        var terminatedStatus = await _unitOfWork.ServiceStatuses.GetByKeyAsync(ServiceStatusKeys.Terminated);
        if (terminatedStatus == null)
            return Json(new { success = false, message = "وضعیت حذف یافت نشد" });

        service.StatusId = terminatedStatus.Id;
        service.TerminatedDate = DateTime.Now;
        service.ModifiedDate = DateTime.Now;
        _unitOfWork.Services.Update(service);

        // آزاد کردن ظرفیت
        if (service.CloudProviderId.HasValue)
        {
            await _unitOfWork.CloudProviders.ReleaseUsedCapacityAsync(service.CloudProviderId.Value);
        }

        // ثبت لاگ
        var log = new WebServiceLog
        {
            ServiceId = service.Id,
            Action = ServiceLogAction.Terminated,
            Message = $"سرویس حذف شد. دلیل: {reason ?? "نامشخص"}",
            UserId = GetCurrentUserId(),
            IpAddress = HttpContext.Connection.RemoteIpAddress?.ToString()
        };
        await _unitOfWork.ServiceLogs.AddAsync(log);

        // ایجاد Job
        var job = new WebProvisioningJob
        {
            ServiceId = service.Id,
            JobType = ProvisioningJobType.Terminate,
            Status = ProvisioningJobStatus.Queued,
            Priority = 5,
            InputData = reason,
            CreatedByUserId = GetCurrentUserId()
        };
        await _unitOfWork.ProvisioningJobs.AddAsync(job);

        await _unitOfWork.SaveChangesAsync();

        return Json(new { success = true, message = "سرویس حذف شد" });
    }

    /// <summary>
    /// مودال تمدید سرویس
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> RenewModal(int id)
    {
        var service = await _unitOfWork.Services.GetByIdAsync(id);
        if (service == null)
            return Content("سرویس یافت نشد");

        var viewModel = new RenewServiceViewModel
        {
            ServiceId = service.Id,
            ServiceNumber = service.ServiceNumber,
            ServiceName = service.ProductItem?.Title ?? service.Domain,
            CurrentExpiryDate = service.ExpiryDate,
            DurationMonths = 12
        };

        return PartialView("_RenewModal", viewModel);
    }

    /// <summary>
    /// تمدید سرویس
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Renew(int id, int durationMonths, string? notes)
    {
        if (durationMonths <= 0)
            return Json(new { success = false, message = "مدت تمدید نامعتبر است" });

        var service = await _unitOfWork.Services.GetByIdAsync(id);
        if (service == null)
            return Json(new { success = false, message = "سرویس یافت نشد" });

        // محاسبه تاریخ انقضا جدید
        var baseDate = service.ExpiryDate ?? DateTime.Now;
        if (baseDate < DateTime.Now)
            baseDate = DateTime.Now;

        var oldExpiryDate = service.ExpiryDate;
        service.ExpiryDate = baseDate.AddMonths(durationMonths);
        service.DurationMonths += durationMonths;
        service.ModifiedDate = DateTime.Now;

        // اگر سرویس منقضی شده بود، فعال کن
        if (service.Status?.Key == ServiceStatusKeys.Expired)
        {
            var activeStatus = await _unitOfWork.ServiceStatuses.GetByKeyAsync(ServiceStatusKeys.Active);
            if (activeStatus != null)
                service.StatusId = activeStatus.Id;
        }

        _unitOfWork.Services.Update(service);

        // ثبت لاگ
        var log = new WebServiceLog
        {
            ServiceId = service.Id,
            Action = ServiceLogAction.Renewed,
            Message = $"سرویس به مدت {durationMonths} ماه تمدید شد. انقضا جدید: {service.ExpiryDate:yyyy/MM/dd}",
            Details = notes,
            UserId = GetCurrentUserId(),
            IpAddress = HttpContext.Connection.RemoteIpAddress?.ToString(),
            IsSuccess = true
        };
        await _unitOfWork.ServiceLogs.AddAsync(log);

        await _unitOfWork.SaveChangesAsync();

        await _auditLogService.LogUpdateAsync("WebService", service.Id,
            new { ExpiryDate = oldExpiryDate },
            new { ExpiryDate = service.ExpiryDate },
            $"تمدید سرویس: {service.ServiceNumber} به مدت {durationMonths} ماه");

        return Json(new { success = true, message = $"سرویس با موفقیت تمدید شد. تاریخ انقضا جدید: {service.ExpiryDate:yyyy/MM/dd}" });
    }

    #endregion

    #region ویرایش

    /// <summary>
    /// صفحه ویرایش سرویس
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var service = await _unitOfWork.Services.GetWithDetailsAsync(id);
        if (service == null)
        {
            TempData["ErrorMessage"] = "سرویس یافت نشد";
            return RedirectToAction(nameof(Index));
        }

        var dto = new UpdateServiceDto
        {
            Id = service.Id,
            CloudProviderId = service.CloudProviderId,
            CloudProviderNodeId = service.CloudProviderNodeId,
            ExternalServiceId = service.ExternalServiceId,
            ExternalUsername = service.ExternalUsername,
            Domain = service.Domain,
            IpAddress = service.IpAddress,
            StartDate = service.StartDate,
            ExpiryDate = service.ExpiryDate,
            AdminNotes = service.AdminNotes
        };

        await LoadProviderListAsync(service.ProductItemId);
        ViewBag.ServiceNumber = service.ServiceNumber;

        return View(dto);
    }

    /// <summary>
    /// ثبت ویرایش سرویس
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(UpdateServiceDto input)
    {
        if (!ModelState.IsValid)
        {
            return View(input);
        }

        var service = await _unitOfWork.Services.GetByIdAsync(input.Id);
        if (service == null)
        {
            TempData["ErrorMessage"] = "سرویس یافت نشد";
            return RedirectToAction(nameof(Index));
        }

        // به‌روزرسانی
        service.CloudProviderId = input.CloudProviderId;
        service.CloudProviderNodeId = input.CloudProviderNodeId;
        service.ExternalServiceId = input.ExternalServiceId;
        service.ExternalUsername = input.ExternalUsername;
        service.Domain = input.Domain;
        service.IpAddress = input.IpAddress;
        service.StartDate = input.StartDate;
        service.ExpiryDate = input.ExpiryDate;
        service.AdminNotes = input.AdminNotes;
        service.ModifiedDate = DateTime.Now;

        _unitOfWork.Services.Update(service);

        // ثبت لاگ
        var log = new WebServiceLog
        {
            ServiceId = service.Id,
            Action = ServiceLogAction.Updated,
            Message = "اطلاعات سرویس ویرایش شد",
            UserId = GetCurrentUserId(),
            IpAddress = HttpContext.Connection.RemoteIpAddress?.ToString()
        };
        await _unitOfWork.ServiceLogs.AddAsync(log);

        await _unitOfWork.SaveChangesAsync();

        await _auditLogService.LogUpdateAsync("WebService", service.Id, null, input, $"ویرایش سرویس: {service.ServiceNumber}");

        TempData["SuccessMessage"] = "سرویس با موفقیت ویرایش شد";
        return RedirectToAction(nameof(Details), new { id = service.Id });
    }

    #endregion

    #region اطلاعات دسترسی

    /// <summary>
    /// مشاهده اطلاعات دسترسی (رمزگشایی)
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ViewCredential(int id)
    {
        var credential = await _unitOfWork.ServiceCredentials.GetByIdAsync(id);
        if (credential == null)
            return Json(new { success = false, message = "اطلاعات یافت نشد" });

        // بررسی یکبار مشاهده
        if (credential.IsOneTimeView && credential.IsViewed)
            return Json(new { success = false, message = "این اطلاعات قبلاً مشاهده شده و قابل نمایش مجدد نیست" });

        // رمزگشایی (TODO: پیاده‌سازی واقعی رمزگشایی)
        var decryptedValue = credential.EncryptedValue; // فعلاً بدون رمزگشایی

        // علامت‌گذاری به عنوان مشاهده شده
        await _unitOfWork.ServiceCredentials.MarkAsViewedAsync(id, GetCurrentUserId() ?? 0);

        // ثبت لاگ
        var log = new WebServiceLog
        {
            ServiceId = credential.ServiceId,
            Action = ServiceLogAction.CredentialViewed,
            Message = $"اطلاعات دسترسی {credential.CredentialType} مشاهده شد",
            UserId = GetCurrentUserId(),
            IpAddress = HttpContext.Connection.RemoteIpAddress?.ToString()
        };
        await _unitOfWork.ServiceLogs.AddAsync(log);

        await _unitOfWork.SaveChangesAsync();

        return Json(new { success = true, value = decryptedValue });
    }

    /// <summary>
    /// افزودن اطلاعات دسترسی
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddCredential(CreateServiceCredentialDto input)
    {
        if (!ModelState.IsValid)
            return Json(new { success = false, message = "اطلاعات نامعتبر" });

        // رمزنگاری (TODO: پیاده‌سازی واقعی رمزنگاری)
        var encryptedValue = input.Value; // فعلاً بدون رمزنگاری

        var credential = new WebServiceCredential
        {
            ServiceId = input.ServiceId,
            CredentialType = input.CredentialType,
            CustomKey = input.CustomKey,
            Label = input.Label,
            EncryptedValue = encryptedValue,
            IsOneTimeView = input.IsOneTimeView,
            DisplayOrder = input.DisplayOrder
        };

        await _unitOfWork.ServiceCredentials.AddAsync(credential);
        await _unitOfWork.SaveChangesAsync();

        return Json(new { success = true, message = "اطلاعات دسترسی اضافه شد" });
    }

    #endregion

    #region لاگ‌ها

    /// <summary>
    /// لیست لاگ‌های سرویس
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> Logs(int id)
    {
        var service = await _unitOfWork.Services.GetByIdAsync(id);
        if (service == null)
        {
            TempData["ErrorMessage"] = "سرویس یافت نشد";
            return RedirectToAction(nameof(Index));
        }

        var logs = await _unitOfWork.ServiceLogs.GetByServiceIdAsync(id);
        var viewModels = logs.Select(l => _mapper.Map<ServiceLogViewModel>(l)).ToList();

        ViewBag.ServiceNumber = service.ServiceNumber;
        ViewBag.ServiceId = id;

        return View(viewModels);
    }

    #endregion

    #region متدهای کمکی

    /// <summary>
    /// بارگذاری لیست‌های فیلتر
    /// </summary>
    private async Task LoadFilterListsAsync(ServiceFilterViewModel filter)
    {
        var statuses = await _unitOfWork.ServiceStatuses.GetAllActiveAsync();
        var providers = await _unitOfWork.CloudProviders.GetAllActiveAsync();
        var products = await _unitOfWork.ProductItems.GetAllAsync();

        ViewBag.Statuses = new SelectList(statuses, "Id", "Name", filter.StatusId);
        ViewBag.Providers = new SelectList(providers, "Id", "DisplayName", filter.CloudProviderId);
        ViewBag.Products = new SelectList(products, "Id", "Title", filter.ProductItemId);
        ViewBag.Filter = filter;
    }

    /// <summary>
    /// بارگذاری لیست Provider ها
    /// </summary>
    private async Task LoadProviderListAsync(int productItemId)
    {
        var providers = await _unitOfWork.CloudProviders.GetForProductItemAsync(productItemId);
        ViewBag.Providers = new SelectList(providers, "Id", "DisplayName");
    }

    /// <summary>
    /// دریافت شناسه کاربر فعلی
    /// </summary>
    private int? GetCurrentUserId()
    {
        var userIdClaim = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier);
        if (userIdClaim != null && int.TryParse(userIdClaim.Value, out int userId))
            return userId;
        return null;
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

    #endregion
}
