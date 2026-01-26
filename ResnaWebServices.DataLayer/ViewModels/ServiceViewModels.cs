using System.ComponentModel.DataAnnotations;
using ResnaWebServices.DataLayer.Entities;

namespace ResnaWebServices.DataLayer.ViewModels;

#region ServiceStatus ViewModels

/// <summary>
/// ویومدل وضعیت سرویس
/// </summary>
public class ServiceStatusViewModel
{
    public int Id { get; set; }
    public string Key { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? NameEn { get; set; }
    public string? Description { get; set; }
    public string? ColorClass { get; set; }
    public string? IconClass { get; set; }
    public int DisplayOrder { get; set; }
    public bool IsActive { get; set; }
    public int ServicesCount { get; set; }
}

#endregion

#region Service ViewModels

/// <summary>
/// ویومدل سرویس برای لیست
/// </summary>
public class ServiceListViewModel
{
    public int Id { get; set; }
    public string ServiceNumber { get; set; } = string.Empty;
    public string? ServiceName { get; set; }
    public string? Domain { get; set; }
    public string? IpAddress { get; set; }

    // مشتری
    public int UserId { get; set; }
    public string? UserFullName { get; set; }
    public string? UserEmail { get; set; }

    // محصول
    public int ProductItemId { get; set; }
    public string? ProductItemTitle { get; set; }
    public string? ProductName { get; set; }

    // دسته‌بندی محصول
    public int? CategoryId { get; set; }
    public string? CategoryName { get; set; }
    public string? CategorySlug { get; set; }
    public string? CategoryIconClass { get; set; }
    public string? CategoryColorClass { get; set; }

    // وضعیت
    public int StatusId { get; set; }
    public string? StatusName { get; set; }
    public string? StatusKey { get; set; }
    public string? StatusColor { get; set; }
    public string? StatusIcon { get; set; }
    public string? StatusBadgeClass { get; set; }

    // CloudProvider
    public int? CloudProviderId { get; set; }
    public string? CloudProviderName { get; set; }
    public string? CloudProviderTypeName { get; set; }

    // تاریخ‌ها
    public DateTime? StartDate { get; set; }
    public DateTime? ExpiryDate { get; set; }
    public DateTime CreatedDate { get; set; }

    // تاریخ‌های شمسی
    public string? ExpiryDatePersian { get; set; }
    public string? CreatedDatePersian { get; set; }

    // Billing
    public int DurationMonths { get; set; }
    public decimal PaidAmount { get; set; }
    public string Currency { get; set; } = "تومان";

    // وضعیت محاسباتی
    public bool IsExpiringSoon { get; set; }
    public bool IsExpired => ExpiryDate.HasValue && ExpiryDate.Value < DateTime.Now;
    public int? DaysUntilExpiry => ExpiryDate.HasValue ? (int)(ExpiryDate.Value - DateTime.Now).TotalDays : null;
    public int? DaysRemaining { get; set; }
}

/// <summary>
/// ویومدل دسته‌بندی سرویس‌ها برای فیلتر
/// </summary>
public class ServiceCategoryFilterViewModel
{
    public int? CategoryId { get; set; }
    public string CategoryName { get; set; } = "همه سرویس‌ها";
    public string? CategorySlug { get; set; }
    public string IconClass { get; set; } = "fa fa-th-large";
    public string ColorClass { get; set; } = "text-primary";
    public int ServiceCount { get; set; }
    public bool IsSelected { get; set; }
}

/// <summary>
/// ویومدل صفحه سرویس‌های من
/// </summary>
public class MyServicesPageViewModel
{
    /// <summary>
    /// لیست دسته‌بندی‌ها برای فیلتر
    /// </summary>
    public List<ServiceCategoryFilterViewModel> Categories { get; set; } = new();

    /// <summary>
    /// لیست سرویس‌ها
    /// </summary>
    public List<ServiceListViewModel> Services { get; set; } = new();

