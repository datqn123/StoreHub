using System;
using AutoMapper;
using Managament.DTO.Request;
using Managament.DTO.Response;
using Managament.Models.Entities.Inventory.Entities;
using Managament.Models.Entities.Store;

namespace Managament.Mapping;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<StoreUser, StoreStaffDTO>()
            .ForMember(dest => dest.StaffId, opt => opt.MapFrom(src => src.UserId))
            .ForMember(dest => dest.FullName, opt => opt.MapFrom(src =>
                 $"{src.User.LastName} {src.User.FirstName}".Trim()
            ))
            .ForMember(dest => dest.Role, opt => opt.MapFrom(src => src.Role.ToString()));
        CreateMap<StoreDetail, StoreResponse>()
            .ForMember(dest => dest.BusinessType, opt => opt.MapFrom(src => src.BusinessType.ToString()))
            .ForMember(dest => dest.Staffs, otp => otp.MapFrom(src => src.StoreUsers));
        CreateMap<StoreRequest, StoreDetail>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
            .ForMember(dest => dest.IsActive, opt => opt.Ignore());
        CreateMap<ProductRequest, Product>();
        CreateMap<Product, ProductResponse>()
            .ForMember(dest => dest.Type, opt => opt.MapFrom(src => src.Type.ToString()));
    }
}
