using AutoMapper;
using ResnaWebServices.DataLayer.DTOs;
using ResnaWebServices.DataLayer.Entities;
using ResnaWebServices.DataLayer.ViewModels;

namespace ResnaWebServices.DataLayer.Mappings;

/// <summary>
/// پروفایل نقشه‌برداری AutoMapper
/// </summary>
public class MappingProfile : Profile
{
    public MappingProfile()
    {
        // User Mappings
        CreateMap<User, UserViewModel>()
            .ForMember(dest => dest.Roles, opt => opt.MapFrom(src => src.UserRoles.Select(ur => ur.Role.DisplayName).ToList()));

        CreateMap<CreateUserDto, User>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.CreatedDate, opt => opt.MapFrom(src => DateTime.Now))
            .ForMember(dest => dest.ModifiedDate, opt => opt.Ignore())
            .ForMember(dest => dest.IsDeleted, opt => opt.Ignore())
            .ForMember(dest => dest.DeletedDate, opt => opt.Ignore());

        CreateMap<UpdateUserDto, User>()
            .ForMember(dest => dest.CreatedDate, opt => opt.Ignore())
            .ForMember(dest => dest.ModifiedDate, opt => opt.MapFrom(src => DateTime.Now))
            .ForMember(dest => dest.IsDeleted, opt => opt.Ignore())
            .ForMember(dest => dest.DeletedDate, opt => opt.Ignore());

        // WebProduct Mappings
        CreateMap<WebProduct, WebProductViewModel>()
            .ForMember(dest => dest.ItemsCount, opt => opt.MapFrom(src => src.ProductItems.Count))
            .ForMember(dest => dest.AttributesCount, opt => opt.MapFrom(src => src.AttributeMaps.Count));

