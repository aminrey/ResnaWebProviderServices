using AutoMapper;
using ResnaWebServices.DataLayer.Entities;
using ResnaWebServices.DataLayer.ViewModels;

namespace ResnaWebServices.DataLayer.Mappings;

/// <summary>
/// پروفایل AutoMapper برای موجودیت‌های مرتبط با سرویس
/// </summary>
public class ServiceMappingProfile : Profile
{
    public ServiceMappingProfile()
    {
        // WebService -> ServiceListViewModel
        CreateMap<WebService, ServiceListViewModel>()
            .ForMember(dest => dest.StatusName, opt => opt.MapFrom(src => src.Status != null ? src.Status.Name : ""))
            .ForMember(dest => dest.StatusKey, opt => opt.MapFrom(src => src.Status != null ? src.Status.Key : ""))
            .ForMember(dest => dest.StatusBadgeClass, opt => opt.MapFrom(src => GetStatusBadgeClass(src.Status != null ? src.Status.Key : "")))
            .ForMember(dest => dest.ProductName, opt => opt.MapFrom(src => src.ProductItem != null ? src.ProductItem.Title : ""))
            .ForMember(dest => dest.ProductItemTitle, opt => opt.MapFrom(src => src.ProductItem != null ? src.ProductItem.Title : ""))
            .ForMember(dest => dest.UserEmail, opt => opt.MapFrom(src => src.User != null ? src.User.Email : ""))
            .ForMember(dest => dest.UserFullName, opt => opt.MapFrom(src => src.User != null ? $"{src.User.FirstName} {src.User.LastName}" : ""))
            .ForMember(dest => dest.CloudProviderName, opt => opt.MapFrom(src => src.CloudProvider != null ? src.CloudProvider.DisplayName : null))
            .ForMember(dest => dest.ExpiryDatePersian, opt => opt.MapFrom(src => src.ExpiryDate.HasValue ? ToPersianDate(src.ExpiryDate.Value) : null))
            .ForMember(dest => dest.CreatedDatePersian, opt => opt.MapFrom(src => ToPersianDate(src.CreatedDate)))
            .ForMember(dest => dest.IsExpiringSoon, opt => opt.MapFrom(src => src.ExpiryDate.HasValue && src.ExpiryDate.Value <= DateTime.Now.AddDays(7) && src.ExpiryDate.Value > DateTime.Now))
            .ForMember(dest => dest.DaysRemaining, opt => opt.MapFrom(src => src.ExpiryDate.HasValue ? (int?)(src.ExpiryDate.Value - DateTime.Now).TotalDays : null))
            // دسته‌بندی محصول
            .ForMember(dest => dest.CategoryId, opt => opt.MapFrom(src => src.ProductItem != null && src.ProductItem.WebProduct != null ? src.ProductItem.WebProduct.CategoryId : null))
            .ForMember(dest => dest.CategoryName, opt => opt.MapFrom(src => src.ProductItem != null && src.ProductItem.WebProduct != null && src.ProductItem.WebProduct.Category != null ? src.ProductItem.WebProduct.Category.Name : null))
            .ForMember(dest => dest.CategorySlug, opt => opt.MapFrom(src => src.ProductItem != null && src.ProductItem.WebProduct != null && src.ProductItem.WebProduct.Category != null ? src.ProductItem.WebProduct.Category.Slug : null))
            .ForMember(dest => dest.CategoryIconClass, opt => opt.MapFrom(src => src.ProductItem != null && src.ProductItem.WebProduct != null && src.ProductItem.WebProduct.Category != null ? src.ProductItem.WebProduct.Category.IconClass : null))
            .ForMember(dest => dest.CategoryColorClass, opt => opt.MapFrom(src => src.ProductItem != null && src.ProductItem.WebProduct != null && src.ProductItem.WebProduct.Category != null ? src.ProductItem.WebProduct.Category.ColorClass : null));

        // WebService -> ServiceDetailViewModel
        CreateMap<WebService, ServiceDetailViewModel>()
            .ForMember(dest => dest.StatusName, opt => opt.MapFrom(src => src.Status != null ? src.Status.Name : ""))
            .ForMember(dest => dest.StatusKey, opt => opt.MapFrom(src => src.Status != null ? src.Status.Key : ""))
            .ForMember(dest => dest.StatusBadgeClass, opt => opt.MapFrom(src => GetStatusBadgeClass(src.Status != null ? src.Status.Key : "")))
            .ForMember(dest => dest.ProductName, opt => opt.MapFrom(src => src.ProductItem != null ? src.ProductItem.Title : ""))
            .ForMember(dest => dest.UserEmail, opt => opt.MapFrom(src => src.User != null ? src.User.Email : ""))
            .ForMember(dest => dest.UserFullName, opt => opt.MapFrom(src => src.User != null ? $"{src.User.FirstName} {src.User.LastName}" : ""))
            .ForMember(dest => dest.CloudProviderName, opt => opt.MapFrom(src => src.CloudProvider != null ? src.CloudProvider.DisplayName : null))
            .ForMember(dest => dest.CloudProviderNodeName, opt => opt.MapFrom(src => src.CloudProviderNode != null ? src.CloudProviderNode.Name : null))
            .ForMember(dest => dest.OrderId, opt => opt.MapFrom(src => src.OrderItem != null ? src.OrderItem.OrderId : (int?)null))
            .ForMember(dest => dest.StartDatePersian, opt => opt.MapFrom(src => src.StartDate.HasValue ? ToPersianDate(src.StartDate.Value) : null))
            .ForMember(dest => dest.ExpiryDatePersian, opt => opt.MapFrom(src => src.ExpiryDate.HasValue ? ToPersianDate(src.ExpiryDate.Value) : null))
            .ForMember(dest => dest.CreatedDatePersian, opt => opt.MapFrom(src => ToPersianDate(src.CreatedDate)))
            .ForMember(dest => dest.IsExpiringSoon, opt => opt.MapFrom(src => src.ExpiryDate.HasValue && src.ExpiryDate.Value <= DateTime.Now.AddDays(7) && src.ExpiryDate.Value > DateTime.Now))
            .ForMember(dest => dest.DaysRemaining, opt => opt.MapFrom(src => src.ExpiryDate.HasValue ? (int?)(src.ExpiryDate.Value - DateTime.Now).TotalDays : null))
            .ForMember(dest => dest.Credentials, opt => opt.Ignore())
            .ForMember(dest => dest.RecentLogs, opt => opt.Ignore())
            .ForMember(dest => dest.RecentJobs, opt => opt.Ignore());

        // WebServiceLog -> ServiceLogViewModel
        CreateMap<WebServiceLog, ServiceLogViewModel>()
            .ForMember(dest => dest.ActionName, opt => opt.MapFrom(src => GetActionName(src.Action)))
            .ForMember(dest => dest.ActionBadgeClass, opt => opt.MapFrom(src => GetActionBadgeClass(src.Action)))
            .ForMember(dest => dest.UserEmail, opt => opt.MapFrom(src => src.User != null ? src.User.Email : null))
            .ForMember(dest => dest.CreatedDatePersian, opt => opt.MapFrom(src => ToPersianDate(src.CreatedDate)));

        // WebProvisioningJob -> ProvisioningJobViewModel
        CreateMap<WebProvisioningJob, ProvisioningJobViewModel>()
            .ForMember(dest => dest.ServiceNumber, opt => opt.MapFrom(src => src.Service != null ? src.Service.ServiceNumber : ""))
            .ForMember(dest => dest.JobTypeName, opt => opt.MapFrom(src => GetJobTypeName(src.JobType)))
            .ForMember(dest => dest.StatusName, opt => opt.MapFrom(src => GetJobStatusName(src.Status)))
            .ForMember(dest => dest.StatusBadgeClass, opt => opt.MapFrom(src => GetJobStatusBadgeClass(src.Status)))
            .ForMember(dest => dest.CreatedDatePersian, opt => opt.MapFrom(src => ToPersianDate(src.CreatedDate)))
            .ForMember(dest => dest.StartedDatePersian, opt => opt.MapFrom(src => src.StartedAt.HasValue ? ToPersianDate(src.StartedAt.Value) : null))
            .ForMember(dest => dest.CompletedDatePersian, opt => opt.MapFrom(src => src.CompletedAt.HasValue ? ToPersianDate(src.CompletedAt.Value) : null));

        // WebServiceStatus -> ServiceStatusViewModel
        CreateMap<WebServiceStatus, ServiceStatusViewModel>();
    }

