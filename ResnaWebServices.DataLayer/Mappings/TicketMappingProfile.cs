using AutoMapper;
using ResnaWebServices.DataLayer.Entities.Ticketing;
using ResnaWebServices.DataLayer.ViewModels;

namespace ResnaWebServices.DataLayer.Mappings;

/// <summary>
/// پروفایل AutoMapper برای تیکتینگ
/// </summary>
public class TicketMappingProfile : Profile
{
    public TicketMappingProfile()
    {
        // WebTicketStatus -> TicketStatusViewModel
        CreateMap<WebTicketStatus, TicketStatusViewModel>();

        // WebTicketPriority -> TicketPriorityViewModel
        CreateMap<WebTicketPriority, TicketPriorityViewModel>();

        // WebTicketCategory -> TicketCategoryViewModel
        CreateMap<WebTicketCategory, TicketCategoryViewModel>()
            .ForMember(dest => dest.ParentName, opt => opt.MapFrom(src => src.Parent != null ? src.Parent.Name : null))
            .ForMember(dest => dest.TicketCount, opt => opt.MapFrom(src => src.Tickets.Count));

        // WebTicketAttachment -> TicketAttachmentViewModel
        CreateMap<WebTicketAttachment, TicketAttachmentViewModel>();
    }
}
