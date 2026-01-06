using AutoMapper;
using ResnaWebServices.DataLayer.Entities;
using ResnaWebServices.DataLayer.ViewModels;

namespace ResnaWebServices.DataLayer.Mappings;

/// <summary>
/// پروفایل نقشه‌برداری CloudProvider و Service
/// </summary>
public class CloudProviderMappingProfile : Profile
{
    public CloudProviderMappingProfile()
    {
        #region CloudProviderType Mappings

        CreateMap<WebCloudProviderType, CloudProviderTypeViewModel>()
            .ForMember(dest => dest.ProvidersCount, opt => opt.MapFrom(src => src.CloudProviders.Count));

        #endregion

        #region CloudProvider Mappings

        CreateMap<WebCloudProvider, CloudProviderListViewModel>()
            .ForMember(dest => dest.TypeName, opt => opt.MapFrom(src => src.Type != null ? src.Type.Name : null))
            .ForMember(dest => dest.TypeKey, opt => opt.MapFrom(src => src.Type != null ? src.Type.Key : null))
            .ForMember(dest => dest.TypeIcon, opt => opt.MapFrom(src => src.Type != null ? src.Type.IconClass : null))
            .ForMember(dest => dest.TypeColor, opt => opt.MapFrom(src => src.Type != null ? src.Type.ColorClass : null))
            .ForMember(dest => dest.ServicesCount, opt => opt.MapFrom(src => src.Services != null ? src.Services.Count : 0));

        CreateMap<WebCloudProvider, CloudProviderDetailViewModel>()
            .ForMember(dest => dest.TypeName, opt => opt.MapFrom(src => src.Type != null ? src.Type.Name : null))
            .ForMember(dest => dest.TypeKey, opt => opt.MapFrom(src => src.Type != null ? src.Type.Key : null))
            .ForMember(dest => dest.TypeIcon, opt => opt.MapFrom(src => src.Type != null ? src.Type.IconClass : null))
            .ForMember(dest => dest.TypeColor, opt => opt.MapFrom(src => src.Type != null ? src.Type.ColorClass : null))
            .ForMember(dest => dest.ServicesCount, opt => opt.MapFrom(src => src.Services != null ? src.Services.Count : 0))
            .ForMember(dest => dest.HasCredential, opt => opt.MapFrom(src => src.Credential != null))
            .ForMember(dest => dest.Nodes, opt => opt.Ignore())
            .ForMember(dest => dest.ProductMappings, opt => opt.Ignore());

        CreateMap<CreateCloudProviderDto, WebCloudProvider>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.CreatedDate, opt => opt.MapFrom(src => DateTime.Now))
            .ForMember(dest => dest.ModifiedDate, opt => opt.Ignore())
            .ForMember(dest => dest.IsDeleted, opt => opt.Ignore())
            .ForMember(dest => dest.DeletedDate, opt => opt.Ignore())
            .ForMember(dest => dest.UsedCapacity, opt => opt.Ignore())
            .ForMember(dest => dest.ReservedCapacity, opt => opt.Ignore())
            .ForMember(dest => dest.IsHealthy, opt => opt.MapFrom(src => true))
            .ForMember(dest => dest.Type, opt => opt.Ignore())
            .ForMember(dest => dest.Credential, opt => opt.Ignore())
            .ForMember(dest => dest.Nodes, opt => opt.Ignore())
            .ForMember(dest => dest.ProductMappings, opt => opt.Ignore())
            .ForMember(dest => dest.Services, opt => opt.Ignore());