    #region متدهای کمکی

    private static string ToPersianDate(DateTime date)
    {
        var pc = new System.Globalization.PersianCalendar();
        return $"{pc.GetYear(date):0000}/{pc.GetMonth(date):00}/{pc.GetDayOfMonth(date):00}";
    }

    private static string GetStatusBadgeClass(string? statusKey)
    {
        return statusKey switch
        {
            ServiceStatusKeys.Active => "bg-success",
            ServiceStatusKeys.Suspended => "bg-warning",
            ServiceStatusKeys.Expired => "bg-danger",
            ServiceStatusKeys.Terminated => "bg-dark",
            ServiceStatusKeys.PendingProvider => "bg-info",
            ServiceStatusKeys.Queued => "bg-secondary",
            ServiceStatusKeys.Provisioning => "bg-primary",
            ServiceStatusKeys.Failed => "bg-danger",
            ServiceStatusKeys.NoCapacity => "bg-warning",
            _ => "bg-secondary"
        };
    }

    private static string GetActionName(ServiceLogAction action)
    {
        return action switch
        {
            ServiceLogAction.Created => "ایجاد",
            ServiceLogAction.Activated => "فعال‌سازی",
            ServiceLogAction.Suspended => "تعلیق",
            ServiceLogAction.Unsuspended => "رفع تعلیق",
            ServiceLogAction.Terminated => "حذف",
            ServiceLogAction.ProviderSelected => "انتخاب سرور",
            ServiceLogAction.ProvisioningStarted => "شروع ساخت",
            ServiceLogAction.Provisioned => "اتمام ساخت",
            ServiceLogAction.ProvisionFailed => "خطای ساخت",
            ServiceLogAction.Renewed => "تمدید",
            ServiceLogAction.Updated => "ویرایش",
            ServiceLogAction.CredentialViewed => "مشاهده دسترسی",
            _ => "سایر"
        };
    }