        CreateMap<CreateProductDto, WebProduct>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.CreatedDate, opt => opt.MapFrom(src => DateTime.Now))
            .ForMember(dest => dest.ModifiedDate, opt => opt.Ignore())
            .ForMember(dest => dest.IsDeleted, opt => opt.Ignore())
            .ForMember(dest => dest.DeletedDate, opt => opt.Ignore())
            .ForMember(dest => dest.ProductItems, opt => opt.Ignore())
            .ForMember(dest => dest.AttributeMaps, opt => opt.Ignore())
            .ForMember(dest => dest.Images, opt => opt.Ignore());

        CreateMap<UpdateProductDto, WebProduct>()
            .ForMember(dest => dest.CreatedDate, opt => opt.Ignore())
            .ForMember(dest => dest.ModifiedDate, opt => opt.MapFrom(src => DateTime.Now))
            .ForMember(dest => dest.IsDeleted, opt => opt.Ignore())
            .ForMember(dest => dest.DeletedDate, opt => opt.Ignore())
            .ForMember(dest => dest.ProductItems, opt => opt.Ignore())
            .ForMember(dest => dest.AttributeMaps, opt => opt.Ignore())
            .ForMember(dest => dest.Images, opt => opt.Ignore());

        CreateMap<WebProduct, UpdateProductDto>();

        // WebProductItem Mappings
        CreateMap<WebProductItem, WebProductItemViewModel>()
            .ForMember(dest => dest.ProductName, opt => opt.MapFrom(src => src.WebProduct.Title))
            .ForMember(dest => dest.Attributes, opt => opt.MapFrom(src => src.AttributeValues.Select(av => new ProductItemAttributeViewModel
            {
                AttributeId = av.AttributeId,
                AttributeName = av.Attribute.Name,
                AttributeNameEn = av.Attribute.NameEn,
                Value = av.Option != null ? av.Option.Value : av.CustomValue,
                ValueEn = av.Option != null ? av.Option.ValueEn : av.CustomValue
            }).ToList()));

        CreateMap<CreateProductItemDto, WebProductItem>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.CreatedDate, opt => opt.MapFrom(src => DateTime.Now))
            .ForMember(dest => dest.ModifiedDate, opt => opt.Ignore())
            .ForMember(dest => dest.IsDeleted, opt => opt.Ignore())
            .ForMember(dest => dest.DeletedDate, opt => opt.Ignore())
            .ForMember(dest => dest.WebProduct, opt => opt.Ignore())
            .ForMember(dest => dest.AttributeValues, opt => opt.Ignore())
            .ForMember(dest => dest.Images, opt => opt.Ignore())
            .ForMember(dest => dest.TierDiscountPercent, opt => opt.Ignore())
            .ForMember(dest => dest.TierDiscountAmount, opt => opt.Ignore());

        CreateMap<UpdateProductItemDto, WebProductItem>()
            .ForMember(dest => dest.CreatedDate, opt => opt.Ignore())
            .ForMember(dest => dest.ModifiedDate, opt => opt.MapFrom(src => DateTime.Now))
            .ForMember(dest => dest.IsDeleted, opt => opt.Ignore())
            .ForMember(dest => dest.DeletedDate, opt => opt.Ignore())
            .ForMember(dest => dest.WebProduct, opt => opt.Ignore())
            .ForMember(dest => dest.AttributeValues, opt => opt.Ignore())
            .ForMember(dest => dest.Images, opt => opt.Ignore())
            .ForMember(dest => dest.TierDiscountPercent, opt => opt.Ignore())
            .ForMember(dest => dest.TierDiscountAmount, opt => opt.Ignore());

        CreateMap<WebProductItem, UpdateProductItemDto>()
            .ForMember(dest => dest.AttributeValues, opt => opt.Ignore())
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
            .ForMember(dest => dest.WebProductId, opt => opt.MapFrom(src => src.WebProductId))
            .ForMember(dest => dest.Title, opt => opt.MapFrom(src => src.Title))
            .ForMember(dest => dest.TitleEn, opt => opt.MapFrom(src => src.TitleEn))
            .ForMember(dest => dest.Slug, opt => opt.MapFrom(src => src.Slug))
            .ForMember(dest => dest.Description, opt => opt.MapFrom(src => src.Description))
            .ForMember(dest => dest.DescriptionEn, opt => opt.MapFrom(src => src.DescriptionEn))
            .ForMember(dest => dest.SKU, opt => opt.MapFrom(src => src.SKU))
            .ForMember(dest => dest.Stock, opt => opt.MapFrom(src => src.Stock))
            .ForMember(dest => dest.BasePrice, opt => opt.MapFrom(src => src.BasePrice))
            .ForMember(dest => dest.Price, opt => opt.MapFrom(src => src.Price))
            .ForMember(dest => dest.Currency, opt => opt.MapFrom(src => src.Currency))
            .ForMember(dest => dest.ImagePath, opt => opt.MapFrom(src => src.ImagePath))
            .ForMember(dest => dest.IsActive, opt => opt.MapFrom(src => src.IsActive))
            .ForMember(dest => dest.IsFeatured, opt => opt.MapFrom(src => src.IsFeatured))
            .ForMember(dest => dest.DisplayOrder, opt => opt.MapFrom(src => src.DisplayOrder));

        // WebProductAttribute Mappings
        CreateMap<WebProductAttribute, WebProductAttributeViewModel>()
            .ForMember(dest => dest.OptionsCount, opt => opt.MapFrom(src => src.Options.Count))
            .ForMember(dest => dest.Options, opt => opt.MapFrom(src => src.Options.Select(o => new AttributeOptionViewModel
            {
                Id = o.Id,
                AttributeId = o.AttributeId,
                Value = o.Value,
                ValueEn = o.ValueEn,
                DisplayOrder = o.DisplayOrder,
                IsActive = o.IsActive
            }).ToList()));

        CreateMap<CreateProductAttributeDto, WebProductAttribute>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.CreatedDate, opt => opt.MapFrom(src => DateTime.Now))
            .ForMember(dest => dest.ModifiedDate, opt => opt.Ignore())
            .ForMember(dest => dest.IsDeleted, opt => opt.Ignore())
            .ForMember(dest => dest.DeletedDate, opt => opt.Ignore())
            .ForMember(dest => dest.Options, opt => opt.Ignore())
            .ForMember(dest => dest.AttributeMaps, opt => opt.Ignore());

        CreateMap<UpdateProductAttributeDto, WebProductAttribute>()
            .ForMember(dest => dest.CreatedDate, opt => opt.Ignore())
            .ForMember(dest => dest.ModifiedDate, opt => opt.MapFrom(src => DateTime.Now))
            .ForMember(dest => dest.IsDeleted, opt => opt.Ignore())
            .ForMember(dest => dest.DeletedDate, opt => opt.Ignore())
            .ForMember(dest => dest.Options, opt => opt.Ignore())
            .ForMember(dest => dest.AttributeMaps, opt => opt.Ignore());

        CreateMap<WebProductAttribute, UpdateProductAttributeDto>();

        // WebProductAttributeOption Mappings
        CreateMap<WebProductAttributeOption, AttributeOptionViewModel>();

        CreateMap<CreateAttributeOptionDto, WebProductAttributeOption>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.CreatedDate, opt => opt.MapFrom(src => DateTime.Now))
            .ForMember(dest => dest.ModifiedDate, opt => opt.Ignore())
            .ForMember(dest => dest.IsDeleted, opt => opt.Ignore())
            .ForMember(dest => dest.DeletedDate, opt => opt.Ignore())
            .ForMember(dest => dest.Attribute, opt => opt.Ignore());

        CreateMap<UpdateAttributeOptionDto, WebProductAttributeOption>()
            .ForMember(dest => dest.CreatedDate, opt => opt.Ignore())
            .ForMember(dest => dest.ModifiedDate, opt => opt.MapFrom(src => DateTime.Now))
            .ForMember(dest => dest.IsDeleted, opt => opt.Ignore())
            .ForMember(dest => dest.DeletedDate, opt => opt.Ignore())
            .ForMember(dest => dest.Attribute, opt => opt.Ignore());

        CreateMap<WebProductAttributeOption, UpdateAttributeOptionDto>();
        
        // AttributeOptionViewModel
        CreateMap<WebProductAttributeOption, AttributeOptionViewModel>();

        // WebProductImage Mappings
        CreateMap<WebProductImage, ProductImageViewModel>();

        // ProductDetailViewModel Mapping
        CreateMap<WebProductItem, ProductDetailViewModel>()
            .ForMember(dest => dest.ProductName, opt => opt.MapFrom(src => src.WebProduct.Title))
            .ForMember(dest => dest.Attributes, opt => opt.MapFrom(src => src.AttributeValues.Select(av => new ProductItemAttributeViewModel
            {
                AttributeId = av.AttributeId,
                AttributeName = av.Attribute.Name,
                AttributeNameEn = av.Attribute.NameEn,
                Value = av.Option != null ? av.Option.Value : av.CustomValue,
                ValueEn = av.Option != null ? av.Option.ValueEn : av.CustomValue
            }).ToList()))
            .ForMember(dest => dest.Images, opt => opt.MapFrom(src => src.Images.Select(img => new ProductImageViewModel
            {
                Id = img.Id,
                ImagePath = img.ImagePath,
                ImageTitle = img.ImageTitle,
                IsPrimary = img.IsPrimary,
                DisplayOrder = img.DisplayOrder
            }).ToList()))
            .ForMember(dest => dest.RelatedProducts, opt => opt.Ignore());

        // WebProductCategory Mappings
        CreateMap<WebProductCategory, WebProductCategoryViewModel>()
            .ForMember(dest => dest.ParentName, opt => opt.MapFrom(src => src.Parent != null ? src.Parent.Name : null))
            .ForMember(dest => dest.ProductCount, opt => opt.MapFrom(src => src.Products.Count))
            .ForMember(dest => dest.ChildCount, opt => opt.MapFrom(src => src.Children.Count));

        CreateMap<CreateProductCategoryDto, WebProductCategory>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.CreatedDate, opt => opt.MapFrom(src => DateTime.Now))
            .ForMember(dest => dest.ModifiedDate, opt => opt.Ignore())
            .ForMember(dest => dest.IsDeleted, opt => opt.Ignore())
            .ForMember(dest => dest.DeletedDate, opt => opt.Ignore())
            .ForMember(dest => dest.Parent, opt => opt.Ignore())
            .ForMember(dest => dest.Children, opt => opt.Ignore())
            .ForMember(dest => dest.Products, opt => opt.Ignore())
            .ForMember(dest => dest.PricingTiers, opt => opt.Ignore());

        CreateMap<UpdateProductCategoryDto, WebProductCategory>()
            .ForMember(dest => dest.CreatedDate, opt => opt.Ignore())
            .ForMember(dest => dest.ModifiedDate, opt => opt.MapFrom(src => DateTime.Now))
            .ForMember(dest => dest.IsDeleted, opt => opt.Ignore())
            .ForMember(dest => dest.DeletedDate, opt => opt.Ignore())
            .ForMember(dest => dest.Parent, opt => opt.Ignore())
            .ForMember(dest => dest.Children, opt => opt.Ignore())
            .ForMember(dest => dest.Products, opt => opt.Ignore())
            .ForMember(dest => dest.PricingTiers, opt => opt.Ignore());

        CreateMap<WebProductCategory, UpdateProductCategoryDto>();

        CreateMap<WebProductCategory, CategorySelectViewModel>()
            .ForMember(dest => dest.Level, opt => opt.Ignore());

        // WebPricingTier Mappings
        CreateMap<WebPricingTier, WebPricingTierViewModel>()
            .ForMember(dest => dest.ProductTitle, opt => opt.MapFrom(src => src.WebProduct != null ? src.WebProduct.Title : null))
            .ForMember(dest => dest.CategoryName, opt => opt.MapFrom(src => src.Category != null ? src.Category.Name : null))
            .ForMember(dest => dest.TierTypeName, opt => opt.MapFrom(src => src.TierType.Name))
            .ForMember(dest => dest.DiscountTypeName, opt => opt.MapFrom(src => src.DiscountType.Name))
            .ForMember(dest => dest.DiscountDisplay, opt => opt.Ignore());

        CreateMap<CreatePricingTierDto, WebPricingTier>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.CreatedDate, opt => opt.MapFrom(src => DateTime.Now))
            .ForMember(dest => dest.ModifiedDate, opt => opt.Ignore())
            .ForMember(dest => dest.IsDeleted, opt => opt.Ignore())
            .ForMember(dest => dest.DeletedDate, opt => opt.Ignore())
            .ForMember(dest => dest.WebProduct, opt => opt.Ignore())
            .ForMember(dest => dest.Category, opt => opt.Ignore())
            .ForMember(dest => dest.TierType, opt => opt.Ignore())
            .ForMember(dest => dest.DiscountType, opt => opt.Ignore());

        CreateMap<UpdatePricingTierDto, WebPricingTier>()
            .ForMember(dest => dest.CreatedDate, opt => opt.Ignore())
            .ForMember(dest => dest.ModifiedDate, opt => opt.MapFrom(src => DateTime.Now))
            .ForMember(dest => dest.IsDeleted, opt => opt.Ignore())
            .ForMember(dest => dest.DeletedDate, opt => opt.Ignore())
            .ForMember(dest => dest.WebProduct, opt => opt.Ignore())
            .ForMember(dest => dest.Category, opt => opt.Ignore())
            .ForMember(dest => dest.TierType, opt => opt.Ignore())
            .ForMember(dest => dest.DiscountType, opt => opt.Ignore());

        CreateMap<WebPricingTier, UpdatePricingTierDto>();

        // WebDiscount Mappings
        CreateMap<WebDiscount, WebDiscountViewModel>()
            .ForMember(dest => dest.DiscountTypeName, opt => opt.MapFrom(src => src.DiscountType.Name))
            .ForMember(dest => dest.DiscountDisplay, opt => opt.Ignore());

        CreateMap<CreateDiscountDto, WebDiscount>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.CreatedDate, opt => opt.MapFrom(src => DateTime.Now))
            .ForMember(dest => dest.ModifiedDate, opt => opt.Ignore())
            .ForMember(dest => dest.IsDeleted, opt => opt.Ignore())
            .ForMember(dest => dest.DeletedDate, opt => opt.Ignore())
            .ForMember(dest => dest.UsageCount, opt => opt.MapFrom(src => 0))
            .ForMember(dest => dest.DiscountType, opt => opt.Ignore())
            .ForMember(dest => dest.Scopes, opt => opt.Ignore());

        CreateMap<UpdateDiscountDto, WebDiscount>()
            .ForMember(dest => dest.CreatedDate, opt => opt.Ignore())
            .ForMember(dest => dest.ModifiedDate, opt => opt.MapFrom(src => DateTime.Now))
            .ForMember(dest => dest.IsDeleted, opt => opt.Ignore())
            .ForMember(dest => dest.DeletedDate, opt => opt.Ignore())
            .ForMember(dest => dest.DiscountType, opt => opt.Ignore())
            .ForMember(dest => dest.Scopes, opt => opt.Ignore());

        CreateMap<WebDiscount, UpdateDiscountDto>()
            .ForMember(dest => dest.Scopes, opt => opt.Ignore());

        // WebDiscountScope Mappings
        CreateMap<WebDiscountScope, WebDiscountScopeViewModel>()
            .ForMember(dest => dest.ScopeTypeName, opt => opt.MapFrom(src => src.ScopeType.Name))
            .ForMember(dest => dest.EntityName, opt => opt.Ignore());

        CreateMap<CreateDiscountScopeDto, WebDiscountScope>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.DiscountId, opt => opt.Ignore())
            .ForMember(dest => dest.CreatedDate, opt => opt.MapFrom(src => DateTime.Now))
            .ForMember(dest => dest.ModifiedDate, opt => opt.Ignore())
            .ForMember(dest => dest.IsDeleted, opt => opt.Ignore())
            .ForMember(dest => dest.DeletedDate, opt => opt.Ignore())
            .ForMember(dest => dest.Discount, opt => opt.Ignore())
            .ForMember(dest => dest.ScopeType, opt => opt.Ignore());

        // Lookup Types Mappings
        CreateMap<WebDiscountType, DiscountTypeViewModel>();
        CreateMap<WebPricingTierType, PricingTierTypeViewModel>();
        CreateMap<WebDiscountScopeType, DiscountScopeTypeViewModel>();
    }
}