        CreateMap<UpdateCloudProviderDto, WebCloudProvider>()
            .ForMember(dest => dest.CreatedDate, opt => opt.Ignore())
            .ForMember(dest => dest.ModifiedDate, opt => opt.MapFrom(src => DateTime.Now))
            .ForMember(dest => dest.IsDeleted, opt => opt.Ignore())
            .ForMember(dest => dest.DeletedDate, opt => opt.Ignore())
            .ForMember(dest => dest.UsedCapacity, opt => opt.Ignore())
            .ForMember(dest => dest.ReservedCapacity, opt => opt.Ignore())
            .ForMember(dest => dest.Type, opt => opt.Ignore())
            .ForMember(dest => dest.Credential, opt => opt.Ignore())
            .ForMember(dest => dest.Nodes, opt => opt.Ignore())
            .ForMember(dest => dest.ProductMappings, opt => opt.Ignore())
            .ForMember(dest => dest.Services, opt => opt.Ignore());

        CreateMap<WebCloudProvider, UpdateCloudProviderDto>()
            .ForMember(dest => dest.CredentialChanged, opt => opt.Ignore())
            .ForMember(dest => dest.ApiUsername, opt => opt.Ignore())
            .ForMember(dest => dest.ApiPassword, opt => opt.Ignore())
            .ForMember(dest => dest.ApiToken, opt => opt.Ignore());

        CreateMap<WebCloudProvider, CloudProviderSelectViewModel>()
            .ForMember(dest => dest.TypeName, opt => opt.MapFrom(src => src.Type != null ? src.Type.Name : null))
            .ForMember(dest => dest.HasCapacity, opt => opt.MapFrom(src => src.HasCapacity));

        #endregion

        #region CloudProviderNode Mappings

        CreateMap<WebCloudProviderNode, CloudProviderNodeViewModel>();