    /// <summary>
    /// دسته‌بندی انتخاب شده
    /// </summary>
    public int? SelectedCategoryId { get; set; }

    /// <summary>
    /// وضعیت انتخاب شده
    /// </summary>
    public string? SelectedStatus { get; set; }

    /// <summary>
    /// عبارت جستجو
    /// </summary>
    public string? SearchTerm { get; set; }

    /// <summary>
    /// آمار کلی
    /// </summary>
    public int TotalCount { get; set; }
    public int ActiveCount { get; set; }
    public int ExpiredCount { get; set; }
    public int PendingCount { get; set; }
    public int SuspendedCount { get; set; }
}

/// <summary>
/// ویومدل سرویس برای جزئیات
/// </summary>
public class ServiceDetailViewModel : ServiceListViewModel
{
    public string? Description { get; set; }
    public string? ServiceData { get; set; }

    // سفارش
    public int OrderItemId { get; set; }
    public int? OrderId { get; set; }
    public string? OrderNumber { get; set; }

    // CloudProvider
    public int? CloudProviderNodeId { get; set; }
    public string? CloudProviderNodeName { get; set; }
    public string? ExternalServiceId { get; set; }
    public string? ExternalUsername { get; set; }

    // Provisioning
    public ProvisioningMode ProvisioningMode { get; set; }
    public int ProvisionAttempts { get; set; }
    public string? LastProvisionError { get; set; }
    public DateTime? ProvisionedDate { get; set; }

    // تاریخ‌ها
    public DateTime? SuspendedDate { get; set; }
    public DateTime? TerminatedDate { get; set; }
    public DateTime? LastSyncDate { get; set; }
    public DateTime? NextRenewalDate { get; set; }

    // تاریخ‌های شمسی
    public string? StartDatePersian { get; set; }

    // یادداشت‌ها
    public string? CustomerNotes { get; set; }
    public string? AdminNotes { get; set; }

    // زیرمجموعه‌ها
    public List<ServiceCredentialViewModel> Credentials { get; set; } = new();
    public List<ServiceLogViewModel> RecentLogs { get; set; } = new();
    public List<ProvisioningJobViewModel> RecentJobs { get; set; } = new();
}

/// <summary>
/// ویومدل برای ایجاد سرویس دستی
/// </summary>
public class CreateServiceDto
{
    [Required]
    [Display(Name = "کاربر")]
    public int UserId { get; set; }

    [Required]
    [Display(Name = "آیتم محصول")]
    public int ProductItemId { get; set; }

    [Display(Name = "آیتم سفارش")]
    public int? OrderItemId { get; set; }

    [Display(Name = "CloudProvider")]
    public int? CloudProviderId { get; set; }

    [Display(Name = "حالت فعال‌سازی")]
    public ProvisioningMode ProvisioningMode { get; set; } = ProvisioningMode.Manual;

    [StringLength(200)]
    [Display(Name = "دامنه")]
    public string? Domain { get; set; }

    [StringLength(50)]
    [Display(Name = "آدرس IP")]
    public string? IpAddress { get; set; }

    [Display(Name = "مدت زمان (ماه)")]
    public int DurationMonths { get; set; } = 1;

    [Display(Name = "تاریخ شروع")]
    public DateTime? StartDate { get; set; }

    [Display(Name = "یادداشت مشتری")]
    public string? CustomerNotes { get; set; }

    [Display(Name = "یادداشت ادمین")]
    public string? AdminNotes { get; set; }
}

/// <summary>
/// ویومدل برای ویرایش سرویس
/// </summary>
public class UpdateServiceDto
{
    public int Id { get; set; }

    [Display(Name = "CloudProvider")]
    public int? CloudProviderId { get; set; }

    [Display(Name = "نود")]
    public int? CloudProviderNodeId { get; set; }

    [StringLength(100)]
    [Display(Name = "شناسه خارجی")]
    public string? ExternalServiceId { get; set; }