    private static string GetActionBadgeClass(ServiceLogAction action)
    {
        return action switch
        {
            ServiceLogAction.Created => "bg-primary",
            ServiceLogAction.Activated => "bg-success",
            ServiceLogAction.Suspended => "bg-warning",
            ServiceLogAction.Unsuspended => "bg-success",
            ServiceLogAction.Terminated => "bg-danger",
            ServiceLogAction.ProviderSelected => "bg-info",
            ServiceLogAction.ProvisioningStarted => "bg-info",
            ServiceLogAction.Provisioned => "bg-success",
            ServiceLogAction.ProvisionFailed => "bg-danger",
            ServiceLogAction.Renewed => "bg-primary",
            ServiceLogAction.Updated => "bg-secondary",
            ServiceLogAction.CredentialViewed => "bg-warning",
            _ => "bg-secondary"
        };
    }

    private static string GetJobTypeName(ProvisioningJobType type)
    {
        return type switch
        {
            ProvisioningJobType.Provision => "ساخت",
            ProvisioningJobType.Suspend => "تعلیق",
            ProvisioningJobType.Unsuspend => "رفع تعلیق",
            ProvisioningJobType.Terminate => "حذف",
            ProvisioningJobType.Sync => "همگام‌سازی",
            ProvisioningJobType.ChangePackage => "تغییر پکیج",
            _ => "سایر"
        };
    }

    private static string GetJobStatusName(ProvisioningJobStatus status)
    {
        return status switch
        {
            ProvisioningJobStatus.Queued => "در صف",
            ProvisioningJobStatus.Processing => "در حال اجرا",
            ProvisioningJobStatus.Completed => "تکمیل شده",
            ProvisioningJobStatus.Failed => "ناموفق",
            ProvisioningJobStatus.Cancelled => "لغو شده",
            _ => "نامشخص"
        };
    }

    private static string GetJobStatusBadgeClass(ProvisioningJobStatus status)
    {
        return status switch
        {
            ProvisioningJobStatus.Queued => "bg-secondary",
            ProvisioningJobStatus.Processing => "bg-primary",
            ProvisioningJobStatus.Completed => "bg-success",
            ProvisioningJobStatus.Failed => "bg-danger",
            ProvisioningJobStatus.Cancelled => "bg-warning",
            _ => "bg-secondary"
        };
    }

    #endregion
}