        CreateMap<CreateCloudProviderNodeDto, WebCloudProviderNode>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.CreatedDate, opt => opt.MapFrom(src => DateTime.Now))
            .ForMember(dest => dest.ModifiedDate, opt => opt.Ignore())
            .ForMember(dest => dest.IsDeleted, opt => opt.Ignore())
            .ForMember(dest => dest.DeletedDate, opt => opt.Ignore())
            .ForMember(dest => dest.UsedRamMB, opt => opt.Ignore())
            .ForMember(dest => dest.UsedCpuCores, opt => opt.Ignore())
            .ForMember(dest => dest.UsedStorageGB, opt => opt.Ignore())
            .ForMember(dest => dest.UsedCapacity, opt => opt.Ignore())
            .ForMember(dest => dest.IsOnline, opt => opt.MapFrom(src => true))
            .ForMember(dest => dest.CloudProvider, opt => opt.Ignore())
            .ForMember(dest => dest.Services, opt => opt.Ignore());

        CreateMap<UpdateCloudProviderNodeDto, WebCloudProviderNode>()
            .ForMember(dest => dest.CreatedDate, opt => opt.Ignore())
            .ForMember(dest => dest.ModifiedDate, opt => opt.MapFrom(src => DateTime.Now))
            .ForMember(dest => dest.IsDeleted, opt => opt.Ignore())
            .ForMember(dest => dest.DeletedDate, opt => opt.Ignore())
            .ForMember(dest => dest.UsedRamMB, opt => opt.Ignore())
            .ForMember(dest => dest.UsedCpuCores, opt => opt.Ignore())
            .ForMember(dest => dest.UsedStorageGB, opt => opt.Ignore())
            .ForMember(dest => dest.UsedCapacity, opt => opt.Ignore())
            .ForMember(dest => dest.CloudProvider, opt => opt.Ignore())
            .ForMember(dest => dest.Services, opt => opt.Ignore());

        #endregion

        #region ProductItemCloudProvider Mappings

        CreateMap<WebProductItemCloudProvider, ProductItemCloudProviderViewModel>()
            .ForMember(dest => dest.ProductItemTitle, opt => opt.MapFrom(src => src.ProductItem != null ? src.ProductItem.Title : null))
            .ForMember(dest => dest.CloudProviderName, opt => opt.MapFrom(src => src.CloudProvider != null ? src.CloudProvider.DisplayName : null))
            .ForMember(dest => dest.CloudProviderTypeName, opt => opt.MapFrom(src => src.CloudProvider != null && src.CloudProvider.Type != null ? src.CloudProvider.Type.Name : null))
            .ForMember(dest => dest.DefaultNodeName, opt => opt.MapFrom(src => src.DefaultNode != null ? src.DefaultNode.Name : null));

        CreateMap<CreateProductItemCloudProviderDto, WebProductItemCloudProvider>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.CreatedDate, opt => opt.MapFrom(src => DateTime.Now))
            .ForMember(dest => dest.ModifiedDate, opt => opt.Ignore())
            .ForMember(dest => dest.IsDeleted, opt => opt.Ignore())
            .ForMember(dest => dest.DeletedDate, opt => opt.Ignore())
            .ForMember(dest => dest.ProductItem, opt => opt.Ignore())
            .ForMember(dest => dest.CloudProvider, opt => opt.Ignore())
            .ForMember(dest => dest.DefaultNode, opt => opt.Ignore());

        CreateMap<UpdateProductItemCloudProviderDto, WebProductItemCloudProvider>()
            .ForMember(dest => dest.CreatedDate, opt => opt.Ignore())
            .ForMember(dest => dest.ModifiedDate, opt => opt.MapFrom(src => DateTime.Now))
            .ForMember(dest => dest.IsDeleted, opt => opt.Ignore())
            .ForMember(dest => dest.DeletedDate, opt => opt.Ignore())
            .ForMember(dest => dest.ProductItem, opt => opt.Ignore())
            .ForMember(dest => dest.CloudProvider, opt => opt.Ignore())
            .ForMember(dest => dest.DefaultNode, opt => opt.Ignore());

        #endregion

        #region ServiceStatus Mappings

        CreateMap<WebServiceStatus, ServiceStatusViewModel>()
            .ForMember(dest => dest.ServicesCount, opt => opt.MapFrom(src => src.Services != null ? src.Services.Count : 0));

        #endregion

        #region Service Mappings

        CreateMap<WebService, ServiceListViewModel>()
            .ForMember(dest => dest.UserFullName, opt => opt.MapFrom(src => src.User != null ? $"{src.User.FirstName} {src.User.LastName}" : null))
            .ForMember(dest => dest.UserEmail, opt => opt.MapFrom(src => src.User != null ? src.User.Email : null))
            .ForMember(dest => dest.ProductItemTitle, opt => opt.MapFrom(src => src.ProductItem != null ? src.ProductItem.Title : null))
            .ForMember(dest => dest.ProductName, opt => opt.MapFrom(src => src.ProductItem != null && src.ProductItem.WebProduct != null ? src.ProductItem.WebProduct.Title : null))
            .ForMember(dest => dest.StatusName, opt => opt.MapFrom(src => src.Status != null ? src.Status.Name : null))
            .ForMember(dest => dest.StatusKey, opt => opt.MapFrom(src => src.Status != null ? src.Status.Key : null))
            .ForMember(dest => dest.StatusColor, opt => opt.MapFrom(src => src.Status != null ? src.Status.ColorClass : null))
            .ForMember(dest => dest.StatusIcon, opt => opt.MapFrom(src => src.Status != null ? src.Status.IconClass : null))
            .ForMember(dest => dest.CloudProviderName, opt => opt.MapFrom(src => src.CloudProvider != null ? src.CloudProvider.DisplayName : null))
            .ForMember(dest => dest.CloudProviderTypeName, opt => opt.MapFrom(src => src.CloudProvider != null && src.CloudProvider.Type != null ? src.CloudProvider.Type.Name : null));

        CreateMap<WebService, ServiceDetailViewModel>()
            .ForMember(dest => dest.UserFullName, opt => opt.MapFrom(src => src.User != null ? $"{src.User.FirstName} {src.User.LastName}" : null))
            .ForMember(dest => dest.UserEmail, opt => opt.MapFrom(src => src.User != null ? src.User.Email : null))
            .ForMember(dest => dest.ProductItemTitle, opt => opt.MapFrom(src => src.ProductItem != null ? src.ProductItem.Title : null))
            .ForMember(dest => dest.ProductName, opt => opt.MapFrom(src => src.ProductItem != null && src.ProductItem.WebProduct != null ? src.ProductItem.WebProduct.Title : null))
            .ForMember(dest => dest.StatusName, opt => opt.MapFrom(src => src.Status != null ? src.Status.Name : null))
            .ForMember(dest => dest.StatusKey, opt => opt.MapFrom(src => src.Status != null ? src.Status.Key : null))
            .ForMember(dest => dest.StatusColor, opt => opt.MapFrom(src => src.Status != null ? src.Status.ColorClass : null))
            .ForMember(dest => dest.StatusIcon, opt => opt.MapFrom(src => src.Status != null ? src.Status.IconClass : null))
            .ForMember(dest => dest.CloudProviderName, opt => opt.MapFrom(src => src.CloudProvider != null ? src.CloudProvider.DisplayName : null))
            .ForMember(dest => dest.CloudProviderTypeName, opt => opt.MapFrom(src => src.CloudProvider != null && src.CloudProvider.Type != null ? src.CloudProvider.Type.Name : null))
            .ForMember(dest => dest.CloudProviderNodeName, opt => opt.MapFrom(src => src.CloudProviderNode != null ? src.CloudProviderNode.Name : null))
            .ForMember(dest => dest.OrderNumber, opt => opt.MapFrom(src => src.OrderItem != null && src.OrderItem.Order != null ? src.OrderItem.Order.OrderNumber : null))
            .ForMember(dest => dest.Credentials, opt => opt.Ignore())
            .ForMember(dest => dest.RecentLogs, opt => opt.Ignore())
            .ForMember(dest => dest.RecentJobs, opt => opt.Ignore());

        #endregion

        #region ServiceCredential Mappings

        CreateMap<WebServiceCredential, ServiceCredentialViewModel>()
            .ForMember(dest => dest.CredentialTypeName, opt => opt.MapFrom(src => src.CredentialType.ToString()))
            .ForMember(dest => dest.Value, opt => opt.Ignore()); // رمزگشایی باید در سرویس انجام شود

        #endregion

        #region ServiceLog Mappings

        CreateMap<WebServiceLog, ServiceLogViewModel>()
            .ForMember(dest => dest.ActionName, opt => opt.MapFrom(src => src.Action.ToString()))
            .ForMember(dest => dest.UserFullName, opt => opt.MapFrom(src => src.User != null ? $"{src.User.FirstName} {src.User.LastName}" : "سیستم"));

        #endregion

        #region ProvisioningJob Mappings

        CreateMap<WebProvisioningJob, ProvisioningJobViewModel>()
            .ForMember(dest => dest.ServiceNumber, opt => opt.MapFrom(src => src.Service != null ? src.Service.ServiceNumber : null))
            .ForMember(dest => dest.ServiceName, opt => opt.MapFrom(src => src.Service != null ? src.Service.ServiceName : null))
            .ForMember(dest => dest.JobTypeName, opt => opt.MapFrom(src => src.JobType.ToString()))
            .ForMember(dest => dest.StatusName, opt => opt.MapFrom(src => src.Status.ToString()))
            .ForMember(dest => dest.StatusColor, opt => opt.MapFrom(src => GetJobStatusColor(src.Status)))
            .ForMember(dest => dest.CreatedByUserName, opt => opt.MapFrom(src => src.CreatedByUser != null ? $"{src.CreatedByUser.FirstName} {src.CreatedByUser.LastName}" : "سیستم"));

        #endregion
    }

    /// <summary>
    /// دریافت رنگ وضعیت Job
    /// </summary>
    private static string GetJobStatusColor(ProvisioningJobStatus status)
    {
        return status switch
        {
            ProvisioningJobStatus.Queued => "bg-secondary",
            ProvisioningJobStatus.Processing => "bg-info",
            ProvisioningJobStatus.Completed => "bg-success",
            ProvisioningJobStatus.Failed => "bg-danger",
            ProvisioningJobStatus.Cancelled => "bg-warning",
            _ => "bg-secondary"
        };
    }
}
