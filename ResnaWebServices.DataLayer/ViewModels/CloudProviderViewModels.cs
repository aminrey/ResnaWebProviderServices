using System.ComponentModel.DataAnnotations;

namespace ResnaWebServices.DataLayer.ViewModels;

#region ServicePanelType ViewModels

/// <summary>
/// ویومدل نوع پنل سرویس
/// </summary>
public class ServicePanelTypeViewModel
{
    public int Id { get; set; }
    public string Key { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? NameEn { get; set; }
    public string? Description { get; set; }
    public string? IconClass { get; set; }
    public string? ColorClass { get; set; }
    public bool RequiresApi { get; set; }
    public bool SupportsCapacity { get; set; }
    public int DisplayOrder { get; set; }
    public bool IsActive { get; set; }
    public int PanelsCount { get; set; }
}

#endregion

#region ServicePanel ViewModels

/// <summary>
/// ویومدل پنل سرویس برای لیست
/// </summary>
public class ServicePanelListViewModel
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
    public string? TypeName { get; set; }
    public string? TypeKey { get; set; }
    public string? TypeIcon { get; set; }
    public string? TypeColor { get; set; }
    public string? Host { get; set; }
    public int Port { get; set; }
    public int MaxCapacity { get; set; }
    public int UsedCapacity { get; set; }
    public int AvailableCapacity { get; set; }
    public decimal UsagePercent { get; set; }
    public int Priority { get; set; }
    public bool IsActive { get; set; }
    public bool IsHealthy { get; set; }
    public bool AllowAutoAssign { get; set; }
    public bool IsDefault { get; set; }
    public DateTime? LastHealthCheck { get; set; }
    public int ServicesCount { get; set; }
    public DateTime CreatedDate { get; set; }
    
    // ورود مستقیم مشتری
    public bool EnableDirectLogin { get; set; }
    public string? CustomerPanelUrl { get; set; }
}

/// <summary>
/// ویومدل پنل سرویس برای جزئیات
/// </summary>
public class ServicePanelDetailViewModel : ServicePanelListViewModel
{
    public string? Description { get; set; }
    public bool UseSsl { get; set; }
    public string? ApiBaseUrl { get; set; }
    public int ReservedCapacity { get; set; }
    public int CapacityWarningThreshold { get; set; }
    public string? LastError { get; set; }
    public int ConsecutiveFailures { get; set; }
    public string? Metadata { get; set; }
    public string? AdminNotes { get; set; }
    public bool HasCredential { get; set; }
    public string? CustomerDirectLoginUrlTemplate { get; set; }
    public List<ServicePanelNodeViewModel> Nodes { get; set; } = new();
    public List<ProductItemServicePanelViewModel> ProductMappings { get; set; } = new();
}

/// <summary>
/// ویومدل برای ایجاد پنل سرویس
/// </summary>
public class CreateServicePanelDto
{
    [Required(ErrorMessage = "نوع الزامی است")]
    [Display(Name = "نوع")]
    public int TypeId { get; set; }

    [Required(ErrorMessage = "نام الزامی است")]
    [StringLength(100, ErrorMessage = "نام نباید بیشتر از 100 کاراکتر باشد")]
    [Display(Name = "نام یکتا")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "نام نمایشی الزامی است")]
    [StringLength(200, ErrorMessage = "نام نمایشی نباید بیشتر از 200 کاراکتر باشد")]
    [Display(Name = "نام نمایشی")]
    public string DisplayName { get; set; } = string.Empty;

    [StringLength(500)]
    [Display(Name = "توضیحات")]
    public string? Description { get; set; }

    [StringLength(200)]
    [Display(Name = "آدرس سرور")]
    public string? Host { get; set; }

    [Display(Name = "پورت")]
    public int Port { get; set; } = 2087;

    [Display(Name = "استفاده از SSL")]
    public bool UseSsl { get; set; } = true;

    [StringLength(500)]
    [Display(Name = "URL پایه API")]
    public string? ApiBaseUrl { get; set; }

    [Display(Name = "حداکثر ظرفیت")]
    public int MaxCapacity { get; set; }

    [Display(Name = "آستانه هشدار ظرفیت (%)")]
    public int CapacityWarningThreshold { get; set; } = 80;

    [Display(Name = "اولویت")]
    public int Priority { get; set; } = 0;

    [Display(Name = "فعال")]
    public bool IsActive { get; set; } = true;

    [Display(Name = "اجازه انتخاب خودکار")]
    public bool AllowAutoAssign { get; set; } = true;

    [Display(Name = "پیش‌فرض")]
    public bool IsDefault { get; set; } = false;

    [Display(Name = "یادداشت ادمین")]
    public string? AdminNotes { get; set; }

    // اطلاعات احراز هویت
    [Display(Name = "نام کاربری API")]
    public string? ApiUsername { get; set; }

    [Display(Name = "رمز عبور API")]
    public string? ApiPassword { get; set; }

    [Display(Name = "توکن API")]
    public string? ApiToken { get; set; }

    // ورود مستقیم مشتری
    [Display(Name = "فعال‌سازی ورود مستقیم")]
    public bool EnableDirectLogin { get; set; }

    [StringLength(500)]
    [Display(Name = "آدرس پنل مشتری")]
    public string? CustomerPanelUrl { get; set; }

    [StringLength(1000)]
    [Display(Name = "الگوی URL ورود مستقیم")]
    public string? CustomerDirectLoginUrlTemplate { get; set; }
}

/// <summary>
/// ویومدل برای ویرایش پنل سرویس
/// </summary>
public class UpdateServicePanelDto : CreateServicePanelDto
{
    public int Id { get; set; }

    /// <summary>
    /// آیا اطلاعات احراز هویت تغییر کرده؟
    /// </summary>
    public bool CredentialChanged { get; set; }
}