    [StringLength(100)]
    [Display(Name = "یوزرنیم خارجی")]
    public string? ExternalUsername { get; set; }

    [StringLength(200)]
    [Display(Name = "دامنه")]
    public string? Domain { get; set; }

    [StringLength(50)]
    [Display(Name = "آدرس IP")]
    public string? IpAddress { get; set; }

    [Display(Name = "تاریخ شروع")]
    public DateTime? StartDate { get; set; }

    [Display(Name = "تاریخ انقضا")]
    public DateTime? ExpiryDate { get; set; }

    [Display(Name = "یادداشت ادمین")]
    public string? AdminNotes { get; set; }
}

/// <summary>
/// ویومدل برای انتخاب Provider برای سرویس
/// </summary>
public class SelectProviderForServiceDto
{
    public int ServiceId { get; set; }

    [Required(ErrorMessage = "انتخاب سرور الزامی است")]
    [Display(Name = "سرور")]
    public int CloudProviderId { get; set; }

    [Display(Name = "نود")]
    public int? CloudProviderNodeId { get; set; }

    [Display(Name = "شروع Provision فوری")]
    public bool StartProvisionNow { get; set; } = true;
}

#endregion

#region ServiceCredential ViewModels

/// <summary>
/// ویومدل اطلاعات دسترسی سرویس
/// </summary>
public class ServiceCredentialViewModel
{
    public int Id { get; set; }
    public int ServiceId { get; set; }
    public ServiceCredentialType CredentialType { get; set; }
    public string CredentialTypeName { get; set; } = string.Empty;
    public string? CustomKey { get; set; }
    public string? Label { get; set; }
    public string? Value { get; set; } // فقط اگر اجازه مشاهده داشته باشد
    public bool IsOneTimeView { get; set; }
    public bool IsViewed { get; set; }
    public DateTime? ViewedDate { get; set; }
    public int DisplayOrder { get; set; }
}

/// <summary>
/// ویومدل برای ایجاد اطلاعات دسترسی
/// </summary>
public class CreateServiceCredentialDto
{
    [Required]
    public int ServiceId { get; set; }

    [Required]
    [Display(Name = "نوع")]
    public ServiceCredentialType CredentialType { get; set; }

    [StringLength(100)]
    [Display(Name = "کلید سفارشی")]
    public string? CustomKey { get; set; }

    [StringLength(200)]
    [Display(Name = "برچسب")]
    public string? Label { get; set; }

    [Required(ErrorMessage = "مقدار الزامی است")]
    [Display(Name = "مقدار")]
    public string Value { get; set; } = string.Empty;

    [Display(Name = "فقط یکبار قابل مشاهده")]
    public bool IsOneTimeView { get; set; } = false;

    [Display(Name = "ترتیب نمایش")]
    public int DisplayOrder { get; set; }
}

#endregion

#region ServiceLog ViewModels

/// <summary>
/// ویومدل لاگ سرویس
/// </summary>
public class ServiceLogViewModel
{
    public int Id { get; set; }
    public int ServiceId { get; set; }
    public ServiceLogAction Action { get; set; }
    public string ActionName { get; set; } = string.Empty;
    public string? ActionBadgeClass { get; set; }
    public string Message { get; set; } = string.Empty;
    public string? MessageEn { get; set; }
    public string? Details { get; set; }
    public int? UserId { get; set; }
    public string? UserFullName { get; set; }
    public string? UserEmail { get; set; }
    public string? IpAddress { get; set; }
    public bool IsSuccess { get; set; }
    public string? ErrorMessage { get; set; }
    public DateTime CreatedDate { get; set; }
    public string? CreatedDatePersian { get; set; }
}

#endregion

#region ProvisioningJob ViewModels

/// <summary>
/// ویومدل Job
/// </summary>
public class ProvisioningJobViewModel
{
    public int Id { get; set; }
    public int ServiceId { get; set; }
    public string? ServiceNumber { get; set; }
    public string? ServiceName { get; set; }
    public ProvisioningJobType JobType { get; set; }
    public string JobTypeName { get; set; } = string.Empty;
    public ProvisioningJobStatus Status { get; set; }
    public string StatusName { get; set; } = string.Empty;
    public string? StatusColor { get; set; }
    public string? StatusBadgeClass { get; set; }
    public int Priority { get; set; }
    public DateTime? ScheduledAt { get; set; }
    public DateTime? StartedAt { get; set; }
    public DateTime? CompletedAt { get; set; }
    public int RetryCount { get; set; }
    public int MaxRetries { get; set; }
    public string? ErrorMessage { get; set; }
    public string? HangfireJobId { get; set; }
    public int? CreatedByUserId { get; set; }
    public string? CreatedByUserName { get; set; }
    public DateTime CreatedDate { get; set; }
    public string? CreatedDatePersian { get; set; }
    public string? StartedDatePersian { get; set; }
    public string? CompletedDatePersian { get; set; }
}

/// <summary>
/// ویومدل برای ایجاد Job دستی
/// </summary>
public class CreateProvisioningJobDto
{
    [Required]
    public int ServiceId { get; set; }