#endregion

#region ServicePanelNode ViewModels

/// <summary>
/// ویومدل نود پنل سرویس
/// </summary>
public class ServicePanelNodeViewModel
{
    public int Id { get; set; }
    public int ServicePanelId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? DisplayName { get; set; }
    public string? Description { get; set; }
    public string? ExternalNodeId { get; set; }
    public int TotalRamMB { get; set; }
    public int UsedRamMB { get; set; }
    public int AvailableRamMB => TotalRamMB - UsedRamMB;
    public int TotalCpuCores { get; set; }
    public int UsedCpuCores { get; set; }
    public int TotalStorageGB { get; set; }
    public int UsedStorageGB { get; set; }
    public int MaxCapacity { get; set; }
    public int UsedCapacity { get; set; }
    public int AvailableCapacity => MaxCapacity - UsedCapacity;
    public int Priority { get; set; }
    public bool IsActive { get; set; }
    public bool AllowAutoAssign { get; set; }
    public bool IsOnline { get; set; }
    public DateTime? LastSyncDate { get; set; }
}

/// <summary>
/// ویومدل برای ایجاد نود
/// </summary>
public class CreateServicePanelNodeDto
{
    [Required]
    public int ServicePanelId { get; set; }

    [Required(ErrorMessage = "نام الزامی است")]
    [StringLength(100)]
    [Display(Name = "نام نود")]
    public string Name { get; set; } = string.Empty;

    [StringLength(200)]
    [Display(Name = "نام نمایشی")]
    public string? DisplayName { get; set; }

    [StringLength(500)]
    [Display(Name = "توضیحات")]
    public string? Description { get; set; }

    [StringLength(100)]
    [Display(Name = "شناسه نود در پنل خارجی")]
    public string? ExternalNodeId { get; set; }

    [Display(Name = "کل RAM (MB)")]
    public int TotalRamMB { get; set; }

    [Display(Name = "کل CPU (هسته)")]
    public int TotalCpuCores { get; set; }

    [Display(Name = "کل فضا (GB)")]
    public int TotalStorageGB { get; set; }

    [Display(Name = "حداکثر ظرفیت")]
    public int MaxCapacity { get; set; }

    [Display(Name = "اولویت")]
    public int Priority { get; set; } = 0;

    [Display(Name = "فعال")]
    public bool IsActive { get; set; } = true;

    [Display(Name = "اجازه انتخاب خودکار")]
    public bool AllowAutoAssign { get; set; } = true;
}

/// <summary>
/// ویومدل برای ویرایش نود
/// </summary>
public class UpdateServicePanelNodeDto : CreateServicePanelNodeDto
{
    public int Id { get; set; }
}

#endregion

#region ProductItemServicePanel ViewModels

/// <summary>
/// ویومدل مپینگ محصول به پنل سرویس
/// </summary>
public class ProductItemServicePanelViewModel
{
    public int Id { get; set; }
    public int ProductItemId { get; set; }
    public string? ProductItemTitle { get; set; }
    public int ServicePanelId { get; set; }
    public string? ServicePanelName { get; set; }
    public string? ServicePanelTypeName { get; set; }
    public string? PackageName { get; set; }
    public string? PlanId { get; set; }
    public string? TemplateId { get; set; }
    public string? TemplateName { get; set; }
    public int? DefaultNodeId { get; set; }
    public string? DefaultNodeName { get; set; }
    public int? RamMB { get; set; }
    public int? CpuCores { get; set; }
    public int? DiskGB { get; set; }
    public int? BandwidthGB { get; set; }
    public int Priority { get; set; }
    public bool IsActive { get; set; }
}

/// <summary>
/// ویومدل برای ایجاد مپینگ
/// </summary>
public class CreateProductItemServicePanelDto
{
    [Required]
    [Display(Name = "آیتم محصول")]
    public int ProductItemId { get; set; }

    [Required]
    [Display(Name = "پنل سرویس")]
    public int ServicePanelId { get; set; }

    [StringLength(200)]
    [Display(Name = "نام پکیج")]
    public string? PackageName { get; set; }

    [StringLength(100)]
    [Display(Name = "شناسه پلن")]
    public string? PlanId { get; set; }

    [StringLength(100)]
    [Display(Name = "شناسه تمپلیت")]
    public string? TemplateId { get; set; }

    [StringLength(200)]
    [Display(Name = "نام تمپلیت")]
    public string? TemplateName { get; set; }

    [Display(Name = "نود پیش‌فرض")]
    public int? DefaultNodeId { get; set; }

    [Display(Name = "RAM (MB)")]
    public int? RamMB { get; set; }

    [Display(Name = "CPU (هسته)")]
    public int? CpuCores { get; set; }

    [Display(Name = "دیسک (GB)")]
    public int? DiskGB { get; set; }

    [Display(Name = "پهنای باند (GB)")]
    public int? BandwidthGB { get; set; }

    [Display(Name = "اولویت")]
    public int Priority { get; set; } = 0;

    [Display(Name = "فعال")]
    public bool IsActive { get; set; } = true;

    [Display(Name = "اطلاعات اضافی")]
    public string? ExtraData { get; set; }
}

/// <summary>
/// ویومدل برای ویرایش مپینگ
/// </summary>
public class UpdateProductItemServicePanelDto : CreateProductItemServicePanelDto
{
    public int Id { get; set; }
}

#endregion

#region Select ViewModels

/// <summary>
/// ویومدل برای انتخاب پنل سرویس
/// </summary>
public class ServicePanelSelectViewModel
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
    public string? TypeName { get; set; }
    public int AvailableCapacity { get; set; }
    public bool HasCapacity { get; set; }
    public bool IsHealthy { get; set; }
}

#endregion