    [Required]
    [Display(Name = "نوع عملیات")]
    public ProvisioningJobType JobType { get; set; }

    [Display(Name = "اولویت")]
    public int Priority { get; set; } = 5;

    [Display(Name = "زمان‌بندی")]
    public DateTime? ScheduledAt { get; set; }

    [Display(Name = "پارامترها")]
    public string? InputData { get; set; }
}

#endregion

#region Dashboard ViewModels

/// <summary>
/// ویومدل داشبورد سرویس‌ها
/// </summary>
public class ServiceDashboardViewModel
{
    // آمار کلی
    public int TotalServices { get; set; }
    public int ActiveServices { get; set; }
    public int SuspendedServices { get; set; }
    public int ExpiredServices { get; set; }
    public int PendingProviderServices { get; set; }
    public int FailedServices { get; set; }
    public int QueuedServices { get; set; }

    // آمار انقضا
    public int ExpiringIn7Days { get; set; }
    public int ExpiringIn30Days { get; set; }

    // آمار CloudProvider
    public List<CloudProviderCapacityViewModel> ProviderCapacities { get; set; } = new();

    // سرویس‌های نیازمند توجه
    public List<ServiceListViewModel> NeedsAttention { get; set; } = new();
    public int NeedsAttentionCount => NeedsAttention?.Count ?? 0;

    // آخرین عملیات
    public List<ProvisioningJobViewModel> RecentJobs { get; set; } = new();
}

/// <summary>
/// ویومدل ظرفیت CloudProvider
/// </summary>
public class CloudProviderCapacityViewModel
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? TypeName { get; set; }
    public int MaxCapacity { get; set; }
    public int UsedCapacity { get; set; }
    public int AvailableCapacity { get; set; }
    public decimal UsagePercent { get; set; }
    public bool IsHealthy { get; set; }
    public string? StatusColor { get; set; }
}

/// <summary>
/// ویومدل تمدید سرویس
/// </summary>
public class RenewServiceViewModel
{
    public int ServiceId { get; set; }
    public string ServiceNumber { get; set; } = string.Empty;
    public string? ServiceName { get; set; }
    public DateTime? CurrentExpiryDate { get; set; }
    public int DurationMonths { get; set; } = 12;
    public string? Notes { get; set; }
}

#endregion

#region Filter ViewModels

/// <summary>
/// ویومدل فیلتر سرویس‌ها
/// </summary>
public class ServiceFilterViewModel
{
    public int? StatusId { get; set; }
    public int? CloudProviderId { get; set; }
    public int? ProductItemId { get; set; }
    public int? UserId { get; set; }
    public string? SearchTerm { get; set; }
    public DateTime? FromDate { get; set; }
    public DateTime? ToDate { get; set; }
    public bool? ExpiringOnly { get; set; }
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 20;
}

#endregion
